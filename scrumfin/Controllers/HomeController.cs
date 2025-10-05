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

            using var client = new HttpClient();
            // Add a User-Agent header to identify your application
            client.DefaultRequestHeaders.Add("User-Agent", "MyFinanceApp/1.0");

            var url = "https://newsapi.org/v2/top-headlines?category=business&country=us&apiKey=7405ecfe9e8a45c5b8bfd5e4e790e9ac";
            var response = await client.GetAsync(url);
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Response Body:");
            Console.WriteLine(responseBody);

            if (response.IsSuccessStatusCode)
            {
                var newsData = JsonSerializer.Deserialize<NewsApiResponse>(responseBody);

                if (newsData != null && newsData.Articles != null)
                {
                    articles = newsData.Articles;
                }
                else
                {
                    Console.WriteLine("No articles available from the API response.");
                }
            }
            else
            {
                Console.WriteLine("An error occurred:");
                Console.WriteLine(responseBody);
            }

            return View(articles);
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