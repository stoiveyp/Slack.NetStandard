using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.WebApi.Agents;

namespace Slack.NetStandard.WebApi
{
    internal class AgentsConversationsApi : IAgentsConversationsApi
    {
        private readonly IWebApiClient _client;

        public AgentsConversationsApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<AgentConversationCreateResponse> Create(AgentConversationCreateRequest request)
            => _client.MakeJsonCall<AgentConversationCreateRequest, AgentConversationCreateResponse>("agents.conversations.create", request);

        public Task<WebApiResponse> Archive(AgentConversationArchiveRequest request)
            => _client.MakeJsonCall("agents.conversations.archive", request);

        public Task<WebApiResponse> Archive(string channelId)
            => Archive(new AgentConversationArchiveRequest { ChannelId = channelId });

        public Task<AgentCanvasResponse> GetCanvas(AgentCanvasRequest request)
            => _client.MakeJsonCall<AgentCanvasRequest, AgentCanvasResponse>("agents.conversations.getCanvas", request);

        public Task<AgentSetCanvasContentResponse> SetCanvasContent(AgentSetCanvasContentRequest request)
            => _client.MakeJsonCall<AgentSetCanvasContentRequest, AgentSetCanvasContentResponse>("agents.conversations.setCanvasContent", request);

        public Task<AgentSetCommandsResponse> SetCommands(AgentSetCommandsRequest request)
            => _client.MakeJsonCall<AgentSetCommandsRequest, AgentSetCommandsResponse>("agents.conversations.setCommands", request);

        public Task<AgentChannelResponse> SetProperties(AgentSetPropertiesRequest request)
            => _client.MakeJsonCall<AgentSetPropertiesRequest, AgentChannelResponse>("agents.conversations.setProperties", request);

        public Task<AgentSetViewResponse> SetView(AgentSetViewRequest request)
            => _client.MakeJsonCall<AgentSetViewRequest, AgentSetViewResponse>("agents.conversations.setView", request);

        public Task<AgentListViewsResponse> ListViews(string channelId)
            => _client.MakeJsonCall<JObject, AgentListViewsResponse>("agents.conversations.listViews", new JObject(new JProperty("channel_id", channelId)));

        public Task<AgentRemoveViewResponse> RemoveView(AgentRemoveViewRequest request)
            => _client.MakeJsonCall<AgentRemoveViewRequest, AgentRemoveViewResponse>("agents.conversations.removeView", request);
    }
}
