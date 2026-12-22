using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Apps
{
    /// <summary>Installs a managed app without the OAuth flow. Set <see cref="TeamId"/> or <see cref="TeamIds"/>, not both.</summary>
    public class ManagedInstallRequest
    {
        public ManagedInstallRequest() { }

        public ManagedInstallRequest(string appId)
        {
            AppId = appId;
        }

        [JsonProperty("app_id")]
        public string AppId { get; set; }

        /// <summary>One workspace, or the enterprise id for every workspace. Ignored with a workspace-level token.</summary>
        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        /// <summary>1 to 100 workspace ids. Ignored with a workspace-level token.</summary>
        [JsonProperty("team_ids", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string> TeamIds { get; set; } = new List<string>();

        /// <summary>For an install on every workspace: don't grant the app on workspaces created later.</summary>
        [JsonProperty("exclude_future_workspaces", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ExcludeFutureWorkspaces { get; set; }

        /// <summary>Subset of the configured bot scopes; null requests all of them.</summary>
        [JsonProperty("bot_scopes", NullValueHandling = NullValueHandling.Ignore), AcceptedArray]
        public string[] BotScopes { get; set; }

        /// <summary>Subset of the configured user scopes; null requests all of them. User tokens only.</summary>
        [JsonProperty("user_scopes", NullValueHandling = NullValueHandling.Ignore), AcceptedArray]
        public string[] UserScopes { get; set; }

        /// <summary>Files an admin approval request when the install needs one. User tokens only.</summary>
        [JsonProperty("request_approval", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RequestApproval { get; set; }

        /// <summary>Plain text without &lt; or &gt;, maximum 1000 characters.</summary>
        [JsonProperty("approval_request_reason", NullValueHandling = NullValueHandling.Ignore)]
        public string ApprovalRequestReason { get; set; }

        public bool ShouldSerializeTeamIds() => TeamIds?.Any() ?? false;
    }

    public class ManagedInstallResponse : WebApiResponse
    {
        [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppId { get; set; }

        /// <summary>Workspace or organization of the calling token, not necessarily the requested one: see <see cref="TeamIds"/>.</summary>
        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        /// <summary>Workspaces the call acted on.</summary>
        [JsonProperty("team_ids", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string> TeamIds { get; set; } = new List<string>();

        public bool ShouldSerializeTeamIds() => TeamIds?.Any() ?? false;

        [JsonProperty("api_access_tokens", NullValueHandling = NullValueHandling.Ignore)]
        public ManagedAppTokens ApiAccessTokens { get; set; }

        /// <summary>On some errors: URL to redirect the user to for a standard OAuth install.</summary>
        [JsonProperty("oauth_authorize_url", NullValueHandling = NullValueHandling.Ignore)]
        public string OAuthAuthorizeUrl { get; set; }

        /// <summary>On app_approval_request_pending: approval request filed by this call.</summary>
        [JsonProperty("request_id", NullValueHandling = NullValueHandling.Ignore)]
        public string RequestId { get; set; }
    }

    public class ManagedAppTokens
    {
        /// <summary>Present only when the manifest has bot scopes; can be an empty string.</summary>
        [JsonProperty("bot_access_token", NullValueHandling = NullValueHandling.Ignore)]
        public string BotAccessToken { get; set; }

        /// <summary>Present only when Socket Mode is on.</summary>
        [JsonProperty("app_level_token", NullValueHandling = NullValueHandling.Ignore)]
        public string AppLevelToken { get; set; }

        [JsonExtensionData]
        public Dictionary<string, object> OtherFields { get; set; }
    }

    public class ListCollaboratorsResponse : WebApiResponse<ResponseMetadataCursor>
    {
        [JsonProperty("collaborators", NullValueHandling = NullValueHandling.Ignore)]
        public IList<AppCollaborator> Collaborators { get; set; } = new List<AppCollaborator>();

        public bool ShouldSerializeCollaborators() => Collaborators?.Any() ?? false;
    }

    public class AppCollaborator
    {
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    public class RemoveCollaboratorResponse : WebApiResponse
    {
        /// <summary>Always contains a reminder to rotate the secrets the removed collaborator had access to.</summary>
        [JsonProperty("warnings", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string> Warnings { get; set; } = new List<string>();

        public bool ShouldSerializeWarnings() => Warnings?.Any() ?? false;
    }
}
