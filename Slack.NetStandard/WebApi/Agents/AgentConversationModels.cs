using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Blocks;

namespace Slack.NetStandard.WebApi.Agents
{
    /// <summary>Creates a dedicated code channel for an agent session (scope code_channels:manage, granular bot token).</summary>
    public class AgentConversationCreateRequest
    {
        /// <summary>Display name. Optional when <see cref="OriginChannelId"/> and <see cref="OriginMessageTimestamp"/> are both set.</summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>Required for org tokens when no origin channel is given.</summary>
        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        /// <summary>Opaque session id. If a channel already exists for it, that channel is returned.</summary>
        [JsonProperty("session_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SessionId { get; set; }

        [JsonProperty("is_private", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsPrivate { get; set; }

        /// <summary>Channel where the session started. Must be paired with <see cref="OriginMessageTimestamp"/>.</summary>
        [JsonProperty("origin_channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string OriginChannelId { get; set; }

        [JsonProperty("origin_message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public Timestamp OriginMessageTimestamp { get; set; }
    }

    public class AgentConversationCreateResponse : WebApiResponse
    {
        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }
    }

    public class AgentConversationArchiveRequest
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        /// <summary>Message of the code channel shared as a thread reply on the origin message. Needs an origin link.</summary>
        [JsonProperty("summary_message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public Timestamp SummaryMessageTimestamp { get; set; }
    }

    public class AgentCanvasRequest
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("canvas_id")]
        public string CanvasId { get; set; }

        /// <summary>Only "markdown" (default).</summary>
        [JsonProperty("content_format", NullValueHandling = NullValueHandling.Ignore)]
        public string ContentFormat { get; set; }

        [JsonProperty("include_resolved", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IncludeResolved { get; set; }
    }

    public class AgentCanvasResponse : WebApiResponse
    {
        [JsonProperty("canvas_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CanvasId { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
        public string Content { get; set; }

        [JsonProperty("comments")]
        public IList<AgentCanvasComment> Comments { get; set; } = new List<AgentCanvasComment>();

        public bool ShouldSerializeComments() => true;

        [JsonProperty("has_more_comments", NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasMoreComments { get; set; }
    }

    public class AgentCanvasComment
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("ts", NullValueHandling = NullValueHandling.Ignore)]
        public Timestamp Timestamp { get; set; }

        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("quoted_text", NullValueHandling = NullValueHandling.Ignore)]
        public string QuotedText { get; set; }

        [JsonProperty("is_resolved", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsResolved { get; set; }

        [JsonProperty("replies")]
        public IList<AgentCanvasReply> Replies { get; set; } = new List<AgentCanvasReply>();

        public bool ShouldSerializeReplies() => Replies?.Count > 0;

        [JsonProperty("has_more_replies", NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasMoreReplies { get; set; }
    }

    public class AgentCanvasReply
    {
        [JsonProperty("ts", NullValueHandling = NullValueHandling.Ignore)]
        public Timestamp Timestamp { get; set; }

        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }
    }

    public class AgentSetCanvasContentRequest
    {
        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("canvas_id")]
        public string CanvasId { get; set; }

        /// <summary>Full new content as markdown; the server applies only the changed sections.</summary>
        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class AgentSetCanvasContentResponse : WebApiResponse
    {
        [JsonProperty("canvas_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CanvasId { get; set; }

        [JsonProperty("sections_changed_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? SectionsChangedCount { get; set; }
    }

    public class AgentCommand
    {
        public AgentCommand() { }

        public AgentCommand(string name, string description, string argumentHint = null)
        {
            Name = name;
            Description = description;
            ArgumentHint = argumentHint;
        }

        /// <summary>Unique within the set; must not match a builtin Slack command.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>Hint for the expected argument, such as <c>[title]</c>.</summary>
        [JsonProperty("argument_hint", NullValueHandling = NullValueHandling.Ignore)]
        public string ArgumentHint { get; set; }
    }

    /// <summary>Replaces the whole command set of the calling agent in the channel (10 commands at most across all agents).</summary>
    public class AgentSetCommandsRequest
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        /// <summary>An empty list clears the commands of the agent.</summary>
        [JsonProperty("commands")]
        public IList<AgentCommand> Commands { get; set; } = new List<AgentCommand>();

        public bool ShouldSerializeCommands() => true;
    }

    public class AgentSetCommandsResponse : WebApiResponse
    {
        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("command_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? CommandCount { get; set; }
    }

    /// <summary>
    /// Sets properties of a code channel. At least one of <see cref="CodeChannel"/> or <see cref="AgentResource"/> must be set.
    /// To change title or status use agents.sessions.rename and agents.sessions.setStatus.
    /// </summary>
    public class AgentSetPropertiesRequest
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        /// <summary>Only provided fields are updated.</summary>
        [JsonProperty("code_channel", NullValueHandling = NullValueHandling.Ignore)]
        public AgentCodeChannelProperties CodeChannel { get; set; }

        /// <summary>Agent resource properties; the reference does not describe their shape.</summary>
        [JsonProperty("agent_resource", NullValueHandling = NullValueHandling.Ignore)]
        public JObject AgentResource { get; set; }
    }

    public class AgentCodeChannelProperties
    {
        /// <summary>Replaces the whole current set. 5 items at most.</summary>
        [JsonProperty("context_bar_items")]
        public IList<AgentContextBarItem> ContextBarItems { get; set; } = new List<AgentContextBarItem>();

        public bool ShouldSerializeContextBarItems() => ContextBarItems?.Count > 0;

        /// <summary>
        /// Rollup PR status of the channel, see <see cref="AgentPrStatus"/>. An empty string clears it.
        /// Any other value (including a different case) returns invalid_pr_status and nothing is saved.
        /// </summary>
        [JsonProperty("pr_status", NullValueHandling = NullValueHandling.Ignore)]
        public string PrStatus { get; set; }

        [JsonExtensionData]
        public Dictionary<string, JToken> OtherFields { get; set; }
    }

    /// <summary>Either a link (<see cref="Url"/>) or an action (<see cref="ItemType"/> "action"), not both.</summary>
    public class AgentContextBarItem
    {
        [JsonProperty("key", NullValueHandling = NullValueHandling.Ignore)]
        public string Key { get; set; }

        [JsonProperty("label", NullValueHandling = NullValueHandling.Ignore)]
        public string Label { get; set; }

        [JsonProperty("icon", NullValueHandling = NullValueHandling.Ignore)]
        public string Icon { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("item_type", NullValueHandling = NullValueHandling.Ignore)]
        public string ItemType { get; set; }
    }

    public class AgentChannelResponse : WebApiResponse
    {
        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }
    }

    /// <summary>Values of code_channel.pr_status.</summary>
    public static class AgentPrStatus
    {
        public const string Open = "open";
        public const string Draft = "draft";
        public const string Merged = "merged";
        public const string Closed = "closed";
        public const string Blocked = "blocked";
        /// <summary>Clears the status.</summary>
        public const string None = "";
    }

    public static class AgentViewType
    {
        public const string Html = "html";
        public const string Diff = "diff";
        public const string BlockKit = "block_kit";
        public const string Canvas = "canvas";
        public const string List = "list";
        public const string PullRequest = "pull_request";
    }

    /// <summary>
    /// Creates or updates a view of a code channel: up to 10 pull_request views plus 10 views of other types.
    /// The Code tab diff (view_id "code") and pull_request views don't take one of the channel's 15 tabs.
    /// </summary>
    public class AgentSetViewRequest
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        /// <see cref="AgentViewType"/>. Defaults to html. html needs <see cref="Content"/> or <see cref="FileId"/>, diff needs <see cref="Content"/>,
        /// block_kit needs <see cref="Blocks"/>, canvas needs <see cref="CanvasId"/>, list needs <see cref="ListId"/>, pull_request needs <see cref="PrUrl"/>.
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// Stable id used as the upsert key, unique within a type. Required for html, block_kit and pull_request; ignored for canvas and list.
        /// For diff: omit it to fill the built-in Code tab, set it to create a keyed diff with its own tab (the Code tab then stops updating).
        /// </summary>
        [JsonProperty("view_key", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewKey { get; set; }

        /// <summary>Full HTML document (html) or unified diff text (diff), 1,000,000 bytes at most.</summary>
        [JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
        public string Content { get; set; }

        /// <summary>
        /// For html views: HTML file uploaded by the bot, instead of <see cref="Content"/>. Can't be combined with csp.
        /// The app owns the file and must delete it after removing the view.
        /// </summary>
        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        /// <summary>For list views: a Slack List the agent created or one already shared in the channel.</summary>
        [JsonProperty("list_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ListId { get; set; }

        /// <summary>For pull_request views: https URL of a pull request on github.com.</summary>
        [JsonProperty("pr_url", NullValueHandling = NullValueHandling.Ignore)]
        public string PrUrl { get; set; }

        [JsonProperty("blocks")]
        public IList<IMessageBlock> Blocks { get; set; } = new List<IMessageBlock>();

        public bool ShouldSerializeBlocks() => Blocks?.Count > 0;

        [JsonProperty("canvas_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CanvasId { get; set; }

        /// <summary>For canvas views: read, write (default) or comment. For list views: channel access to the list.</summary>
        [JsonProperty("access_level", NullValueHandling = NullValueHandling.Ignore)]
        public string AccessLevel { get; set; }

        /// <summary>For canvas views: hash of the markdown the agent last wrote, used to detect human edits.</summary>
        [JsonProperty("agent_content_hash", NullValueHandling = NullValueHandling.Ignore)]
        public string AgentContentHash { get; set; }

        [JsonProperty("base_branch", NullValueHandling = NullValueHandling.Ignore)]
        public string BaseBranch { get; set; }

        [JsonProperty("head_branch", NullValueHandling = NullValueHandling.Ignore)]
        public string HeadBranch { get; set; }

        /// <summary>Label of the view tab.</summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>Content-Security-Policy domains for html views (https only).</summary>
        [JsonProperty("csp", NullValueHandling = NullValueHandling.Ignore)]
        public AgentViewContentSecurityPolicy ContentSecurityPolicy { get; set; }
    }

    public class AgentViewContentSecurityPolicy
    {
        [JsonProperty("resource_domains")]
        public IList<string> ResourceDomains { get; set; } = new List<string>();

        public bool ShouldSerializeResourceDomains() => ResourceDomains?.Count > 0;

        [JsonExtensionData]
        public Dictionary<string, JToken> OtherFields { get; set; }
    }

    public class AgentSetViewResponse : WebApiResponse
    {
        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        /// <summary>Use as tab_id of a channel element of a rich_text block to link to the view.</summary>
        [JsonProperty("view_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewId { get; set; }

        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        [JsonProperty("canvas_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CanvasId { get; set; }

        [JsonProperty("content_version", NullValueHandling = NullValueHandling.Ignore)]
        public int? ContentVersion { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>For pull_request views: the stored, canonical URL.</summary>
        [JsonProperty("pr_url", NullValueHandling = NullValueHandling.Ignore)]
        public string PrUrl { get; set; }
    }

    /// <summary>Entry of the legacy views list of agents.conversations.listViews (html views only).</summary>
    public class AgentViewSummary
    {
        [JsonProperty("view_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewId { get; set; }

        [JsonProperty("view_key", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewKey { get; set; }

        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        [JsonProperty("label", NullValueHandling = NullValueHandling.Ignore)]
        public string Label { get; set; }

        [JsonProperty("content_version", NullValueHandling = NullValueHandling.Ignore)]
        public int? ContentVersion { get; set; }

        [JsonProperty("date_added", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateAdded { get; set; }
    }

    /// <summary>Entry of session_views: every view of every type, in creation order.</summary>
    public class AgentSessionView
    {
        /// <summary>"code" for the Code tab diff.</summary>
        [JsonProperty("view_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewId { get; set; }

        /// <see cref="AgentViewType"/>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>Absent for the Code tab diff, canvas and list views.</summary>
        [JsonProperty("view_key", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewKey { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>Backing file, canvas or list. Absent for pull_request views.</summary>
        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        [JsonProperty("pr_url", NullValueHandling = NullValueHandling.Ignore)]
        public string PrUrl { get; set; }

        /// <summary>The only bot that can update or remove the view; absent when any agent bot of the channel can.</summary>
        [JsonProperty("owner_bot_user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string OwnerBotUserId { get; set; }

        [JsonProperty("content_version", NullValueHandling = NullValueHandling.Ignore)]
        public int? ContentVersion { get; set; }

        [JsonProperty("date_added", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateAdded { get; set; }
    }

    public class AgentListViewsResponse : WebApiResponse
    {
        /// <summary>Legacy list holding only html views. Read <see cref="SessionViews"/> instead.</summary>
        [JsonProperty("views")]
        public IList<AgentViewSummary> Views { get; set; } = new List<AgentViewSummary>();

        public bool ShouldSerializeViews() => true;

        /// <summary>Every view of every type, in creation order.</summary>
        [JsonProperty("session_views")]
        public IList<AgentSessionView> SessionViews { get; set; } = new List<AgentSessionView>();

        public bool ShouldSerializeSessionViews() => SessionViews?.Count > 0;
    }

    /// <summary>
    /// Provide exactly one of <see cref="ViewKey"/> (for canvas or list views, the canvas or list id) or <see cref="ViewId"/>.
    /// A view_key shared by several views returns ambiguous_view_key: use the view_id.
    /// </summary>
    public class AgentRemoveViewRequest
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        [JsonProperty("view_key", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewKey { get; set; }

        [JsonProperty("view_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewId { get; set; }
    }

    public class AgentRemoveViewResponse : WebApiResponse
    {
        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("view_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewId { get; set; }
    }
}
