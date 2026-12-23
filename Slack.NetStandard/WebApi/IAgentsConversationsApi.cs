using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Agents;

namespace Slack.NetStandard.WebApi
{
    /// <summary>Code channels of agent sessions. Requires a granular bot token with the code_channels:manage scope.</summary>
    public interface IAgentsConversationsApi
    {
        Task<AgentConversationCreateResponse> Create(AgentConversationCreateRequest request);
        Task<WebApiResponse> Archive(AgentConversationArchiveRequest request);
        Task<WebApiResponse> Archive(string channelId);
        Task<AgentCanvasResponse> GetCanvas(AgentCanvasRequest request);
        Task<AgentSetCanvasContentResponse> SetCanvasContent(AgentSetCanvasContentRequest request);
        Task<AgentSetCommandsResponse> SetCommands(AgentSetCommandsRequest request);
        Task<AgentChannelResponse> SetProperties(AgentSetPropertiesRequest request);
        Task<AgentSetViewResponse> SetView(AgentSetViewRequest request);
        Task<AgentListViewsResponse> ListViews(string channelId);
        Task<AgentRemoveViewResponse> RemoveView(AgentRemoveViewRequest request);
    }
}
