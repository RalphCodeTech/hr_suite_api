using Application.Core;
using Application.DTOs;
using Application.DTOs.Reports;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System;

namespace Application.Mobile.Reports
{
    public class GetHeadcount
    {
        public class Query : IRequest<Result<HeadcountReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<HeadcountReportDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<HeadcountReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var employeesQuery = _context.Profiles.AsQueryable();

                if (request.StartDate.HasValue)
                    employeesQuery = employeesQuery.Where(e => e.ContractStartDate <= request.EndDate);

                //if (request.EndDate.HasValue)
                //    employeesQuery = employeesQuery.Where(e => e.TerminationDate == null || e.TerminationDate >= request.StartDate);

                var totalEmployees = await employeesQuery.CountAsync(cancellationToken);

                var byDepartment = await employeesQuery
                    .GroupBy(e => e.Department)
                    .Select(g => new DepartmentHeadcountDto
                    {
                        Department = g.Key.Name,
                        EmployeeCount = g.Count(),
                        Percentage = totalEmployees == 0 ? 0 : (g.Count() * 100.0 / totalEmployees)
                    })
                    .ToListAsync(cancellationToken);

                var headcountReportDto = new HeadcountReportDto
                {
                    TotalEmployees = totalEmployees,
                    ByDepartment = byDepartment,
                };

                return Result<HeadcountReportDto>.Success(headcountReportDto);
            }
        }
    }

}
