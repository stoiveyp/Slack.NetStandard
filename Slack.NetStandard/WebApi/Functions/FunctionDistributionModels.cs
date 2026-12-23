using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Functions
{
    /// <summary>How a custom function can be distributed.</summary>
    public static class FunctionPermissionType
    {
        public const string Everyone = "everyone";
        public const string AppCollaborators = "app_collaborators";
        public const string NamedEntities = "named_entities";
        public const string System = "system";
    }

    /// <summary>Identifies a function: by <see cref="FunctionId"/>, or by <see cref="FunctionCallbackId"/> together with <see cref="FunctionAppId"/>.</summary>
    public class FunctionDistributionRequest
    {
        [JsonProperty("function_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionId { get; set; }

        /// <summary>Callback id defined in the definition file of the function.</summary>
        [JsonProperty("function_callback_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionCallbackId { get; set; }

        [JsonProperty("function_app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionAppId { get; set; }

        [JsonProperty("user_ids")]
        public IList<string> UserIds { get; set; } = new List<string>();

        public bool ShouldSerializeUserIds() => UserIds?.Count > 0;
    }

    /// <summary>Request of functions.distributions.permissions.list (no user ids).</summary>
    public class FunctionDistributionListRequest
    {
        [JsonProperty("function_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionId { get; set; }

        [JsonProperty("function_callback_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionCallbackId { get; set; }

        [JsonProperty("function_app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionAppId { get; set; }
    }

    public class FunctionDistributionSetRequest : FunctionDistributionRequest
    {
        /// <see cref="FunctionPermissionType"/>
        [JsonProperty("permission_type", NullValueHandling = NullValueHandling.Ignore)]
        public string PermissionType { get; set; }

        /// <summary>Teams allowed when the type is named_entities, 50 at most.</summary>
        [JsonProperty("team_ids")]
        public IList<string> TeamIds { get; set; } = new List<string>();

        public bool ShouldSerializeTeamIds() => TeamIds?.Count > 0;

        /// <summary>Organizations allowed when the type is named_entities, 50 at most.</summary>
        [JsonProperty("org_ids")]
        public IList<string> OrgIds { get; set; } = new List<string>();

        public bool ShouldSerializeOrgIds() => OrgIds?.Count > 0;
    }

    public class FunctionDistributionResponse : WebApiResponse
    {
        [JsonProperty("permission_type", NullValueHandling = NullValueHandling.Ignore)]
        public string PermissionType { get; set; }

        [JsonProperty("users")]
        public IList<FunctionDistributionUser> Users { get; set; } = new List<FunctionDistributionUser>();

        public bool ShouldSerializeUsers() => Users?.Count > 0;
    }

    public class FunctionDistributionUser
    {
        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("username", NullValueHandling = NullValueHandling.Ignore)]
        public string Username { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }
    }
}
