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
