using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

namespace tools
{
    static class ReadFileTool
    {
        public static ChatTool GetTool()
        {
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
            return readFileTool;
        }

        public static String UseTool(String filePath)
        {
            
            return File.ReadAllText(filePath);
        }

        public static ReadFileToolEnvelope GetEnvelopeFromChatTool(ChatToolCall toolCall)
        {
            var readFileEnvelope = JsonSerializer.Deserialize<ReadFileToolEnvelope>(
                toolCall.FunctionArguments.ToString(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            if (readFileEnvelope?.FilePath is not { Length: > 0 })
            {
                throw new InvalidDataException("Tool arguments missing required file_path.");
            }
            return readFileEnvelope;
        }
    }
}
