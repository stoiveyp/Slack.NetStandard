using System.Threading.Tasks;
using Slack.NetStandard.Emums;
using Slack.NetStandard.WebApi.Agents;

namespace Slack.NetStandard.WebApi
{
    public class AgentsSessionsApi(IWebApiClient client) : IAgentsSessionsApi
    {
        public Task<SetSessionStatusResponse> SetStatus(SetSessionStatusRequest request)
        {
            return client.MakeJsonCall<SetSessionStatusRequest, SetSessionStatusResponse>("agents.sessions.setStatus", request);
        }

        public Task<SetSessionStatusResponse> SetStatus(string channelId, Timestamp threadTimestamp, AgentSessionStatus status)
        {
            return SetStatus(new SetSessionStatusRequest
            {
                ChannelId = channelId,
                ThreadTimestamp = threadTimestamp,
                Status = status
            });
        }

        public Task<RenameSessionResponse> Rename(RenameSessionRequest request)
        {
            return client.MakeJsonCall<RenameSessionRequest, RenameSessionResponse>("agents.sessions.rename", request);
        }

        public Task<RenameSessionResponse> Rename(string channelId, Timestamp threadTimestamp, string title)
        {
            return Rename(new RenameSessionRequest
            {
                ChannelId = channelId,
                ThreadTimestamp = threadTimestamp,
                Title = title
            });
        }
    }
}
