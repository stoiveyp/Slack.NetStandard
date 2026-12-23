using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.Messages.Blocks
{
    public class Image : IMessageBlock
    {
        public Image(){}

        public Image(string imageUrl, string altText)
        {
            ImageUrl = imageUrl;
            AltText = altText;
        }

        [JsonProperty("type")]
        public string Type => nameof(Image).ToLower();

        [JsonProperty("image_url", NullValueHandling = NullValueHandling.Ignore)]
        public string ImageUrl { get; set; }

        [JsonProperty("slack_file", NullValueHandling = NullValueHandling.Ignore)]
        public SlackFile SlackFile { get; set; }

        [JsonProperty("alt_text")]
        public string AltText { get; set; }

        [JsonProperty("title",NullValueHandling = NullValueHandling.Ignore)]
        public PlainText Title { get; set; }

        [JsonProperty("block_id",NullValueHandling = NullValueHandling.Ignore)]
        public string BlockId { get; set; }

        /// <summary>Width of the image in pixels. Not documented in the Block Kit reference.</summary>
        [Experimental(ExperimentalFeatures.DiagnosticId)]
        [JsonProperty("image_width", NullValueHandling = NullValueHandling.Ignore)]
        public int? ImageWidth { get; set; }

        /// <summary>Height of the image in pixels. Not documented in the Block Kit reference.</summary>
        [Experimental(ExperimentalFeatures.DiagnosticId)]
        [JsonProperty("image_height", NullValueHandling = NullValueHandling.Ignore)]
        public int? ImageHeight { get; set; }

        /// <summary>Size of the image in bytes. Not documented in the Block Kit reference.</summary>
        [Experimental(ExperimentalFeatures.DiagnosticId)]
        [JsonProperty("image_bytes", NullValueHandling = NullValueHandling.Ignore)]
        public int? ImageBytes { get; set; }

        /// <summary>Fallback text for clients that cannot render the image. Not documented in the Block Kit reference.</summary>
        [Experimental(ExperimentalFeatures.DiagnosticId)]
        [JsonProperty("fallback", NullValueHandling = NullValueHandling.Ignore)]
        public string Fallback { get; set; }
    }
}