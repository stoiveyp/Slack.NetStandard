namespace Slack.NetStandard.WebApi
{
    public interface IAgentsApi
    {
        IAgentsSessionsApi Sessions { get; }
        IAgentsConversationsApi Conversations { get; }
    }
}
