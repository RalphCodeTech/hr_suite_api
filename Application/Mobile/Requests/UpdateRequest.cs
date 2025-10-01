using Application.Core;
using Application.DTOs;
using Application.Files;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Persistence;
using Serilog;
using System.Globalization;

namespace Application.Mobile.Requests
{
    public class UpdateRequest
    {
        public class Command : IRequest<Result<int>>
        {
            public UpdateRequestDto RequestDto;
            public string UserId;
        }


        public class Handler : IRequestHandler<Command, Result<int>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<int>> Handle(Command request, CancellationToken cancellationToken)
            {
                try
                {
                    var ExistingRequest = await _context.Requests.FindAsync([request.RequestDto.Id], cancellationToken: cancellationToken);

                    if (ExistingRequest == null)
                    {
                        return Result<int>.Failure("Request does not exist");
                    }



                    return Result<int>.Success(1);
                }
                catch (Exception ex)
                {
                    return Result<int>.Failure($"Failed to update request: {ex.Message}");
                }
            }


        }
    }
}
