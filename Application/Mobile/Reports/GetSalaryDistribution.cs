using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetSalaryDistribution
    {
        public class Query : IRequest<Result<SalaryDistributionReportDto>> { }

        public class Handler : IRequestHandler<Query, Result<SalaryDistributionReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<SalaryDistributionReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var payrolls = _context.SalaryStatements.AsQueryable();

                // Overall salary metrics
                var minSalary = await payrolls.MinAsync(p => p.SalaryUSD, cancellationToken);
                var maxSalary = await payrolls.MaxAsync(p => p.SalaryUSD, cancellationToken);
                var avgSalary = await payrolls.AverageAsync(p => p.SalaryUSD, cancellationToken);

                // Median calculation
                var salariesOrdered = await payrolls
                    .OrderBy(p => p.SalaryUSD)
                    .Select(p => p.SalaryUSD)
                    .ToListAsync(cancellationToken);

                double medianSalary;
                int count = salariesOrdered.Count;
                if (count == 0)
                    medianSalary = 0;
                else if (count % 2 == 1)
                    medianSalary = salariesOrdered[count / 2];
                else
                    medianSalary = (salariesOrdered[(count / 2) - 1] + salariesOrdered[count / 2]) / 2.0;

                // By Department
                var byDepartment = await payrolls
                    .Include(p => p.AppUser)
                    .ThenInclude(u => u.Profile)
                    .GroupBy(p => p.AppUser.Profile.Department)
                    .Select(g => new SalaryDistributionByDepartmentDto
                    {
                        Department = g.Key != null ? g.Key.Name : "Unknown",
                        MinSalary = g.Min(x => x.SalaryUSD),
                        MaxSalary = g.Max(x => x.SalaryUSD),
                        AverageSalary = g.Average(x => x.SalaryUSD)
                    })
                    .ToListAsync(cancellationToken);

                // By Position
                var byPosition = await payrolls
                    .Include(p => p.AppUser)
                    .ThenInclude(u => u.Profile)
                    .GroupBy(p => p.AppUser.Profile.Position)
                    .Select(g => new SalaryDistributionByPositionDto
                    {
                        Position = g.Key ?? "Unknown",
                        MinSalary = g.Min(x => x.SalaryUSD),
                        MaxSalary = g.Max(x => x.SalaryUSD),
                        AverageSalary = g.Average(x => x.SalaryUSD)
                    })
                    .ToListAsync(cancellationToken);

                var report = new SalaryDistributionReportDto
                {
                    MinSalaryUSD = minSalary,
                    MaxSalaryUSD = maxSalary,
                    AverageSalaryUSD = avgSalary,
                    MedianSalaryUSD = medianSalary,
                    ByDepartment = byDepartment,
                    ByPosition = byPosition
                };

                return Result<SalaryDistributionReportDto>.Success(report);
            }
        }
    }
}
