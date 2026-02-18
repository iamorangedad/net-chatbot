using Azure.AI.OpenAI;
using ChatBotAPI.Models;

namespace ChatBotAPI.Services;

public class AzureOpenAIService
{
    private readonly OpenAIClient _client;
    private readonly string _deploymentName;

    public AzureOpenAIService(IConfiguration configuration)
    {
        var endpoint = configuration["AzureOpenAI:Endpoint"];
        var apiKey = configuration["AzureOpenAI:ApiKey"];
        _deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-35-turbo";

        // 如果环境变量存在，优先使用环境变量
        endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? endpoint;
        apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY") ?? apiKey;
        _deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT") ?? _deploymentName;

        if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("Azure OpenAI endpoint and API key must be configured.");
        }

        _client = new OpenAIClient(new Uri(endpoint), new Azure.AzureKeyCredential(apiKey));
    }

    public async Task<string> GetChatCompletionAsync(string userMessage, List<ChatMessage>? history = null)
    {
        try
        {
            var messages = new List<Azure.AI.OpenAI.ChatMessage>();
            
            // 添加系统提示
            messages.Add(new Azure.AI.OpenAI.ChatMessage(
                Azure.AI.OpenAI.ChatRole.System, 
                "You are a helpful assistant."));
            
            // 添加历史消息
            if (history != null)
            {
                foreach (var msg in history)
                {
                    var role = msg.Role switch
                    {
                        "user" => Azure.AI.OpenAI.ChatRole.User,
                        "assistant" => Azure.AI.OpenAI.ChatRole.Assistant,
                        _ => Azure.AI.OpenAI.ChatRole.User
                    };
                    messages.Add(new Azure.AI.OpenAI.ChatMessage(role, msg.Content));
                }
            }
            
            // 添加当前消息
            messages.Add(new Azure.AI.OpenAI.ChatMessage(
                Azure.AI.OpenAI.ChatRole.User, 
                userMessage));

            var options = new ChatCompletionsOptions(_deploymentName, messages)
            {
                MaxTokens = 800,
                Temperature = 0.7f
            };

            var response = await _client.GetChatCompletionsAsync(options);
            return response.Value.Choices[0].Message.Content;
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }
}
