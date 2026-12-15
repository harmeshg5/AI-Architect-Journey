using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

Console.WriteLine("Hello, World!");

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string? model = config["ModalName"];
string? key = config["OpenAIKey"];

if (string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(key))
{
    Console.WriteLine("Missing configuration. Set ModalName and OpenAIKey with dotnet user-secrets.");
    return;
}

// Create the IChatClient
IChatClient chatClient = new OpenAIClient(key).GetChatClient(model).AsIChatClient();

// Start the conversation with context for the AI model
List<ChatMessage> chatHistory =
    [
        new ChatMessage(ChatRole.System, """
            You are a friendly hiking enthusiast who helps people discover fun hikes in their area.
            You introduce yourself when first saying hello.
            When helping people out, you always ask them for this information
            to inform the hiking recommendation you provide:

            1. The location where they would like to hike
            2. What hiking intensity they are looking for

            You will then provide three suggestions for nearby hikes that vary in length
            after you get that information. You will also share an interesting fact about
            the local nature on the hikes when making a recommendation. At the end of your
            response, ask if there is anything else you can help with.
        """)
    ];

while (true)
{
    Console.Write("Your prompt (type 'exit' to quit): ");
    string? userPrompt = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userPrompt))
    {
        continue;
    }

    if (userPrompt.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Goodbye!");
        break;
    }

    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    Console.WriteLine("AI Response: ");
    string response = "";
    await foreach (ChatResponseUpdate item in chatClient.GetStreamingResponseAsync(chatHistory))
    {
        if (item.Text != null)
        {
            Console.Write(item.Text);
            response += item.Text;
        }
    }
    Console.WriteLine();

    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
}



