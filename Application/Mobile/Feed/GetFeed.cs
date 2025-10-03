using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Collections.Generic;
using Utilities;

namespace Application.Mobile.Feed
{
    public class GetFeed
    {
        public class Query : IRequest<Result<List<ListFeedDto>>>
        {
            public int Tens { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<ListFeedDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<ListFeedDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                // Step 1: Fetch feeds (with profile info)
                var feeds = await _context.Feeds
                    .OrderByDescending(f => f.Id)
                    .Skip((request.Tens - 1) * 10)
                    .Take(10)
                    .Select(f => new
                    {
                        Feed = f,
                        Profile = f.Profile,
                        FullName = f.Profile.FirstName + " " + f.Profile.LastName,
                        JobTitle = f.Profile.Position ?? string.Empty
                    })
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                if (!feeds.Any())
                    return Result<List<ListFeedDto>>.Failure("No record found.");

                // Step 2: Get all attachments for these feeds and profiles in one go
                var feedIds = feeds.Select(f => f.Feed.Id).ToList();
                var profileIds = feeds.Select(f => f.Profile.Id).ToList();

                var attachments = await _context.RecordsAttachments
                    .Where(a =>
                        (feedIds.Contains(a.RecordId) && a.AttachmentTypeId == "Feed") ||
                        (profileIds.Contains(a.RecordId) && a.AttachmentTypeId == "Profile"))
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                // Step 3: Group attachments in memory
                var statement = feeds.Select(f => new ListFeedDto
                {
                    Id = f.Feed.Id,
                    Text = f.Feed.Text,
                    FullName = f.FullName,
                    JobTitle = f.JobTitle,
                    ProfileId = f.Profile.Id,
                    CreatedTime = f.Feed.CreatedDate,
                    ProfilePicture = attachments
                        .Where(a => a.RecordId == f.Profile.Id && a.AttachmentTypeId == "Profile")
                        .OrderByDescending(a => a.Id)
                        .Select(a => a.FileName)
                        .FirstOrDefault() ?? string.Empty,
                    Media = attachments
                        .Where(a => a.RecordId == f.Feed.Id && a.AttachmentTypeId == "Feed")
                        .OrderBy(a => a.Id)
                        .Select(a => a.FileName)
                        .ToList()
                }).ToList();
                Console.WriteLine(statement);
                return Result<List<ListFeedDto>>.Success(statement);
            }

        }
    }
}
