using System.Collections.Generic;
using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Apps;
using Slack.NetStandard.WebApi.Apps.Manifest;

namespace Slack.NetStandard.WebApi
{
    public interface IAppsManifestApi
    {
        Task<CreateManifestResponse> Create(ManifestDefinition manifestDefinition);
        Task<CreateManifestResponse> Create(string manifest);

        Task<UpdateManifestResponse> Update(string appId, ManifestDefinition manifestDefinition);
        Task<UpdateManifestResponse> Update(string appId, string manifest);

        Task<WebApiResponse> Delete(string appId);
        Task<ExportManifestResponse> Export(string appId);

        Task<WebApiResponse> Validate(ManifestDefinition manifestDefinition);
        Task<WebApiResponse> Validate(string manifest);
    }

    public interface IAppsDataStoreApi
    {
        Task<DatastoreItemResponse> Get(string datastore, string itemId);
        Task<DatastoreItemResponse> Put(string datastore, Dictionary<string, object> item, string appId = null);
        Task<DatastoreItemResponse> Update(string datastore, Dictionary<string, object> item, string appId = null);
        Task<DatastoreQueryResponse> Query(DatastoreQueryRequest request);
        Task<WebApiResponse> Delete(string datastore, string itemId, string appId = null);

        /// <summary>Gets between 1 and 25 items by id.</summary>
        Task<DatastoreBulkGetResponse> BulkGet(string datastore, IEnumerable<string> ids, string appId = null);

        /// <summary>Stores between 1 and 25 items.</summary>
        Task<DatastoreBulkPutResponse> BulkPut(string datastore, IEnumerable<Dictionary<string, object>> items, string appId = null);

        /// <summary>Deletes between 1 and 25 items by id.</summary>
        Task<DatastoreBulkDeleteResponse> BulkDelete(string datastore, IEnumerable<string> ids, string appId = null);

        Task<DatastoreCountResponse> Count(DatastoreCountRequest request);
    }
}
