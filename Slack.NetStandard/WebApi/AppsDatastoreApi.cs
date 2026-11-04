using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.WebApi.Apps;

namespace Slack.NetStandard.WebApi;

internal class AppsDatastoreApi : IAppsDataStoreApi
{
    private readonly IWebApiClient _client;

    public AppsDatastoreApi(IWebApiClient client)
    {
        _client = client;
    }

    public Task<DatastoreItemResponse> Get(string datastore, string itemId)
    {
        var jo = new JObject(new JProperty("datastore", datastore), new JProperty("id", itemId));
        return _client.MakeJsonCall<JObject, DatastoreItemResponse>("apps.datastore.get", jo);
    }

    public Task<DatastoreItemResponse> Put(string datastore, Dictionary<string, object> item, string appId = null)
    {
        var jo = new JObject(
            new JProperty("datastore", datastore), 
            new JProperty("item", JObject.FromObject(item)));

        if (!string.IsNullOrWhiteSpace(appId))
        {
            jo.Add(new JProperty("app_id",appId));
        }

        return _client.MakeJsonCall<JObject, DatastoreItemResponse>("apps.datastore.put", jo);
    }

    public Task<DatastoreItemResponse> Update(string datastore, Dictionary<string, object> item, string appId = null)
    {
        var jo = new JObject(
            new JProperty("datastore", datastore),
            new JProperty("item", JObject.FromObject(item)));

        if (!string.IsNullOrWhiteSpace(appId))
        {
            jo.Add(new JProperty("app_id", appId));
        }

        return _client.MakeJsonCall<JObject, DatastoreItemResponse>("apps.datastore.update", jo);
    }

    public Task<WebApiResponse> Delete(string datastore, string itemId, string appId = null)
    {
        var jo = new JObject(new JProperty("datastore", datastore), new JProperty("id", itemId));
        AddAppId(jo, appId);
        return _client.MakeJsonCall("apps.datastore.delete", jo);
    }

    public Task<DatastoreBulkGetResponse> BulkGet(string datastore, IEnumerable<string> ids, string appId = null)
    {
        var jo = new JObject(new JProperty("datastore", datastore), new JProperty("ids", new JArray(ids)));
        AddAppId(jo, appId);
        return _client.MakeJsonCall<JObject, DatastoreBulkGetResponse>("apps.datastore.bulkGet", jo);
    }

    public Task<DatastoreBulkPutResponse> BulkPut(string datastore, IEnumerable<Dictionary<string, object>> items, string appId = null)
    {
        var jo = new JObject(new JProperty("datastore", datastore), new JProperty("items", JArray.FromObject(items)));
        AddAppId(jo, appId);
        return _client.MakeJsonCall<JObject, DatastoreBulkPutResponse>("apps.datastore.bulkPut", jo);
    }

    public Task<DatastoreBulkDeleteResponse> BulkDelete(string datastore, IEnumerable<string> ids, string appId = null)
    {
        var jo = new JObject(new JProperty("datastore", datastore), new JProperty("ids", new JArray(ids)));
        AddAppId(jo, appId);
        return _client.MakeJsonCall<JObject, DatastoreBulkDeleteResponse>("apps.datastore.bulkDelete", jo);
    }

    public Task<DatastoreCountResponse> Count(DatastoreCountRequest request)
    {
        return _client.MakeJsonCall<DatastoreCountRequest, DatastoreCountResponse>("apps.datastore.count", request);
    }

    private static void AddAppId(JObject jo, string appId)
    {
        if (!string.IsNullOrWhiteSpace(appId))
        {
            jo.Add(new JProperty("app_id", appId));
        }
    }

    public Task<DatastoreQueryResponse> Query(DatastoreQueryRequest request)
    {
        return _client.MakeJsonCall<DatastoreQueryRequest, DatastoreQueryResponse>("apps.datastore.query", request);
    }
}