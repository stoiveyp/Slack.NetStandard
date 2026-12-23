using Newtonsoft.Json;

namespace Slack.NetStandard.Objects
{
    /// <summary>Team taking part in a Slack Connect channel or invite.</summary>
    public class SharedChannelTeam
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("avatar_base_url", NullValueHandling = NullValueHandling.Ignore)]
        public string AvatarBaseUrl { get; set; }

        [JsonProperty("domain", NullValueHandling = NullValueHandling.Ignore)]
        public string Domain { get; set; }

        [JsonProperty("icon", NullValueHandling = NullValueHandling.Ignore)]
        public SharedChannelTeamIcon Icon { get; set; }

        [JsonProperty("is_verified", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsVerified { get; set; }

        [JsonProperty("requires_sponsorship", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RequiresSponsorship { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public int? DateCreated { get; set; }
    }

    /// <summary>Icon of a team; sizes vary with the endpoint.</summary>
    public class SharedChannelTeamIcon
    {
        [JsonProperty("image_34", NullValueHandling = NullValueHandling.Ignore)]
        public string Image34 { get; set; }

        [JsonProperty("image_44", NullValueHandling = NullValueHandling.Ignore)]
        public string Image44 { get; set; }

        [JsonProperty("image_68", NullValueHandling = NullValueHandling.Ignore)]
        public string Image68 { get; set; }

        [JsonProperty("image_88", NullValueHandling = NullValueHandling.Ignore)]
        public string Image88 { get; set; }

        [JsonProperty("image_102", NullValueHandling = NullValueHandling.Ignore)]
        public string Image102 { get; set; }

        [JsonProperty("image_132", NullValueHandling = NullValueHandling.Ignore)]
        public string Image132 { get; set; }

        [JsonProperty("image_230", NullValueHandling = NullValueHandling.Ignore)]
        public string Image230 { get; set; }

        [JsonProperty("image_default", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ImageDefault { get; set; }
    }
}
