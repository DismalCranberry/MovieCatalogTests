using NUnit.Framework;
using RestSharp;
using System.Text.Json;

namespace MovieCatalog.Tests
{
    public class BaseTest
    {
        protected RestClient client = null!;
        protected string token = null!;

        [OneTimeSetUp]
        public void Setup()
        {
            client = new RestClient("http://144.91.123.158:5000/api");

            var request = new RestRequest("/User/Authentication", Method.Post);
            request.AddJsonBody(new
            {
                email = "testuserdfgsdfgfd@example.com", 
                password = "1234!@#$"
            });

            var response = client.Execute(request);

            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            token = json.GetProperty("accessToken").GetString();

            client.AddDefaultHeader("Authorization", $"Bearer {token}");
        }
    }
}