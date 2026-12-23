using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.WebApi.Apps
{
    public class DatastoreBulkGetResponse : WebApiResponse
    {
        [JsonProperty("datastore", NullValueHandling = NullValueHandling.Ignore)]
        public string Datastore { get; set; }

        [JsonProperty("items")]
        public IList<Dictionary<string, object>> Items { get; set; } = new List<Dictionary<string, object>>();

        public bool ShouldSerializeItems() => Items?.Count > 0;
    }

    public class DatastoreBulkPutResponse : WebApiResponse
    {
        [JsonProperty("datastore", NullValueHandling = NullValueHandling.Ignore)]
        public string Datastore { get; set; }

        /// <summary>Items that could not be stored. The reference does not describe their shape.</summary>
        [JsonProperty("failed_items", NullValueHandling = NullValueHandling.Ignore)]
        public IList<JToken> FailedItems { get; set; } = new List<JToken>();

        public bool ShouldSerializeFailedItems() => true;
    }

    public class DatastoreBulkDeleteResponse : WebApiResponse
    {
        /// <summary>Items that could not be deleted. The reference does not describe their shape.</summary>
        [JsonProperty("failed_items", NullValueHandling = NullValueHandling.Ignore)]
        public IList<JToken> FailedItems { get; set; } = new List<JToken>();

        public bool ShouldSerializeFailedItems() => true;
    }

    public class DatastoreCountResponse : WebApiResponse
    {
        [JsonProperty("datastore", NullValueHandling = NullValueHandling.Ignore)]
        public string Datastore { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }
}
