using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Diagnostics;
using System.Text.Json;

namespace tools
{
    static class BashTool
    {
        public static ChatTool GetTool()
        {
            ChatTool bashTool = ChatTool.CreateFunctionTool(
                functionName: "bash",
                functionDescription: "Execute a shell command",
                functionParameters: BinaryData.FromBytes("""
                {
                    "type": "object",
                    "properties": {
                        "command": {
                            "type": "string",
                            "description": "The command to execute"
                        }
                    },
                    "required": [ "command" ]
                }
                """u8.ToArray())
            );
            return bashTool;
        }

        public static string UseTool(BashToolEnvelope bashToolEnvelope)
        {
            try
            {
                var process = new Process();
                process.StartInfo.FileName = "/bin/bash";
                process.StartInfo.Arguments = $"-c \"{bashToolEnvelope.Command}\"";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.CreateNoWindow = true;

                process.Start();
                
                var output = process.StandardOutput.ReadToEnd();
                var errorOutput = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (!string.IsNullOrEmpty(errorOutput))
                {
                    return errorOutput;
                }
                return output;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static BashToolEnvelope GetEnvelopeFromChatTool(ChatToolCall toolCall)
        {
            var bashEnvelope = JsonSerializer.Deserialize<BashToolEnvelope>(
                toolCall.FunctionArguments.ToString(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            if (bashEnvelope?.Command is not { Length: > 0 })
            {
                throw new InvalidDataException("Tool arguments missing required command.");
            }
            return bashEnvelope;
        }
    }
}
