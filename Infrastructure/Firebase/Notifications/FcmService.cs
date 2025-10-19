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

        public async Task<bool> SendNotificationAsync(string fcmToken, string title, string body, object? data = null)
        {
            try
            {
                var accessToken = await _credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

                var message = new
                {
                    message = new
                    {
                        token = fcmToken,
                        notification = new { title, body },
                        data = data ?? new { }
                    }
                };

                var json = JsonConvert.SerializeObject(message);
                var url = $"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send";

                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();

                    // Check if it's an UNREGISTERED token error (token no longer valid)
                    if (errorContent.Contains("UNREGISTERED"))
                    {
                        Console.WriteLine($"FCM Token is unregistered/invalid: {fcmToken}");
                        return false; // Token is invalid, should be removed from database
                    }

                    // For other errors, log and throw
                    throw new HttpRequestException(
                        $"FCM API returned {response.StatusCode}. URL: {url}, ProjectId: {_projectId}, Error: {errorContent}"
                    );
                }

                return true; // Successfully sent
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send FCM notification: {ex.Message}", ex);
            }
        }
    }
}