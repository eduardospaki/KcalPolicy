using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace KcalPolicy.AI
{
    public class KcalService
    {
        const string chatClientId = "gpt-5.2";

        const string patToken = ""; // -> get a token at http://platform.openai.com/

        const string contextPrompt = @"
            You are analyzing a picture of a food and you need to count calories of this food.
            For that you need to provide a structured JSON for a DTO to integrate that info with others softwares.
            This JSON should contain:
            - Food Accuracy: The confidence scoring of the picture contains a food, in decimal format.
            - Food Name: The food name, in string format.
            - Food Name Accuracy: The confidence scoring about the food name, in decimal format.
            - Calories: Total amount estimated of calorie4s in the food picture, in decimal format.

            The JSON should be something like this:
            {
	            FoodAccuracy: 90.0,
	            FoodName: ""Cheese Pizza"",
	            FoodNameAccuracy: 90.0,
	            Calories: 800,
            }
        ";

        private readonly ChatMessage messageContext;
        private readonly IChatClient chatClient;

        public KcalService()
        {
            var credential = new ApiKeyCredential(patToken);
            
            messageContext = new ChatMessage(ChatRole.System, contextPrompt);
            chatClient = new OpenAIClient(credential).GetChatClient(chatClientId).AsIChatClient();
        }

        public async Task<KcalJsonResult> GetJsonResponseAsync(byte[] picture, string contentType) 
        {
            var content = new DataContent(picture, contentType);
            var pictureMessage = new ChatMessage(ChatRole.User, [content]);
            var response = await chatClient.GetResponseAsync([messageContext, pictureMessage]);

            var result = new KcalJsonResult(response.Messages.FirstOrDefault()?.Text);

            return result;
        }
    }
}
