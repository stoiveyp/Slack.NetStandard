using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Slackbot;

namespace Slack.NetStandard.WebApi
{
    public interface ISlackbotApi
    {
        ISlackbotSkillsApi Skills { get; }
    }

    public interface ISlackbotSkillsApi
    {
        /// <summary>Library of the caller: turn skills on or off.</summary>
        ISlackbotSkillsLibraryApi Library { get; }

        Task<SlackbotSkillResponse> Create(SlackbotSkillCreateRequest request);
        Task<SlackbotSkillResponse> Update(SlackbotSkillUpdateRequest request);
        Task<WebApiResponse> Delete(string skillId);

        /// <summary>Gets a skill, including its instructions.</summary>
        Task<SlackbotSkillResponse> Info(string skillId);

        Task<SlackbotSkillListResponse> List(SlackbotSkillListRequest request = null);
    }

    public interface ISlackbotSkillsLibraryApi
    {
        /// <summary>Turns a skill on for the caller.</summary>
        Task<WebApiResponse> Add(string skillId);

        /// <summary>Turns a skill off for the caller.</summary>
        Task<WebApiResponse> Remove(string skillId);
    }
}
