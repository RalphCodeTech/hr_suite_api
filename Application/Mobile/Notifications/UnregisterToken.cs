using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Notifications
{
    public class UnregisterToken
    {
        public class Command : IRequest<Result<string>>
        {
            public required UnregisterNotificationTokenDto TokenDto { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                if (string.IsNullOrWhiteSpace(request.TokenDto.FcmToken))
                    return Result<string>.Failure("FCM token is required");

                // Get the AppUser by ProfileId
                var profile = await _context.Profiles
                    .FirstOrDefaultAsync(p => p.Id == request.TokenDto.ProfileId, cancellationToken);

                if (profile == null)
                    return Result<string>.Failure("Profile not found");

                // Find the token
                var token = await _context.NotificationTokens
                    .FirstOrDefaultAsync(nt =>
                        nt.AppUserId == profile.AppUserId &&
                        nt.FcmToken == request.TokenDto.FcmToken,
                        cancellationToken);

                if (token == null)
                    return Result<string>.Failure("Token not found");

                // Deactivate the token instead of deleting it
                token.IsActive = false;
                token.LastUsedAt = DateTime.UtcNow;

                var result = await _context.SaveChangesAsync(cancellationToken);

                if (result > 0)
                    return Result<string>.Success("Token unregistered successfully", "Notification token unregistered successfully");

                return Result<string>.Failure("Failed to unregister notification token");
            }
        }
    }
}
