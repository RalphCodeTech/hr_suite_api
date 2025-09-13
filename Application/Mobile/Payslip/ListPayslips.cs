using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Collections.Generic;
using Utilities;

namespace Application.Mobile.Payslip
{
    public class ListPayslips
    {
        public class Query : IRequest<Result<List<PayslipListDto>>>
        {
            public string Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<PayslipListDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<PayslipListDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                List<PayslipListDto> statement = await _context.SalaryStatements.Where(x => x.AppUserId == request.Id)
                                                                           .Select(x => new PayslipListDto()
                                                                           {
                                                                               Id = x.Id,
                                                                               LBP = x.SalaryLBP,
                                                                               USD = x.SalaryUSD,
                                                                               Date = x.Date,
                                                                               Allowences = x.Transportation + x.FamilyAllownces + x.ExpenseLivingConditions,
                                                                               Expenses = x.IncomeTax + x.NSSF
                                                                           }).ToListAsync(cancellationToken: cancellationToken);

                if (statement == null)
                {
                    return Result<List<PayslipListDto>>.Failure("No record found.");
                }

                return Result<List<PayslipListDto>>.Success(statement);
            }
        }
    }
}
