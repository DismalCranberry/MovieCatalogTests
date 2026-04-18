using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json;

namespace MovieCatalog.Tests
{
    [TestFixture]
    public class TaskTests : BaseTest
    {
        private static string createdMovieId = null!;

        [Test, Order(1)]
        public void CreateMovie()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(new
            {
                title = "The Boys",
                description = "The Boys is an irreverent take on what happens when superheroes, who are as popular as celebrities, as influential as politicians and as revered as Gods, abuse their superpowers rather than use them for good."
            });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var body = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(body!.Movie, Is.Not.Null);
            Assert.That(body.Movie!.Id, Is.Not.Null.And.Not.Empty);
            Assert.That(body.Msg, Is.EqualTo("Movie created successfully!"));

            createdMovieId = body.Movie.Id!;
            Console.WriteLine(response.Content);
        }

        [Test, Order(2)]
        public void EditMovie()
        {
            var request = new RestRequest($"/Movie/Edit?movieId={createdMovieId}", Method.Put);

            request.AddJsonBody(new
            {
                title = "Edited Movie",
                description = "Edited Description"
            });

            var response = client.Execute(request);

            var body = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(body.Msg, Is.EqualTo("Movie edited successfully!"));
        }

        [Test, Order(3)]
        public void GetAllMovies()
        {
            var request = new RestRequest("/Catalog/All", Method.Get);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var movies = JsonSerializer.Deserialize<List<MovieDto>>(response.Content!);

            Assert.That(movies, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteMovie()
        {
            var request = new RestRequest($"/Movie/Delete?movieId={createdMovieId}", Method.Delete);

            var response = client.Execute(request);

            var body = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(body.Msg, Is.EqualTo("Movie deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateMovieWithoutRequiredFields()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(new { });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditNonExistingMovie()
        {
            var request = new RestRequest("/Movie/Edit?movieId=invalid-id", Method.Put);

            request.AddJsonBody(new
            {
                title = "Testhgfy",
                description = "Testfhgd"
            });

            var response = client.Execute(request);

            var body = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(body.Msg, Does.Contain("Unable to edit"));
        }

        [Test, Order(7)]
        public void DeleteNonExistingMovie()
        {
            var request = new RestRequest("/Movie/Delete?movieId=invalid-id", Method.Delete);

            var response = client.Execute(request);

            var body = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(body.Msg, Does.Contain("Unable to delete"));
        }
    }
}