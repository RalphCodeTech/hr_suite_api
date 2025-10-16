using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Linq;

namespace Application.Portal.Payslip
{
    public class CreatePayslip
    {
        public class Command : IRequest<Result<string>>
        {
            public CreatePayslipDto Dto { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                try
                {
                    string userId = await _context.Profiles.Where(a => a.Id == request.Dto.ProfileId).Select(a => a.AppUserId).FirstOrDefaultAsync(cancellationToken);
                    var payslipDate = DateOnly.ParseExact(request.Dto.Date + "-01", "yyyy-MM-dd");

                    var payslip = await _context.SalaryStatements
                        .FirstOrDefaultAsync(ss => ss.Date.Year == payslipDate.Year && ss.Date.Month == payslipDate.Month && ss.AppUserId == userId);

                    if (payslip == null)
                    {
                        payslip = new SalaryStatement
                        {
                            AppUserId = userId,
                            Date = payslipDate,
                            SalaryUSD = request.Dto.SalaryUSD,
                            SalaryLBP = request.Dto.SalaryLBP,
                            Transportation = request.Dto.Transportation,
                            ExpenseLivingConditions = request.Dto.ExpenseLivingConditions,
                            FamilyAllownces = request.Dto.FamilyAllowances,
                            IncomeTax = request.Dto.IncomeTax,
                            NSSF = request.Dto.NSSF
                        };

                        _context.SalaryStatements.Add(payslip);
                    }
                    else
                    {
                        payslip.Date = payslipDate;
                        payslip.SalaryUSD = request.Dto.SalaryUSD;
                        payslip.SalaryLBP = request.Dto.SalaryLBP;
                        payslip.Transportation = request.Dto.Transportation;
                        payslip.ExpenseLivingConditions = request.Dto.ExpenseLivingConditions;
                        payslip.FamilyAllownces = request.Dto.FamilyAllowances;
                        payslip.IncomeTax = request.Dto.IncomeTax;
                        payslip.NSSF = request.Dto.NSSF;
                    }

                    await _context.SaveChangesAsync(cancellationToken);

                    return Result<string>.Success("Payslip created successfully!");
                }
                catch (Exception e)
                {
                    return Result<string>.Failure($"Error while creating payslip: {e.Message}");
                }

            }
        }
    }
}
