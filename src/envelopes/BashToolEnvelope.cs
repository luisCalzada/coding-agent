using System.Text.Json.Serialization;

namespace tools
{
    // Envelope that mirrors the tool's JSON schema
    public class BashToolEnvelope
    {
        [JsonPropertyName("command")]
        public string Command { get; set; } = string.Empty;
    }
}
