using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.WebApi.Slackbot;

namespace Slack.NetStandard.WebApi
{
    internal class SlackbotApi : ISlackbotApi
    {
        private readonly IWebApiClient _client;
        private ISlackbotSkillsApi _skills;

        public SlackbotApi(IWebApiClient client)
        {
            _client = client;
        }

        public ISlackbotSkillsApi Skills => _skills ??= new SlackbotSkillsApi(_client);

        private ISlackbotSkillSetsApi _skillSets;
        public ISlackbotSkillSetsApi SkillSets => _skillSets ??= new SlackbotSkillSetsApi(_client);

        public Task<SlackbotFeedbackListResponse> ListFeedback(SlackbotMetricsRequest request)
        {
            return _client.MakeUrlEncodedCall<SlackbotFeedbackListResponse>("slackbot.feedback.list", request);
        }

        public Task<SlackbotTracesListResponse> ListTraces(SlackbotMetricsRequest request)
        {
            return _client.MakeUrlEncodedCall<SlackbotTracesListResponse>("slackbot.traces.list", request);
        }
    }

    internal class SlackbotSkillSetsApi : ISlackbotSkillSetsApi
    {
        private readonly IWebApiClient _client;

        public SlackbotSkillSetsApi(IWebApiClient client)
        {
            _client = client;
            Items = new SlackbotSkillSetsItemsApi(client);
            Library = new SlackbotSkillSetsLibraryApi(client);
        }

        public ISlackbotSkillSetsItemsApi Items { get; }
        public ISlackbotSkillSetsLibraryApi Library { get; }

        public Task<SlackbotSkillSetResponse> Create(SlackbotSkillSetCreateRequest request)
        {
            return _client.MakeJsonCall<SlackbotSkillSetCreateRequest, SlackbotSkillSetResponse>("slackbot.skillSets.create", request);
        }

        public Task<SlackbotSkillSetResponse> Update(SlackbotSkillSetUpdateRequest request)
        {
            return _client.MakeJsonCall<SlackbotSkillSetUpdateRequest, SlackbotSkillSetResponse>("slackbot.skillSets.update", request);
        }

        public Task<WebApiResponse> Delete(string skillSetId)
        {
            return _client.MakeJsonCall("slackbot.skillSets.delete", new JObject(new JProperty("skill_set_id", skillSetId)));
        }

        public Task<SlackbotSkillSetInfoResponse> Info(string skillSetId)
        {
            return _client.MakeJsonCall<JObject, SlackbotSkillSetInfoResponse>("slackbot.skillSets.info", new JObject(new JProperty("skill_set_id", skillSetId)));
        }

        public Task<SlackbotSkillSetListResponse> List(SlackbotSkillSetListRequest request = null)
        {
            return _client.MakeJsonCall<SlackbotSkillSetListRequest, SlackbotSkillSetListResponse>("slackbot.skillSets.list", request ?? new SlackbotSkillSetListRequest());
        }
    }

    internal class SlackbotSkillSetsItemsApi : ISlackbotSkillSetsItemsApi
    {
        private readonly IWebApiClient _client;

        public SlackbotSkillSetsItemsApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<SlackbotSkillSetItemsResponse> Add(string skillSetId, params string[] skillIds)
        {
            return _client.MakeJsonCall<JObject, SlackbotSkillSetItemsResponse>("slackbot.skillSets.items.add", ItemsRequest(skillSetId, skillIds));
        }

        public Task<SlackbotSkillSetItemsResponse> Remove(string skillSetId, params string[] skillIds)
        {
            return _client.MakeJsonCall<JObject, SlackbotSkillSetItemsResponse>("slackbot.skillSets.items.remove", ItemsRequest(skillSetId, skillIds));
        }

        private static JObject ItemsRequest(string skillSetId, string[] skillIds)
        {
            return new JObject(new JProperty("skill_set_id", skillSetId), new JProperty("skill_ids", new JArray(skillIds)));
        }
    }

    internal class SlackbotSkillSetsLibraryApi : ISlackbotSkillSetsLibraryApi
    {
        private readonly IWebApiClient _client;

        public SlackbotSkillSetsLibraryApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<WebApiResponse> Add(string skillSetId)
        {
            return _client.MakeJsonCall("slackbot.skillSets.library.add", new JObject(new JProperty("skill_set_id", skillSetId)));
        }

        public Task<WebApiResponse> Remove(string skillSetId)
        {
            return _client.MakeJsonCall("slackbot.skillSets.library.remove", new JObject(new JProperty("skill_set_id", skillSetId)));
        }
    }

    internal class SlackbotSkillsApi : ISlackbotSkillsApi
    {
        private readonly IWebApiClient _client;

        public SlackbotSkillsApi(IWebApiClient client)
        {
            _client = client;
            Library = new SlackbotSkillsLibraryApi(client);
        }

        public ISlackbotSkillsLibraryApi Library { get; }

        public Task<SlackbotSkillResponse> Create(SlackbotSkillCreateRequest request)
        {
            return _client.MakeJsonCall<SlackbotSkillCreateRequest, SlackbotSkillResponse>("slackbot.skills.create", request);
        }

        public Task<SlackbotSkillResponse> Update(SlackbotSkillUpdateRequest request)
        {
            return _client.MakeJsonCall<SlackbotSkillUpdateRequest, SlackbotSkillResponse>("slackbot.skills.update", request);
        }

        public Task<WebApiResponse> Delete(string skillId)
        {
            return _client.MakeJsonCall("slackbot.skills.delete", new JObject(new JProperty("skill_id", skillId)));
        }

        public Task<SlackbotSkillResponse> Info(string skillId)
        {
            return _client.MakeJsonCall<JObject, SlackbotSkillResponse>("slackbot.skills.info", new JObject(new JProperty("skill_id", skillId)));
        }

        public Task<SlackbotSkillListResponse> List(SlackbotSkillListRequest request = null)
        {
            return _client.MakeJsonCall<SlackbotSkillListRequest, SlackbotSkillListResponse>("slackbot.skills.list", request ?? new SlackbotSkillListRequest());
        }
    }

    internal class SlackbotSkillsLibraryApi : ISlackbotSkillsLibraryApi
    {
        private readonly IWebApiClient _client;

        public SlackbotSkillsLibraryApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<WebApiResponse> Add(string skillId)
        {
            return _client.MakeJsonCall("slackbot.skills.library.add", new JObject(new JProperty("skill_id", skillId)));
        }

        public Task<WebApiResponse> Remove(string skillId)
        {
            return _client.MakeJsonCall("slackbot.skills.library.remove", new JObject(new JProperty("skill_id", skillId)));
        }
    }
}
