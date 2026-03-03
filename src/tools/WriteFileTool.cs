using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

namespace tools
{
    static class WriteFileTool
    {
        public static ChatTool GetTool()
        {
            ChatTool readFileTool = ChatTool.CreateFunctionTool(
                functionName: "write_file",
                functionDescription: "Write content to a file",
                functionParameters: BinaryData.FromBytes("""
                {
                    "type": "object",
                    "properties": {
                        "file_path": {
                            "type": "string",
                            "description": "The path to the file to write to"
                        },
                        "content": {
                            "type": "string",
                            "description": "The content to write to the file"
                        }
                    },
                    "required": [ "file_path", "content" ]
                }
                """u8.ToArray())
            );
            return readFileTool;
        }

        public static bool UseTool(WriteFileToolEnvelope writeFileToolEnvelope)
        {
            try
            {
                File.WriteAllText(writeFileToolEnvelope.FilePath, writeFileToolEnvelope.Content);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static WriteFileToolEnvelope GetEnvelopeFromChatTool(ChatToolCall toolCall)
        {
            var writeFileEnvelope = JsonSerializer.Deserialize<WriteFileToolEnvelope>(
                toolCall.FunctionArguments.ToString(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            if (writeFileEnvelope?.FilePath is not { Length: > 0 })
            {
                throw new InvalidDataException("Tool arguments missing required file_path.");
            }
            return writeFileEnvelope;
        }
    }
}
