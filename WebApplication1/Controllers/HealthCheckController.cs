using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthCheckController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public HealthCheckController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpPost]
        public async Task<IActionResult> CheckHealth([FromBody] HealthCheckRequest request)
        {
            try
            {
                var response = await _httpClient.GetAsync(request.Url);

                return Ok(new
                {
                    statusCode = (int)response.StatusCode,
                    isSuccess = response.IsSuccessStatusCode
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    isSuccess = false,
                    message = ex.Message
                });
            }
        }
    }

    public class HealthCheckRequest
    {
        public string Url { get; set; }
    }
}