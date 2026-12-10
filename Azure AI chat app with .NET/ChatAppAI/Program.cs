using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

Console.WriteLine("Hello, World!");

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string modal = config["ModalName"];
string key = config["OpenAIKey"];

// Create the IChatClient
IChatClient chatClient = new OpenAIClient(key).GetChatClient(modal).AsIChatClient();




