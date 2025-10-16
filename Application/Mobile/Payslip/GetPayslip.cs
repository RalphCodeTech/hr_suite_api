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
    public class GetPayslip
    {
        public class Query : IRequest<Result<PayslipDto>>
        {
            public int PayslipId { get; set; }
            public DateTime Date { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<PayslipDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<PayslipDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                PayslipDto? statement = await _context.SalaryStatements.Where(x => x.Id == request.PayslipId)
                                                                           .Select(x => new PayslipDto()
                                                                           {
                                                                               Transportation = x.Transportation,
                                                                               ExpenseLivingConditions = x.ExpenseLivingConditions,
                                                                               FamilyAllowances = x.FamilyAllownces,
                                                                               IncomeTax = x.IncomeTax,
                                                                               NSSF = x.NSSF,
                                                                               SalaryLBP = x.SalaryLBP,
                                                                               SalaryUSD = x.SalaryUSD,
                                                                               Date = x.Date,
                                                                           }).FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (statement == null)
                {
                    return Result<PayslipDto>.Failure("No record found.");
                }

                return Result<PayslipDto>.Success(statement);
            }
        }
    }
}
