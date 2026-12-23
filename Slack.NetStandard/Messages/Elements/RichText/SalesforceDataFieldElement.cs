using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class SalesforceDataFieldElement : StyledRichTextElement
    {
        public const string ElementName = "salesforce_data_field";

        [JsonProperty("salesforce_record_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SalesforceRecordId { get; set; }

        [JsonProperty("salesforce_field_label", NullValueHandling = NullValueHandling.Ignore)]
        public string SalesforceFieldLabel { get; set; }

        [JsonProperty("salesforce_field_api_name", NullValueHandling = NullValueHandling.Ignore)]
        public string SalesforceFieldApiName { get; set; }

        [JsonProperty("salesforce_include_field_label", NullValueHandling = NullValueHandling.Ignore)]
        public bool? SalesforceIncludeFieldLabel { get; set; }

        public override string Type => ElementName;
    }
}
