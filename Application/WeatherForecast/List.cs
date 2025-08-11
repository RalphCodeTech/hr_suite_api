using Application.Core;
using MediatR;
using Microsoft.Extensions.Localization;
using Persistence;

namespace Application.WeatherForecast
{
    public class List
    {
        public class Query : IRequest<Result<PagedList<WeatherForecast>>>
        {
            public IStringLocalizer Localizer { get; set; }
            public PagingParams Params { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<PagedList<WeatherForecast>>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<PagedList<WeatherForecast>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var str = string.Format("Account saved successfully");

                var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };

                var list = Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = summaries[Random.Shared.Next(summaries.Length)]
                }).AsQueryable();

                var result = PagedList<WeatherForecast>.Create(list, request.Params.PageNumber, request.Params.PageSize);

                return Result<PagedList<WeatherForecast>>
                      .Success(result);
            }
        }
    }
}
