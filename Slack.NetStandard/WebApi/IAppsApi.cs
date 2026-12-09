using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Apps;

namespace Slack.NetStandard.WebApi
{
    public interface IAppsApi
    {
        IAppsManifestApi Manifest { get; }
        IAppsDataStoreApi Datastore { get; }

        Task<WebApiResponse> Uninstall(string clientId, string clientSecret);
        Task<ListAuthorizationsResponse> ListAuthorizations(string context, string cursor);

        Task<ListAuthorizationsResponse> ListAuthorizations(string context, int limit);

        Task<ListAuthorizationsResponse> ListAuthorizations(string context, string cursor, int? limit);

        Task<OpenConnectionResponse> OpenConnection();

        Task<ListActivitiesResponse> ListActivities(ListActivitiesRequest request);

        Task<ExternalTokenResponse> GetExternalAuth(string externalTokenId, bool? forceRefresh = null);
        /// <summary>Sets the icon of an app from a publicly hosted image (apps.icon.set). Requires app_configurations:write.</summary>
        Task<WebApiResponse> SetIcon(string appId, string url);

        /// <summary>Sets the icon of an app from an image file (apps.icon.set).</summary>
        Task<WebApiResponse> SetIcon(string appId, MultipartFile image);

        /// <summary>Sets who can interact with a managed app: "everyone" or "app_owner". Only effective before the app is installed.</summary>
        Task<WebApiResponse> SetManagedPermissions(string appId, string permissions);

        /// <summary>Sets the connection status of a user to the app: "connected" or "disconnected".</summary>
        Task<WebApiResponse> UpdateUserConnection(string userId, string status);

        /// <summary>Opens or updates Slack's standardized authentication modal (apps.user.connection.requestAuth).</summary>
        Task<WebApiResponse> RequestUserConnectionAuth(RequestUserConnectionAuthRequest request);

        /// <summary>Sets the connection status of up to 1000 users (apps.user.connection.bulkUpdate).</summary>
        Task<BulkUpdateUserConnectionsResponse> BulkUpdateUserConnections(BulkUpdateUserConnectionsRequest request);

        Task<WebApiResponse> DeleteExternalAuth(string appId = null, string externalTokenId = null, string providerKey = null);
    }
}
