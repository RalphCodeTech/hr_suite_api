using Application.Abstraction;
using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Utilities.SD;

namespace Application.Portal.Organization
{
    public class DeleteEmployeeDocument
    {
        public class Command : IRequest<Result<string>>
        {
            public string FileName { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            private readonly IFileAccessor _fileaccessor;

            public Handler(DataContext dataContext, IFileAccessor fileAccessor)
            {
                _context = dataContext;
                _fileaccessor = fileAccessor;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                try
                {
                    var document = await _context.RecordsAttachments
                                        .Where(ra => ra.FileName == request.FileName)
                                        .FirstOrDefaultAsync();

                    if (document == null)
                    {
                        return Result<string>.Failure("Couldn't find the specified file");
                    }

                    _fileaccessor.DeleteFile(document.FilePath);

                    _context.RecordsAttachments.Remove(document);
                    await _context.SaveChangesAsync();


                    return Result<string>.Success("File deleted successfully!");
                }
                catch
                {
                    return Result<string>.Failure("Couldn't find the specified file");
                }
                
            }

        }
    }
}
