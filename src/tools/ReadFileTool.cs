using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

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
    }
}
