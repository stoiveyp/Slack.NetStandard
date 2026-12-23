using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Apps;

public class DatastoreCountRequest
{
    public DatastoreCountRequest(string datastore)
    {
        Datastore = datastore;
    }

    [JsonProperty("datastore")]
    public string Datastore { get; set; }

    /// <summary>Required when calling with a user token.</summary>
    [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
    public string AppId { get; set; }

    [JsonProperty("expression", NullValueHandling = NullValueHandling.Ignore)]
    public string Expression { get; set; }

    [JsonProperty("expression_attributes", NullValueHandling = NullValueHandling.Ignore)]
    public Dictionary<string, object> ExpressionAttributes { get; set; }

    [JsonProperty("expression_values", NullValueHandling = NullValueHandling.Ignore)]
    public Dictionary<string, object> ExpressionValues { get; set; }
}
