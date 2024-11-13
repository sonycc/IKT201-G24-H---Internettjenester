using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using scrumfin.Models;

namespace scrumfin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            var articles = new List<NewsArticle>();

            try
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri("https://newsapi.org/v2/top-headlines?country=us&apiKey=48637137399742e98102683ec2fc013f"),
                    Headers =
                    {
                        { "X-Api-Key", "48637137399742e98102683ec2fc013f" }
                    }
                };

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode(); // Throws if not a 200-level status code

                var responseBody = await response.Content.ReadAsStringAsync();
                var newsData = JsonSerializer.Deserialize<NewsApiResponse>(responseBody);

                if (newsData != null && newsData.Articles != null)
                {
                    articles = newsData.Articles;
                }
                else
                {
                    _logger.LogWarning("No articles available from the API response.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to fetch news articles: {ex.Message}");
            }

            return View(articles); // Return the view with either the articles or an empty list
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}