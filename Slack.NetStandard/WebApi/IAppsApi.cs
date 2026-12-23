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

        /// <summary>Installs a managed app without the OAuth flow (apps.managedInstall). Requires managed_apps:install.</summary>
        Task<ManagedInstallResponse> ManagedInstall(ManagedInstallRequest request);

        /// <summary>
        /// Revokes the access of a managed app to 1 to 100 workspaces (apps.managed.teamAccess.revoke).
        /// Set <paramref name="excludeFutureWorkspaces"/> to also stop granting it on workspaces created later.
        /// </summary>
        Task<WebApiResponse> RevokeManagedTeamAccess(string appId, string[] teamIds, bool? excludeFutureWorkspaces = null);

        /// <summary>Connects an existing app to the calling manager app (apps.connectManager), with the user token of an owner of the app.</summary>
        Task<WebApiResponse> ConnectManager(string appId);

        /// <summary>Disconnects a managed app from the calling manager app (apps.disconnectManager).</summary>
        Task<WebApiResponse> DisconnectManager(string appId);

        /// <summary>Adds a user, or the bot user of the manager app, as an owner of the app (apps.collaborators.add).</summary>
        Task<WebApiResponse> AddCollaborator(string appId, string userId);

        /// <summary>Lists the collaborators of an app (apps.collaborators.list); the next cursor is empty on the last page.</summary>
        Task<ListCollaboratorsResponse> ListCollaborators(string appId, string cursor = null, int? limit = null);

        /// <summary>Removes a collaborator from an app (apps.collaborators.remove).</summary>
        Task<RemoveCollaboratorResponse> RemoveCollaborator(string appId, string userId);

        /// <summary>Sets the connection status of a user to the app: "connected" or "disconnected".</summary>
        Task<WebApiResponse> UpdateUserConnection(string userId, string status);

        /// <summary>Opens or updates Slack's standardized authentication modal (apps.user.connection.requestAuth).</summary>
        Task<WebApiResponse> RequestUserConnectionAuth(RequestUserConnectionAuthRequest request);

        /// <summary>Sets the connection status of up to 1000 users (apps.user.connection.bulkUpdate).</summary>
        Task<BulkUpdateUserConnectionsResponse> BulkUpdateUserConnections(BulkUpdateUserConnectionsRequest request);

        Task<WebApiResponse> DeleteExternalAuth(string appId = null, string externalTokenId = null, string providerKey = null);
    }
}
