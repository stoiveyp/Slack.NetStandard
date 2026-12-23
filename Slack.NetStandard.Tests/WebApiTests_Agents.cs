using System.Threading.Tasks;
using Slack.NetStandard.Emums;
using Slack.NetStandard.WebApi.Agents;
using Xunit;

namespace Slack.NetStandard.Tests
{
    public class WebApiTests_Agents
    {
        [Fact]
        public async Task SessionsSetStatus()
        {
            var response = await Utility.AssertWebApi(
                c => c.Agents.Sessions.SetStatus(new SetSessionStatusRequest
                {
                    ChannelId = "C123ABC",
                    ThreadTimestamp = "1717171717.123456",
                    Status = AgentSessionStatus.Processing,
                    Title = "Scuba diving research",
                    InitiatorUserId = "U123ABC456",
                    IconEmoji = ":robot_face:",
                    Username = "Custom Agent Name"
                }),
                "agents.sessions.setStatus", "Web_AgentsSessionsSetStatus.json", jo =>
                {
                    Assert.Equal("C123ABC", jo.Value<string>("channel_id"));
                    Assert.Equal("1717171717.123456", jo.Value<string>("thread_ts"));
                    Assert.Equal("processing", jo.Value<string>("status"));
                    Assert.Equal("Scuba diving research", jo.Value<string>("title"));
                    Assert.Equal("U123ABC456", jo.Value<string>("initiator_user_id"));
                    Assert.Equal(":robot_face:", jo.Value<string>("icon_emoji"));
                    Assert.Equal("Custom Agent Name", jo.Value<string>("username"));
                    Assert.False(jo.ContainsKey("icon_url"));
                });
            Assert.Equal(AgentSessionStatus.Processing, response.Status);
            Assert.Equal(AgentSessionStatus.Active, response.AgentStatus);
            Assert.Equal("Scuba diving research", response.Title);
        }

        [Fact]
        public async Task SessionsSetStatusShortcut()
        {
            await Utility.AssertWebApi(
                c => c.Agents.Sessions.SetStatus("C123", "123.45", AgentSessionStatus.Suspended),
                "agents.sessions.setStatus", jo =>
                {
                    Assert.Equal(3, jo.Count);
                    Assert.Equal("C123", jo.Value<string>("channel_id"));
                    Assert.Equal("123.45", jo.Value<string>("thread_ts"));
                    Assert.Equal("suspended", jo.Value<string>("status"));
                });
        }

        [Fact]
        public async Task SessionsRename()
        {
            var response = await Utility.AssertWebApi(
                c => c.Agents.Sessions.Rename("C123ABC", "1717171717.123456", "Bora Bora trip prep"),
                "agents.sessions.rename", "Web_AgentsSessionsRename.json", jo =>
                {
                    Assert.Equal("C123ABC", jo.Value<string>("channel_id"));
                    Assert.Equal("1717171717.123456", jo.Value<string>("thread_ts"));
                    Assert.Equal("Bora Bora trip prep", jo.Value<string>("title"));
                });
            Assert.Equal("Bora Bora trip prep", response.Title);
        }
    }
}
