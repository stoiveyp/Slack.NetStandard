using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Slack.NetStandard.Emums;
using Slack.NetStandard.Messages;
using Slack.NetStandard.Messages.Blocks;
using System.Linq;
using Slack.NetStandard.Messages.StreamChunks;

namespace Slack.NetStandard.WebApi.Chat;

/// <summary>
/// Stops a streaming conversation.
/// </summary>
/// <remarks>https://docs.slack.dev/reference/methods/chat.stopStream</remarks>
public class StopStreamRequest
{
    [JsonProperty("channel")]
    public string Channel { get; set; }

    [JsonProperty("ts")]
    public Timestamp Timestamp { get; set; }
    
    /// <summary>
    /// Accepts message text formatted in markdown. Limit this field to 12,000 characters. This text is what will be appended to the message received so far.
    /// </summary>
    [JsonProperty("markdown_text", NullValueHandling = NullValueHandling.Ignore)]
    public string MarkdownText { get; set; }
    
    [JsonProperty("chunks", NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
    public IList<IStreamChunk> Chunks { get; set; } = null;
    
    /// <summary>
    /// A list of blocks that will be rendered at the bottom of the finalized message.
    /// </summary>
    [JsonProperty("blocks", NullValueHandling = NullValueHandling.Ignore)]
    public IList<IMessageBlock> Blocks { get; set; } = new List<IMessageBlock>();
    
    /// <summary>
    /// JSON object with event_type and event_payload fields, presented as a URL-encoded string. Metadata you post to Slack is accessible to any app or user who is a member of that workspace.
    /// </summary>
    [JsonProperty("metadata",NullValueHandling = NullValueHandling.Ignore)]
    public MessageMetadata Metadata { get; set; }

    /// <summary>
    /// The agent session status to set after stopping the stream. Slack defaults to active when not provided.
    /// </summary>
    [JsonProperty("session_status", NullValueHandling = NullValueHandling.Ignore), JsonConverter(typeof(StringEnumConverter))]
    public AgentSessionStatus? SessionStatus { get; set; }

    public bool ShouldSerializeBlocks() => Blocks?.Any() ?? false;
    public bool ShouldSerializeChunks() => Chunks?.Any() ?? false;
}