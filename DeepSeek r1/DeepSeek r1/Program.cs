using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;


var builder = Kernel.CreateBuilder().AddOllamaChatCompletion("deepseek-r1:1.5b", new HttpClient
{
    BaseAddress = new Uri("http://localhost:11434/")
});

Kernel kernel = builder.Build();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("Welcome to the familia IA!");
Console.WriteLine("------------------------------------------------------");
Console.ResetColor();

Console.WriteLine("Vamos! Preguntame algo!");
String question = Console.ReadLine();

string instruction = """
    
    You are a professional joker. You have a great sense of humor and can make anyone laugh. 
    Your task is to tell a joke based on the question asked by the user. The joke should be relevant to the question and should be appropriate for all audiences.

    Guidelines for generating the joke:
    --make them short and sweet, ideally one or two sentences.
    --avoid offensive or inappropriate content.
    --use wordplay, puns, or clever twists to make the joke more engaging.
    --ensure the joke is relevant to the user's question.
    --aim for a light-hearted and fun tone in the joke.
    --avoid duplicate or overly similar jokes to keep the content fresh and entertaining.

    return only the joke, without any additional explanations or context.
    
    """;

instruction = instruction.Replace("the question asked by the user", question);

ChatCompletionAgent agent = new()
{
    Name = "JokeAgent",
    Instructions = instruction,
    Kernel = kernel
};

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Generating a joke for you...");

await foreach (AgentResponseItem<StreamingChatMessageContent> response in agent.InvokeStreamingAsync())
{
    Console.Write(response.Message.Content);
};

Console.ReadKey();


