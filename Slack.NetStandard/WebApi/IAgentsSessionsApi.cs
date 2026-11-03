using System.Threading.Tasks;
using Slack.NetStandard.Emums;
using Slack.NetStandard.WebApi.Agents;

namespace Slack.NetStandard.WebApi
{
    public interface IAgentsSessionsApi
    {
        Task<SetSessionStatusResponse> SetStatus(SetSessionStatusRequest request);
        Task<SetSessionStatusResponse> SetStatus(string channelId, Timestamp threadTimestamp, AgentSessionStatus status);
        Task<RenameSessionResponse> Rename(RenameSessionRequest request);
        Task<RenameSessionResponse> Rename(string channelId, Timestamp threadTimestamp, string title);
    }
}
