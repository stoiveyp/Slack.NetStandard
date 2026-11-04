using System.Collections.Generic;
using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Teams;

namespace Slack.NetStandard.WebApi
{
    internal class TeamExternalTeamsApi : ITeamExternalTeamsApi
    {
        private readonly IWebApiClient _client;

        public TeamExternalTeamsApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<ExternalTeamsListResponse> List(ExternalTeamsListRequest request = null)
            => _client.MakeJsonCall<ExternalTeamsListRequest, ExternalTeamsListResponse>("team.externalTeams.list", request ?? new ExternalTeamsListRequest());

        public Task<WebApiResponse> Disconnect(string targetTeam)
            => _client.MakeJsonCall("team.externalTeams.disconnect", new Newtonsoft.Json.Linq.JObject(new Newtonsoft.Json.Linq.JProperty("target_team", targetTeam)));
    }

    internal class TeamApi : ITeamApi
    {
        private readonly IWebApiClient _client;

        public TeamApi(IWebApiClient client)
        {
            _client = client;
            Billing = new TeamBillingApi(client);
            ExternalTeams = new TeamExternalTeamsApi(client);
        }
        
        public Task<TeamAccessLogResponse> AccessLogs(long before, string teamId = null)
        {
            return AccessLogs(before, null, null, teamId);
        }

        public Task<TeamAccessLogResponse> AccessLogs(int count, int page, string teamId = null)
        {
            return AccessLogs(null, count, page, teamId);
        }

        public Task<TeamAccessLogResponse> AccessLogs(long? before, int? count, int? page, string teamId = null)
        {
            var dict = new Dictionary<string, string>().AddIfValue("before", before).AddIfValue("team_id", teamId)
                .AddIfValue("count", count).AddIfValue("page", page);

            return _client.MakeUrlEncodedCall<TeamAccessLogResponse>("team.accessLogs", dict);
        }

        public Task<BillableInfoResponse> BillableInfo(string user = null, string teamId = null)
        {
            var dict = new Dictionary<string, string>().AddIfValue("user", user).AddIfValue("team_id", teamId);
            return _client.MakeUrlEncodedCall<BillableInfoResponse>("team.billableInfo", dict);
        }

        public Task<InfoResponse> Info(string team = null, string domain = null)
        {
            var dict = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(team))
            {
                dict.Add(nameof(team), team);
            }
            else if (!string.IsNullOrWhiteSpace(domain))
            {
                dict.Add(nameof(domain), domain);
            }

            return _client.MakeUrlEncodedCall<InfoResponse>("team.info", dict);
        }

        public Task<TeamIntegrationLogResponse> IntegrationLogs(IntegrationLogRequest request)
        {
            return _client.MakeUrlEncodedCall<TeamIntegrationLogResponse>("team.integrationLogs", request);
        }

        public Task<TeamProfileResponse> GetProfile(string visibility = null, string teamId = null)
        {
            var dict = new Dictionary<string, string>().AddIfValue("visibility", visibility)
                .AddIfValue("team_id", teamId);
            return _client.MakeUrlEncodedCall<TeamProfileResponse>("team.profile.get", dict);
        }

        public Task<PreferenceListResponse> GetPreferences()
        {
            return _client.MakeUrlEncodedCall<PreferenceListResponse>("team.preferences.list");
        }

        public ITeamExternalTeamsApi ExternalTeams { get; }

        public ITeamBillingApi Billing { get; }
    }
}