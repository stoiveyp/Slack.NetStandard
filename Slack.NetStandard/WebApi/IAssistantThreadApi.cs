using Slack.NetStandard.WebApi.Assistant;
using System;
using System.Threading.Tasks;

namespace Slack.NetStandard.WebApi
{
    public interface IAssistantThreadApi
    {
        [Obsolete("assistant.threads.setStatus is replaced by agents.sessions.setStatus. Use IAgentsApi.Sessions.SetStatus instead. See https://docs.slack.dev/ai/migrating-to-agent-messaging")]
        Task<WebApiResponse> SetStatus(string status, params string[] loadingMessages);
        [Obsolete("assistant.threads.setTitle is replaced by agents.sessions.rename. Use IAgentsApi.Sessions.Rename instead. See https://docs.slack.dev/ai/migrating-to-agent-messaging")]
        Task<WebApiResponse> SetTitle(string title);
        Task<WebApiResponse> SetSuggestedPrompts(params Prompt[] prompts);
        Task<WebApiResponse> SetSuggestedPrompts(string title, params Prompt[] prompts);
    }
}