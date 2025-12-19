using System.Threading.Tasks;

namespace LLMDesktopChatBot.Services
{
    public class FakeAIService
    {
        public async Task<string> SendMessageAsync(string userMessage)
        {
            // Gerçek API varmış gibi gecikme
            await Task.Delay(800);

            userMessage = userMessage.ToLower();

            if (userMessage.Contains("merhaba"))
                return "Merhaba 😊 Size nasıl yardımcı olabilirim?";

            if (userMessage.Contains("nasılsın"))
                return "İyiyim, teşekkür ederim. Sen nasılsın?";

            if (userMessage.Contains("adın ne"))
                return "Ben LLMDesktopChatBot 🤖";

            if (userMessage.Contains("teşekkür"))
                return "Rica ederim 🌸";

            // Varsayılan cevap
            return "Bu konuda henüz eğitilmedim ama öğreniyorum 🙂";
        }
    }
}
