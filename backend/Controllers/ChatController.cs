using Microsoft.AspNetCore.Mvc;
using ChatBotAPI.Models;
using ChatBotAPI.Services;

namespace ChatBotAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly AzureOpenAIService _openAIService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(AzureOpenAIService openAIService, ILogger<ChatController> logger)
    {
        _openAIService = openAIService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Post([FromBody] ChatRequest request)
    {
        _logger.LogInformation("Received chat message: {Message}", request.Message);

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message cannot be empty" });
        }

        try
        {
            var reply = await _openAIService.GetChatCompletionAsync(
                request.Message, 
                request.History);

            var response = new ChatResponse
            {
                Reply = reply,
                Timestamp = DateTime.UtcNow
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return StatusCode(500, new { error = "Failed to process request" });
        }
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "Chat API is working!", timestamp = DateTime.UtcNow });
    }
}
