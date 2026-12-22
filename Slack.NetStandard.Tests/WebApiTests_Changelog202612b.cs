using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.EventsApi.CallbackEvents;
using Slack.NetStandard.Interaction;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Messages.Elements;
using Slack.NetStandard.WebApi.Admin;
using Slack.NetStandard.WebApi.Apps;
using Slack.NetStandard.WebApi.Slackbot;
using Xunit;

namespace Slack.NetStandard.Tests
{
    /// <summary>Blocks, methods and events from the docs.slack.dev changelog, December 9 to 21, 2026.</summary>
    public class WebApiTests_Changelog202612b
    {
        [Fact]
        public void Question_Block()
        {
            var block = Utility.AssertSubType<IMessageBlock, Question>("BlockKit/Question.json");
            Assert.Equal(2, block.Questions.Count);
            Assert.Null(block.Questions[0].MultiSelect);
            Assert.True(block.Questions[1].MultiSelect);
            Assert.Equal("slack deploy --env staging", block.Questions[0].Options[0].Preview);
        }

        [Fact]
        public void Question_Submitted_RoundTripsUnchanged()
        {
            var block = Utility.AssertSubType<IMessageBlock, Question>("BlockKit/Question_Submitted.json");
            Assert.True(block.Submitted);
            Assert.Equal("U0123ABC", block.AnsweredBy);
            Assert.Empty(block.Answers[0].SelectedOptions);
            Assert.Equal("Lint", block.Answers[1].OtherText);
            Assert.IsType<Section>(Assert.Single(block.Fallback));
        }

        [Fact]
        public void Question_New_OnlySendsAppFields()
        {
            var json = JObject.FromObject(new Question(
                new QuestionItem("Ship", "Ship it?", new QuestionOption("Yes"), new QuestionOption("No", "Wait"))));
            var expected = JObject.Parse(@"{""type"":""question"",""questions"":[{""question"":""Ship it?"",""header"":""Ship"",
                ""options"":[{""label"":""Yes""},{""label"":""No"",""description"":""Wait""}]}]}");
            Assert.True(JToken.DeepEquals(expected, json), json.ToString());
        }

        [Fact]
        public void Question_ParseAnswers()
        {
            var payload = Utility.AssertSubType<InteractionPayload, BlockActionsPayload>("BlockKit/Interaction_QuestionSubmit.json");
            var action = Assert.Single(payload.Actions);
            Assert.Equal(Question.SubmitActionId, action.ActionId);
            var answers = Question.ParseAnswers(action.Value);
            Assert.Equal("Staging", answers["Which environment should I deploy the web app to?"]);
            Assert.Equal("Unit tests, Smoke tests", answers["Which checks should I run before deploying?"]);
        }

        [Fact]
        public void StaticSelect_ShowSearchInput()
        {
            var select = Utility.AssertSubType<IMessageElement, StaticSelect>("BlockKit/StaticSelect_ShowSearchInput.json");
            Assert.True(select.ShowSearchInput);
            Assert.Null(JObject.FromObject(new StaticSelect("a"))["show_search_input"]);
        }

        [Fact]
        public async Task Admin_Analytics_ChannelsActivity()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.Admin.Analytics.GetChannelsActivity(new ChannelsActivityRequest
            {
                Date = "2026-09-30",
                Privacy = ChannelAnalyticsPrivacy.All,
                ChannelIds = new List<string> { "C0123ABCD", "C0456EFGH" },
                Limit = 500
            }), "admin.analytics.channels.activity", "Web/AdminAnalyticsChannelsActivity.json", nvc =>
            {
                Assert.Equal(4, nvc.Count);
                Assert.Equal("2026-09-30", nvc["date"]);
                Assert.Equal("all", nvc["privacy"]);
                Assert.Equal("C0123ABCD,C0456EFGH", nvc["channel_ids"]);
                Assert.Equal("500", nvc["limit"]);
            });
            Assert.Null(response.OtherFields);
            Assert.Equal("2025-11-01", response.AvailableDateRange.StartDate);
            Assert.Equal(42, response.Channels[0].MessageCount);
            Assert.Null(response.Channels[0].HuddleCount);
        }

        [Fact]
        public async Task Admin_Analytics_ChannelsActivity_NoRequest()
        {
            await Utility.AssertEncodedWebApi(c => c.Admin.Analytics.GetChannelsActivity(), "admin.analytics.channels.activity",
                "Web/AdminAnalyticsChannelsActivity.json", nvc => Assert.Empty(nvc));
        }

        [Fact]
        public async Task Admin_Analytics_ChannelsMetadata()
        {
            var response = await Utility.AssertEncodedWebApi(
                c => c.Admin.Analytics.GetChannelsMetadata(new ChannelsMetadataRequest { Query = "launch", Cursor = "abc" }),
                "admin.analytics.channels.metadata", "Web/AdminAnalyticsChannelsMetadata.json", nvc =>
                {
                    Assert.Equal("launch", nvc["query"]);
                    Assert.Equal("abc", nvc["cursor"]);
                });
            Assert.Null(response.OtherFields);
            Assert.Equal(120, response.Channels[0].TotalMemberCount);
        }

        [Fact]
        public async Task Slackbot_ListFeedback()
        {
            var response = await Utility.AssertEncodedWebApi(
                c => c.Slackbot.ListFeedback(new SlackbotMetricsRequest(1791000000, 1791300000) { Limit = 200 }),
                "slackbot.feedback.list", "Web/SlackbotFeedbackList.json", nvc =>
                {
                    Assert.Equal("1791000000", nvc["since"]);
                    Assert.Equal("1791300000", nvc["until"]);
                    Assert.Equal("200", nvc["limit"]);
                });
            Assert.Null(response.OtherFields);
            var feedback = Assert.Single(response.Feedback);
            Assert.Equal(SlackbotFeedbackMessagesStatus.Shared, feedback.MessagesStatus);
            Assert.Equal("assistant", feedback.Messages[1].Role);
        }

        [Fact]
        public async Task Slackbot_ListTraces()
        {
            var response = await Utility.AssertEncodedWebApi(
                c => c.Slackbot.ListTraces(new SlackbotMetricsRequest(1791000000, 1791300000)),
                "slackbot.traces.list", "Web/SlackbotTracesList.json", nvc => Assert.Equal(2, nvc.Count));
            Assert.Null(response.OtherFields);
            Assert.Equal("slackbot", response.TracesData.SelectToken("resourceSpans[0].resource.attributes[0].value.stringValue"));
        }

        [Fact]
        public async Task Apps_ManagedInstall()
        {
            var response = await Utility.AssertWebApi(c => c.Apps.ManagedInstall(new ManagedInstallRequest("A12345678")
            {
                TeamIds = new List<string> { "T1", "T2" },
                RequestApproval = true
            }), "apps.managedInstall", "Web/AppsManagedInstall.json", jo =>
            {
                Assert.Equal(3, jo.Count);
                Assert.Equal("A12345678", jo.Value<string>("app_id"));
                jo.CompareJArray("team_ids", "T1", "T2");
                Assert.True(jo.Value<bool>("request_approval"));
            });
            Assert.Equal("xoxb-...", response.ApiAccessTokens.BotAccessToken);
        }

        [Fact]
        public async Task Apps_ManagedInstall_NeedsApproval()
        {
            var response = await Utility.AssertWebApi(c => c.Apps.ManagedInstall(new ManagedInstallRequest("A12345678")),
                "apps.managedInstall", "Web/AppsManagedInstallApproval.json", jo => Assert.Single(jo.Properties()));
            Assert.StartsWith("https://slack.com/oauth/v2/authorize", response.OAuthAuthorizeUrl);
        }

        [Fact]
        public async Task Apps_RevokeManagedTeamAccess()
        {
            await Utility.AssertWebApi(c => c.Apps.RevokeManagedTeamAccess("A1", new[] { "T1", "T2" }, true), "apps.managed.teamAccess.revoke", jo =>
            {
                Assert.Equal("A1", jo.Value<string>("app_id"));
                Assert.Equal(2, ((JArray)jo["team_ids"]).Count);
                Assert.True(jo.Value<bool>("exclude_future_workspaces"));
            });
        }

        [Fact]
        public async Task Apps_ConnectAndDisconnectManager()
        {
            await Utility.AssertWebApi(c => c.Apps.ConnectManager("A1"), "apps.connectManager", jo => Assert.Equal("A1", jo.Value<string>("app_id")));
            await Utility.AssertWebApi(c => c.Apps.DisconnectManager("A1"), "apps.disconnectManager", jo => Assert.Equal("A1", jo.Value<string>("app_id")));
        }

        [Fact]
        public async Task Apps_Collaborators()
        {
            await Utility.AssertEncodedWebApi(c => c.Apps.AddCollaborator("A1", "U1"), "apps.collaborators.add", nvc =>
            {
                Assert.Equal("A1", nvc["app_id"]);
                Assert.Equal("U1", nvc["user_id"]);
            });

            var list = await Utility.AssertEncodedWebApi(c => c.Apps.ListCollaborators("A1", "abc", 50), "apps.collaborators.list",
                "Web/AppsCollaboratorsList.json", nvc =>
                {
                    Assert.Equal("A1", nvc["app_id"]);
                    Assert.Equal("abc", nvc["cursor"]);
                    Assert.Equal("50", nvc["limit"]);
                });
            Assert.Null(list.OtherFields);
            Assert.Equal("U87654321", list.Collaborators[1].UserId);

            var removed = await Utility.AssertEncodedWebApi(c => c.Apps.RemoveCollaborator("A1", "U1"), "apps.collaborators.remove",
                "Web/AppsCollaboratorsRemove.json", nvc => Assert.Equal("U1", nvc["user_id"]));
            Assert.Null(removed.OtherFields);
            Assert.Single(removed.Warnings);
        }

        [Fact]
        public void Event_ManagedAppDeleted()
        {
            var deleted = Utility.AssertSubType<CallbackEvent, ManagedAppDeleted>("Events/ManagedAppDeleted.json");
            Assert.Equal("A12345678", deleted.AppId);
        }
    }
}
