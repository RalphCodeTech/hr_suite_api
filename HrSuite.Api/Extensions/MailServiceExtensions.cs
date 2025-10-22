using Application.Abstraction;
using Infrastructure.Mail;
using Microsoft.AspNetCore.Http.Features;

namespace HrSuite.Api.Extensions
{
    public static class MailServiceExtensions
    {
        public static IServiceCollection AddMailExtensionServices(this IServiceCollection services,
           IConfiguration config)
        {
            var emailConfig = config
                .GetSection("MailConfiguration")
                .Get<MailConfiguration>();

            services.AddSingleton(emailConfig);

            services.AddScoped<IMailService, MailService>();

            services.Configure<FormOptions>(o =>
            {
                o.ValueLengthLimit = int.MaxValue;
                o.MultipartBodyLengthLimit = int.MaxValue;
                o.MemoryBufferThreshold = int.MaxValue;
            });

            return services;
        }
    }
}
