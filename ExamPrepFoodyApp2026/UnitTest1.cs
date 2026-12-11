using ExamPrepFoodyApp2026.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Reflection.Metadata;
using System.Text.Json;

namespace ExamPrepFoodyApp2026
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:81";

        private const string UserName = "roni321";

        private const string Password = "roni123";

        private static RestClient client = null;

        private static string lastCreatedFoodId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                userName = UserName,
                password = Password,
            });

            RestResponse loginResponse = await loginClient.ExecuteAsync(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed. " + loginResponse.Content);
            Assert.That(loginResponse.Content, Is.Not.Null.And.Not.Empty, "Access token is null or empty.");

            using JsonDocument document = JsonDocument.Parse(loginResponse.Content);
            string token = document.RootElement.GetProperty("accessToken").GetString();

            Assert.That(token, Is.Not.Null.And.Not.Empty, "Access token is null or empty");


            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            });
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateFood_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(new FoodDTO
            {
                Name = "Test food",
                Description = "Food created by an automated test."
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.FoodId, Is.Not.Null.And.Not.Empty);

            lastCreatedFoodId = response.Data.FoodId;
        }

        [Test, Order(2)]
        public async Task EditFoodTitle_ShouldSucceed()
        {
            Assert.That(lastCreatedFoodId, Is.Not.Null.And.Not.Empty);

            var request = new RestRequest($"/api/Food/Edit/{lastCreatedFoodId}", Method.Patch);
            request.AddJsonBody(new[]
            {
        new
        {
            path = "/name",
            op = "replace",
            value = "Edited test food"
        }
    });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Does.Contain("Successfully edited"));
        }

        [Test, Order(3)]
        public async Task GetAllFoods_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Food/All", Method.Get);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            using JsonDocument document = JsonDocument.Parse(response.Content);

            Assert.That(document.RootElement.ValueKind, Is.EqualTo(JsonValueKind.Array));
            Assert.That(document.RootElement.GetArrayLength(), Is.GreaterThan(0));
        }

        [Test, Order(4)]
        public async Task DeleteEditedFood_ShouldSucceed()
        {
            Assert.That(lastCreatedFoodId, Is.Not.Null.And.Not.Empty);

            var request = new RestRequest($"/api/Food/Delete/{lastCreatedFoodId}", Method.Delete);

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public async Task CreateFood_WithoutRequiredFields_ShouldFail()
        {
            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(new FoodDTO
            {
                Url = "https://picsum.photos/200/300.jpg"
            });

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }

        [Test, Order(6)]
        public async Task EditNonExistingFood_ShouldFail()
        {
            var request = new RestRequest("/api/Food/Edit/123", Method.Patch);
            request.AddJsonBody(new[]
            {
        new
        {
            path = "/name",
            op = "replace",
            value = "Edited non-existing food"
        }
    });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("No food revues..."));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingFood_ShouldFail()
        {
            var request = new RestRequest($"/api/Food/Delete/{Guid.NewGuid()}", Method.Delete);

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("Unable to delete this food revue!"));
        }
    }
}
