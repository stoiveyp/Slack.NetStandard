namespace Slack.NetStandard.WebApi
{
    public class AgentsApi(IWebApiClient client) : IAgentsApi
    {
        private IAgentsSessionsApi _sessions;
        public IAgentsSessionsApi Sessions => _sessions ??= new AgentsSessionsApi(client);
    }
}
