using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

var prompt = "";

// Code to grab the prompt passed by the user when calling it through the cli.
// prompt should be passed under the -p flag, so we are looking for the flag to get the prompt
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "-p" && i + 1 < args.Length)
    {
        prompt = args[i + 1];
        break;
    }
}

if (string.IsNullOrEmpty(prompt))
{
    throw new Exception("Prompt must not be empty");
}

var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
var baseUrl = Environment.GetEnvironmentVariable("OPENROUTER_BASE_URL") ?? "https://openrouter.ai/api/v1";

if (string.IsNullOrEmpty(apiKey))
{
    throw new Exception("OPENROUTER_API_KEY is not set");
}

var client = new ChatClient(
    model: "anthropic/claude-haiku-4.5",
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
);

ChatTool readFileTool = ChatTool.CreateFunctionTool(
    functionName: "read_file",
    functionDescription: "Read and return the contents of a file",
    functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "file_path": {
                    "type": "string",
                    "description": "The path to the file to read"
                }
            },
            "required": [ "file_path" ]
        }
        """u8.ToArray())
);
var chatCompletionOptions = new ChatCompletionOptions();
chatCompletionOptions.Tools.Add(readFileTool);


ChatCompletion response = client.CompleteChat(
    [new UserChatMessage(prompt)],
    chatCompletionOptions
);

if (response.Content == null || response.Content.Count == 0)
{
    throw new Exception("No choices in response");
}

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.Error.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the line below to pass the first stage
Console.Write(response.Content[0].Text);
