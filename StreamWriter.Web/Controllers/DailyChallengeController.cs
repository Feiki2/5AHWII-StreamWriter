using Microsoft.AspNetCore.Mvc;

namespace StreamWriter.Web.Controllers
{
    [Route("daily-challenge")]
    [ApiController]
    public class DailyChallengeController : ControllerBase
    {
        private readonly IDailyChallengeTextGenerator _dailyChallengeTextGenerator;
        private readonly ILogger<DailyChallengeController> _logger;

        public DailyChallengeController(
            IDailyChallengeTextGenerator dailyChallengeTextGenerator,
            ILogger<DailyChallengeController> logger)
        {
            _dailyChallengeTextGenerator = dailyChallengeTextGenerator;
            _logger = logger;
        }

        [HttpGet("text")]
        public async Task<ActionResult<string>> GetDailyChallengeText()
        {
            try
            {
                string text = await _dailyChallengeTextGenerator.GetText();
                return text;
            }
            catch (TextServerUnavailableException ex)
            {
                _logger.LogWarning(ex, "Daily challenge text could not be loaded.");

                // Exception-Meldung als normaler Text zurückgeben -> wird auf der Seite als Schreibtext angezeigt
                return new ContentResult
                {
                    StatusCode = StatusCodes.Status503ServiceUnavailable,
                    Content = ex.Message,
                    ContentType = "text/plain; charset=utf-8"
                };
            }
        }
    }
}
