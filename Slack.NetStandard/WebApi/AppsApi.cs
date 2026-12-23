using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Apps;

namespace Slack.NetStandard.WebApi
{
    internal class AppsApi : IAppsApi
    {
        private readonly IWebApiClient _client;

        public AppsApi(IWebApiClient client)
        {
            _client = client;
            Manifest = new AppsManifestApi(client);
            Datastore = new AppsDatastoreApi(client);
        }

        public IAppsManifestApi Manifest { get; }
        public IAppsDataStoreApi Datastore { get; }

        public Task<WebApiResponse> SetIcon(string appId, string url)
        {
            return _client.MakeJsonCall("apps.icon.set", new Newtonsoft.Json.Linq.JObject(
                new Newtonsoft.Json.Linq.JProperty("app_id", appId), new Newtonsoft.Json.Linq.JProperty("url", url)));
        }

        public Task<WebApiResponse> SetIcon(string appId, MultipartFile image)
        {
            return _client.MakeMultiPartCall<WebApiResponse>("apps.icon.set", new Dictionary<string, string> { { "app_id", appId } },
                new Dictionary<string, MultipartFile> { { "file", image } });
        }

        public Task<WebApiResponse> SetManagedPermissions(string appId, string permissions)
        {
            return _client.MakeJsonCall("apps.managed.permissions.set", new Newtonsoft.Json.Linq.JObject(
                new Newtonsoft.Json.Linq.JProperty("app_id", appId), new Newtonsoft.Json.Linq.JProperty("permissions", permissions)));
        }

        public Task<ManagedInstallResponse> ManagedInstall(ManagedInstallRequest request)
        {
            return _client.MakeJsonCall<ManagedInstallRequest, ManagedInstallResponse>("apps.managedInstall", request);
        }

        public Task<WebApiResponse> RevokeManagedTeamAccess(string appId, string[] teamIds, bool? excludeFutureWorkspaces = null)
        {
            var request = new Newtonsoft.Json.Linq.JObject(
                new Newtonsoft.Json.Linq.JProperty("app_id", appId),
                new Newtonsoft.Json.Linq.JProperty("team_ids", new Newtonsoft.Json.Linq.JArray(teamIds)));
            if (excludeFutureWorkspaces.HasValue)
            {
                request.Add("exclude_future_workspaces", excludeFutureWorkspaces.Value);
            }

            return _client.MakeJsonCall("apps.managed.teamAccess.revoke", request);
        }

        public Task<WebApiResponse> ConnectManager(string appId)
        {
            return _client.MakeJsonCall("apps.connectManager", new Newtonsoft.Json.Linq.JObject(new Newtonsoft.Json.Linq.JProperty("app_id", appId)));
        }

        public Task<WebApiResponse> DisconnectManager(string appId)
        {
            return _client.MakeJsonCall("apps.disconnectManager", new Newtonsoft.Json.Linq.JObject(new Newtonsoft.Json.Linq.JProperty("app_id", appId)));
        }

        public Task<WebApiResponse> AddCollaborator(string appId, string userId)
        {
            return _client.MakeUrlEncodedCall("apps.collaborators.add", new Dictionary<string, string> { { "app_id", appId }, { "user_id", userId } });
        }

        public Task<ListCollaboratorsResponse> ListCollaborators(string appId, string cursor = null, int? limit = null)
        {
            var dict = new Dictionary<string, string> { { "app_id", appId } };
            if (!string.IsNullOrWhiteSpace(cursor))
            {
                dict.Add("cursor", cursor);
            }

            if (limit.HasValue)
            {
                dict.Add("limit", limit.Value.ToString());
            }

            return _client.MakeUrlEncodedCall<ListCollaboratorsResponse>("apps.collaborators.list", dict);
        }

        public Task<RemoveCollaboratorResponse> RemoveCollaborator(string appId, string userId)
        {
            return _client.MakeUrlEncodedCall<RemoveCollaboratorResponse>("apps.collaborators.remove", new Dictionary<string, string> { { "app_id", appId }, { "user_id", userId } });
        }

        public Task<WebApiResponse> UpdateUserConnection(string userId, string status)
        {
            return _client.MakeJsonCall("apps.user.connection.update", new Newtonsoft.Json.Linq.JObject(
                new Newtonsoft.Json.Linq.JProperty("user_id", userId), new Newtonsoft.Json.Linq.JProperty("status", status)));
        }

        public Task<WebApiResponse> RequestUserConnectionAuth(RequestUserConnectionAuthRequest request)
        {
            return _client.MakeJsonCall<RequestUserConnectionAuthRequest, WebApiResponse>("apps.user.connection.requestAuth", request);
        }

        public Task<BulkUpdateUserConnectionsResponse> BulkUpdateUserConnections(BulkUpdateUserConnectionsRequest request)
        {
            return _client.MakeJsonCall<BulkUpdateUserConnectionsRequest, BulkUpdateUserConnectionsResponse>("apps.user.connection.bulkUpdate", request);
        }

        public Task<WebApiResponse> Uninstall(string clientId, string clientSecret)
        {
            return _client.MakeUrlEncodedCall("apps.uninstall", new Dictionary<string, string>
            {
                {"client_id", clientId},
                {"client_secret", clientSecret}
            });
        }

        public Task<ListAuthorizationsResponse> ListAuthorizations(string context, string cursor)
        {
            return ListAuthorizations(context, cursor, null);
        }

        public Task<ListAuthorizationsResponse> ListAuthorizations(string context, int limit)
        {
            return ListAuthorizations(context, null, limit);
        }

        public Task<ListAuthorizationsResponse> ListAuthorizations(string context, string cursor, int? limit)
        {
            var dict = new Dictionary<string, string>
            {
                {"event_context",context}
            };
            if (!string.IsNullOrWhiteSpace(cursor))
            {
                dict.Add("cursor", cursor);
            }

            if (limit.HasValue)
            {
                dict.Add("limit", limit.Value.ToString());
            }

            return _client.MakeUrlEncodedCall<ListAuthorizationsResponse>("apps.event.authorizations.list", dict);
        }

        public Task<OpenConnectionResponse> OpenConnection()
        {
            return _client.MakeUrlEncodedCall<OpenConnectionResponse>("apps.connections.open");
        }

        public Task<ListActivitiesResponse> ListActivities(ListActivitiesRequest request)
        {
            return _client.MakeJsonCall<ListActivitiesRequest, ListActivitiesResponse>("apps.activities.list", request);
        }

        public Task<ExternalTokenResponse> GetExternalAuth(string externalTokenId, bool? forceRefresh = null)
        {
            var nvc = new Dictionary<string, string> { { "external_token_id", externalTokenId } };
            nvc.AddIfValue("force_refresh", forceRefresh);
            return _client.MakeUrlEncodedCall<ExternalTokenResponse>("apps.auth.external.get", nvc);
        }

        public Task<WebApiResponse> DeleteExternalAuth(string appId = null, string externalTokenId = null, string providerKey = null)
        {
            var nvc = new Dictionary<string, string>();
            nvc.AddIfValue("app_id", appId);
            nvc.AddIfValue("external_token_id", externalTokenId);
            nvc.AddIfValue("provider_key", providerKey);
            return nvc.Any() ? _client.MakeUrlEncodedCall("apps.auth.external.delete", nvc) : _client.MakeUrlEncodedCall("apps.auth.external.delete");
        }
    }
}