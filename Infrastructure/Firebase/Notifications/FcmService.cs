using Application.Abstraction;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Firebase.Notifications
{
    public class FcmService : IFcmService
    {
        private readonly HttpClient _httpClient;
        private readonly string _projectId;
        private readonly GoogleCredential _credential;

        public FcmService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _projectId = configuration["Firebase:ProjectId"] ?? throw new ArgumentNullException("Firebase:ProjectId");
            var serviceAccountPath = configuration["Firebase:ServiceAccountPath"];
            _credential = GoogleCredential.FromFile(serviceAccountPath)
                            .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");
        }

        public async Task SendNotificationAsync(string fcmToken, string title, string body, object? data = null)
        {
            var accessToken = await _credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

            var message = new
            {
                message = new
                {
                    token = fcmToken,
                    notification = new { title, body },
                    data
                }
            };

            var json = JsonConvert.SerializeObject(message);

            var request = new HttpRequestMessage(HttpMethod.Post, $"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }
    }
}