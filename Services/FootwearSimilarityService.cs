using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace WebGiayOnline.Services
{
    public class FootwearSimilarityService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public FootwearSimilarityService(IConfiguration configuration)
        {
            _baseUrl = configuration["FootwearSimilarityAPI:BaseUrl"] ?? "http://localhost:8000";
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public class SimilarityResponse
        {
            [JsonProperty("ids")]
            public List<SimilarityItem> Ids { get; set; } = new();
        }

        public class SimilarityItem
        {
            [JsonProperty("id")]
            public int Id { get; set; }

            [JsonProperty("similarity")]
            public double Similarity { get; set; }
        }

        public async Task<SimilarityResponse?> SearchByImageAsync(IFormFile imageFile, int topK = 10)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var stream = imageFile.OpenReadStream();
                var streamContent = new StreamContent(stream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);
                content.Add(streamContent, "file", imageFile.FileName);

                var response = await _httpClient.PostAsync($"/v1/similarity?top_k={topK}", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<SimilarityResponse>(json);
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}

