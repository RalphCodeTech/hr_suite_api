using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Notifications
{
    public class RegisterToken
    {
        public class Command : IRequest<Result<string>>
        {
            public required RegisterNotificationTokenDto TokenDto { get; set; }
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

                if (string.IsNullOrWhiteSpace(request.TokenDto.Platform))
                    return Result<string>.Failure("Platform is required");

                // Get the AppUser by ProfileId
                var profile = await _context.Profiles
                    .FirstOrDefaultAsync(p => p.Id == request.TokenDto.ProfileId, cancellationToken);

                if (profile == null)
                    return Result<string>.Failure("Profile not found");

                // Check if token already exists for this user
                var existingToken = await _context.NotificationTokens
                    .FirstOrDefaultAsync(nt =>
                        nt.AppUserId == profile.AppUserId &&
                        nt.FcmToken == request.TokenDto.FcmToken,
                        cancellationToken);

                if (existingToken != null)
                {
                    // Update existing token
                    existingToken.LastUsedAt = DateTime.UtcNow;
                    existingToken.IsActive = true;
                    existingToken.Platform = request.TokenDto.Platform;
                }
                else
                {
                    // Create new token
                    var notificationToken = new NotificationToken
                    {
                        AppUserId = profile.AppUserId,
                        ProfileId = request.TokenDto.ProfileId,
                        FcmToken = request.TokenDto.FcmToken,
                        Platform = request.TokenDto.Platform.ToLower(),
                        RegisteredAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    _context.NotificationTokens.Add(notificationToken);
                }

                var result = await _context.SaveChangesAsync(cancellationToken);

                if (result > 0)
                    return Result<string>.Success("Token registered successfully", "Notification token registered successfully");

                return Result<string>.Failure("Failed to register notification token");
            }
        }
    }
}
