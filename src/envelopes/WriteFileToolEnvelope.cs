using System.Text.Json.Serialization;

namespace tools
{
    // Envelope that mirrors the tool's JSON schema
    public class WriteFileToolEnvelope
    {
        [JsonPropertyName("file_path")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}
