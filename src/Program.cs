using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using tools;
using System.IO;
using System.Text.Json;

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

var readFileTool = ReadFileTool.GetTool();
var writeFileTool = WriteFileTool.GetTool();
var bashTool = BashTool.GetTool();

ChatCompletionOptions chatCompletionOptions = new()
{
    Tools = {readFileTool, writeFileTool, bashTool},
};

List<ChatMessage> messagesHistory = [new UserChatMessage(prompt)];
var modelIsWorking = true;
var t = new BashToolEnvelope();
t.Command = "rm README.old";
BashTool.UseTool(t);
while (modelIsWorking)
{
    ChatCompletion response = client.CompleteChat(
        messagesHistory,
        chatCompletionOptions
    );
    messagesHistory.Add(new AssistantChatMessage(response));

    // Is the LLM done processing?
    if (response.FinishReason == ChatFinishReason.Stop)
    {
        modelIsWorking = false;
        Console.WriteLine(response.Content.First().Text);
    }

    if (response.ToolCalls != null && response.ToolCalls.Count > 0)
    {
        var toolCall = response.ToolCalls.First();
        if (toolCall.FunctionName.Equals("read_file"))
        {
            var readFileEnvelope = ReadFileTool.GetEnvelopeFromChatTool(toolCall);
            var fileContents = ReadFileTool.UseTool(readFileEnvelope.FilePath);
            var toolCallResponse = new ToolChatMessage(toolCall.Id, fileContents);
            messagesHistory.Add(toolCallResponse);
        }
        if (toolCall.FunctionName.Equals("write_file"))
        {
            var writeFileEnvelope = WriteFileTool.GetEnvelopeFromChatTool(toolCall);
            if (WriteFileTool.UseTool(writeFileEnvelope))
            {
                var toolCallResponse = new ToolChatMessage(toolCall.Id, "Successfully wrote to file");
                messagesHistory.Add(toolCallResponse);
            }
        }
        if (toolCall.FunctionName.Equals("bash"))
        {
            var bashEnvelope = BashTool.GetEnvelopeFromChatTool(toolCall);
            var commandResult = BashTool.UseTool(bashEnvelope);
            var toolCallResponse = new ToolChatMessage(toolCall.Id, commandResult);
            messagesHistory.Add(toolCallResponse);
        }
    }
}

