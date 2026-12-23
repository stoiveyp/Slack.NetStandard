using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Slackbot;

namespace Slack.NetStandard.WebApi
{
    public interface ISlackbotApi
    {
        ISlackbotSkillsApi Skills { get; }
        ISlackbotSkillSetsApi SkillSets { get; }

        /// <summary>Feedback given to Slackbot, newest first (slackbot.feedback.list). Org owner user token, slackbot.metrics:read.</summary>
        Task<SlackbotFeedbackListResponse> ListFeedback(SlackbotMetricsRequest request);

        /// <summary>Slackbot activity as OTLP JSON traces (slackbot.traces.list). Org owner user token, slackbot.metrics:read.</summary>
        Task<SlackbotTracesListResponse> ListTraces(SlackbotMetricsRequest request);
    }

    public interface ISlackbotSkillSetsApi
    {
        /// <summary>Add or remove skills of a set (1 to 20 per call, 25 per set).</summary>
        ISlackbotSkillSetsItemsApi Items { get; }

        /// <summary>Library of the caller: add or remove whole skill sets.</summary>
        ISlackbotSkillSetsLibraryApi Library { get; }

        /// <summary>Creates an empty private skill set; not an upsert, so a retry can create a duplicate.</summary>
        Task<SlackbotSkillSetResponse> Create(SlackbotSkillSetCreateRequest request);
        Task<SlackbotSkillSetResponse> Update(SlackbotSkillSetUpdateRequest request);

        /// <summary>Deletes the skill set; its skills are kept.</summary>
        Task<WebApiResponse> Delete(string skillSetId);

        /// <summary>Gets a skill set and the skills in it.</summary>
        Task<SlackbotSkillSetInfoResponse> Info(string skillSetId);

        /// <summary>Skill sets without their skills; the library of the caller by default.</summary>
        Task<SlackbotSkillSetListResponse> List(SlackbotSkillSetListRequest request = null);
    }

    public interface ISlackbotSkillSetsItemsApi
    {
        Task<SlackbotSkillSetItemsResponse> Add(string skillSetId, params string[] skillIds);
        Task<SlackbotSkillSetItemsResponse> Remove(string skillSetId, params string[] skillIds);
    }

    public interface ISlackbotSkillSetsLibraryApi
    {
        Task<WebApiResponse> Add(string skillSetId);
        Task<WebApiResponse> Remove(string skillSetId);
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
