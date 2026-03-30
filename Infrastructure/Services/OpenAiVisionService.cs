using Azure;
using Azure.AI.OpenAI;
using Azure.AI.Vision.ImageAnalysis;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

namespace Infrastructure.Services
{
    public class OpenAIVisionService
    {
        private readonly ChatClient _chatClient;

        private const string SystemPrompt =
            "You are a technical support assistant. " +
            "The user will provide a screenshot from a helpdesk ticket. " +
            "Describe what you see concisely: what application or screen is shown, " +
            "any visible error messages, and the likely problem being reported. " +
            "Keep the response under 3 sentences.";

        public OpenAIVisionService(OpenAIVisionOptions options)
        {
            var azureClient = new AzureOpenAIClient(
                new Uri(options.Endpoint),
                new AzureKeyCredential(options.ApiKey)
            );
            _chatClient = azureClient.GetChatClient(options.DeploymentName);
        }

        public async Task<string?> DescribeScreenshotFromUrlAsync(string imageUrl, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new ArgumentException("Image URL cannot be empty.", nameof(imageUrl));

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(SystemPrompt),
                new UserChatMessage(
                    ChatMessageContentPart.CreateTextPart("Please describe this helpdesk screenshot:"),
                    ChatMessageContentPart.CreateImagePart(new Uri(imageUrl))
                )
            };

            return await SendAsync(messages, ct);
        }

        private async Task<string?> SendAsync(List<ChatMessage> messages, CancellationToken ct)
        {
            var response = await _chatClient.CompleteChatAsync(messages, cancellationToken: ct);
            return response.Value.Content[0].Text;
        }
    }
}
