using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Portal.Organization
{
    public class UpdateDepartment
    {
        public class Command : IRequest<Result<string>>
        {
            public OptionDto dto { get; set; }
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
                var department = await _context.Departments.FindAsync([request.dto.Id], cancellationToken: cancellationToken);

                if (department == null)
                    return Result<string>.Failure("Department not found");

                department.Name = request.dto.Name;

                _context.Departments.Update(department);
                await _context.SaveChangesAsync(cancellationToken);

                return Result<string>.Success("Department name updated successfully.");
            }
        }

    }
}
