using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.WebApi.Agents;
using Slack.NetStandard.WebApi.Apps;
using Slack.NetStandard.WebApi.Apps.Manifest;
using Slack.NetStandard.WebApi.Bookmarks;
using Slack.NetStandard.WebApi.Slackbot;
using Slack.NetStandard.WebApi.Todos;
using Xunit;

namespace Slack.NetStandard.Tests
{
    /// <summary>Methods and fields from the docs.slack.dev changelog, November and December 2026.</summary>
    public class WebApiTests_Changelog202612
    {
        [Fact]
        public async Task Todos_Create_FromMessage()
        {
            var response = await Utility.AssertWebApi(c => c.Todos.Create(new TodoCreateRequest
            {
                ChannelId = "C0123456789",
                MessageTs = "1752899999.000100",
                DateDue = 1753056000
            }), "todos.create", "Web/TodoUpdate.json", jo =>
            {
                Assert.Equal("C0123456789", jo.Value<string>("channel_id"));
                Assert.Equal("1752899999.000100", jo.Value<string>("message_ts"));
                Assert.Equal(1753056000, jo.Value<long>("date_due"));
                Assert.Null(jo["title"]);
            });
            Assert.Equal(TodoSourceType.Message, response.Todo.SourceType);
        }

        [Fact]
        public async Task Todos_Update()
        {
            var response = await Utility.AssertWebApi(c => c.Todos.Update(new TodoUpdateRequest
            {
                TodoId = "bWFudWFsOlRkMDlBQkNERUY",
                Status = TodoStatus.Completed,
                DateDue = 0
            }), "todos.update", "Web/TodoUpdate.json", jo =>
            {
                Assert.Equal("bWFudWFsOlRkMDlBQkNERUY", jo.Value<string>("todo_id"));
                Assert.Equal("completed", jo.Value<string>("status"));
                Assert.Equal(0, jo.Value<long>("date_due"));
                Assert.Null(jo["title"]);
                Assert.Null(jo["date_snoozed_until"]);
            });
            Assert.Equal(1753060000, response.Todo.DateCompleted);
        }

        [Fact]
        public async Task Todos_List()
        {
            var response = await Utility.AssertWebApi(c => c.Todos.List(new TodoListRequest
            {
                Status = TodoStatus.All,
                SortBy = TodoSortBy.DateCreated,
                SortDirection = "desc",
                Limit = 50
            }), "todos.list", "Web/TodoList.json", jo =>
            {
                Assert.Equal("all", jo.Value<string>("status"));
                Assert.Equal("date_created", jo.Value<string>("sort_by"));
                Assert.Equal("desc", jo.Value<string>("sort_direction"));
                Assert.Equal(50, jo.Value<int>("limit"));
            });
            Assert.Equal(2, response.Todos.Count);
            Assert.Null(response.Todos[1].ChannelId);
        }

        [Fact]
        public async Task Todos_List_Defaults()
        {
            await Utility.AssertWebApi(c => c.Todos.List(), "todos.list", "Web/TodoList.json", jo => Assert.Empty(jo.Properties()));
        }

        [Fact]
        public async Task Bookmarks_List_IncludeFolders()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.Bookmarks.List("C1RQ000", true), "bookmarks.list", "Web/BookmarksListFolders.json", nvc =>
            {
                Assert.Equal("C1RQ000", nvc["channel_id"]);
                Assert.Equal("true", nvc["include_folders"]);
            });
            Assert.Equal("Bk123ABC4DEF", response.Bookmarks[0].ParentId);
            Assert.Equal(BookmarkType.LocalFolder, response.Bookmarks[1].Type);
            Assert.Null(response.Bookmarks[1].ParentId);
            Assert.Null(response.Bookmarks[0].OtherFields);
        }

        [Fact]
        public async Task Bookmarks_List_WithoutFolders_DoesNotSendFlag()
        {
            await Utility.AssertEncodedWebApi(c => c.Bookmarks.List("C1RQ000", false), "bookmarks.list", "Web/BookmarksListFolders.json",
                nvc => Assert.Null(nvc["include_folders"]));
        }

        [Fact]
        public async Task Bookmarks_Add_LinkInFolder()
        {
            await Utility.AssertWebApi(c => c.Bookmarks.Add(new AddBookmarkRequest("C1RQ000", "Incident runbook", BookmarkType.Link)
            {
                Link = "https://example.com/runbooks/incidents",
                ParentId = "Bk123ABC4DEF"
            }), "bookmarks.add", jo =>
            {
                Assert.Equal("link", jo.Value<string>("type"));
                Assert.Equal("Bk123ABC4DEF", jo.Value<string>("parent_id"));
                Assert.Null(jo["access_level"]);
            }, new BookmarkResponse());
        }

        [Fact]
        public void AuthProvider_Block()
        {
            var block = Utility.AssertSubType<IMessageBlock, AuthProvider>("BlockKit/AuthProvider.json");
            Assert.True(block.IsConnected);
            Assert.Equal("zev@example.com", block.ConnectedIdentity.Text);
            Assert.Equal("borant_manage", block.Accessory.ActionId);
        }

        [Fact]
        public void AuthProvider_Disconnected_StillSendsIsConnected()
        {
            var json = JObject.FromObject(new AuthProvider("borant", "Borant", false));
            Assert.Equal("auth_provider", json.Value<string>("type"));
            Assert.False(json.Value<bool>("is_connected"));
            Assert.Null(json["fallback"]);
        }

        [Fact]
        public async Task Apps_RequestUserConnectionAuth()
        {
            await Utility.AssertWebApi(c => c.Apps.RequestUserConnectionAuth(new RequestUserConnectionAuthRequest
            {
                TriggerId = "1293638028594.1249184885746.0d121a0e01d2e7a795ecc7a62880a406",
                PrimaryProvider = new AuthProviderConnection("borant", "Borant", false) { AuthUrl = "https://accounts.example.com/oauth" }
            }), "apps.user.connection.requestAuth", jo =>
            {
                Assert.Equal("1293638028594.1249184885746.0d121a0e01d2e7a795ecc7a62880a406", jo.Value<string>("trigger_id"));
                Assert.Null(jo["user_id"]);
                var provider = jo.Value<JObject>("primary_provider");
                Assert.Null(provider["type"]);
                Assert.Equal("borant", provider.Value<string>("value"));
                Assert.Equal("Borant", provider["name"].Value<string>("text"));
                Assert.False(provider.Value<bool>("is_connected"));
                Assert.Equal("https://accounts.example.com/oauth", provider.Value<string>("auth_url"));
            });
        }

        [Fact]
        public async Task Apps_BulkUpdateUserConnections()
        {
            var response = await Utility.AssertWebApi(c => c.Apps.BulkUpdateUserConnections(new BulkUpdateUserConnectionsRequest
            {
                ConnectedUserIds = { "U01ABCDEF" }
            }), "apps.user.connection.bulkUpdate", "Web/AppsUserConnectionBulkUpdate.json", jo =>
            {
                Assert.Equal("U01ABCDEF", jo.Value<JArray>("connected_user_ids").Single().Value<string>());
                Assert.Null(jo["disconnected_user_ids"]);
            });
            Assert.Equal("user_not_found", response.Failures.Single().Error);
        }

        [Fact]
        public void Manifest_UserConnections()
        {
            var features = JsonConvert.DeserializeObject<Features>("{\"user_connections\":{\"is_enabled\":true,\"auth_hosts\":[\"example.com\"]}}");
            Assert.True(features.UserConnections.IsEnabled);
            Assert.Equal("example.com", features.UserConnections.AuthHosts.Single());
            Assert.Null(features.OtherFields);
        }

        [Fact]
        public async Task Slackbot_SkillSets_Create()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Create(new SlackbotSkillSetCreateRequest { DisplayName = "Sales toolkit" }),
                "slackbot.skillSets.create", "Web/SlackbotSkillSetCreate.json", jo =>
                {
                    Assert.Equal("Sales toolkit", jo.Value<string>("display_name"));
                    Assert.Null(jo["description"]);
                });
            Assert.True(response.SkillSet.IsInLibrary);
        }

        [Fact]
        public async Task Slackbot_SkillSets_Update_ClearDescription()
        {
            await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Update(new SlackbotSkillSetUpdateRequest { SkillSetId = "F0789IJKL", Description = "" }),
                "slackbot.skillSets.update", jo =>
                {
                    Assert.Equal("F0789IJKL", jo.Value<string>("skill_set_id"));
                    Assert.Equal("", jo.Value<string>("description"));
                    Assert.Null(jo["display_name"]);
                }, new SlackbotSkillSetResponse());
        }

        [Fact]
        public async Task Slackbot_SkillSets_Delete()
        {
            await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Delete("F0789IJKL"), "slackbot.skillSets.delete", jo =>
            {
                Assert.Single(jo.Children());
                Assert.Equal("F0789IJKL", jo.Value<string>("skill_set_id"));
            });
        }

        [Fact]
        public async Task Slackbot_SkillSets_Info()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Info("F0789IJKL"), "slackbot.skillSets.info", "Web/SlackbotSkillSetInfo.json",
                jo => Assert.Equal("F0789IJKL", jo.Value<string>("skill_set_id")));
            Assert.Equal(2, response.Items.Count);
            Assert.Equal("Call prep", response.Items[0].Skill.DisplayName);
            Assert.Null(response.Items[1].Skill);
        }

        [Fact]
        public async Task Slackbot_SkillSets_List()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.SkillSets.List(new SlackbotSkillSetListRequest { Filter = SlackbotSkillSetFilter.Editable }),
                "slackbot.skillSets.list", "Web/SlackbotSkillSetList.json", jo => Assert.Equal("editable", jo.Value<string>("filter")));
            Assert.Equal("dGVhbTpDMDYxRkE1UEI=", response.ResponseMetadata.NextCursor);
        }

        [Fact]
        public async Task Slackbot_SkillSets_Items_Add_PartialFailure()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Items.Add("F0789IJKL", "F0123ABCD", "F0456EFGH"),
                "slackbot.skillSets.items.add", "Web/SlackbotSkillSetItemsFailed.json", jo =>
                {
                    Assert.Equal("F0789IJKL", jo.Value<string>("skill_set_id"));
                    Assert.Equal(new[] { "F0123ABCD", "F0456EFGH" }, jo.Value<JArray>("skill_ids").Values<string>());
                });
            Assert.False(response.OK);
            Assert.Equal("skill_set_full", response.FailedSkills.Single().Error);
        }

        [Fact]
        public async Task Slackbot_SkillSets_Items_Remove()
        {
            await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Items.Remove("F0789IJKL", "F0123ABCD"), "slackbot.skillSets.items.remove",
                jo => Assert.Single(jo.Value<JArray>("skill_ids")), new SlackbotSkillSetItemsResponse());
        }

        [Fact]
        public async Task Slackbot_SkillSets_Library()
        {
            await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Library.Add("F0789IJKL"), "slackbot.skillSets.library.add",
                jo => Assert.Equal("F0789IJKL", jo.Value<string>("skill_set_id")));
            await Utility.AssertWebApi(c => c.Slackbot.SkillSets.Library.Remove("F0789IJKL"), "slackbot.skillSets.library.remove",
                jo => Assert.Equal("F0789IJKL", jo.Value<string>("skill_set_id")));
        }

        [Fact]
        public async Task Agents_SetView_PullRequest()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.SetView(new AgentSetViewRequest
            {
                ChannelId = "C9876543210",
                Type = AgentViewType.PullRequest,
                ViewKey = "borant/billing#42",
                Name = "Migrate billing cron",
                PrUrl = "https://github.com/borant/billing/pull/42/files"
            }), "agents.conversations.setView", jo =>
            {
                Assert.Equal("pull_request", jo.Value<string>("type"));
                Assert.Equal("https://github.com/borant/billing/pull/42/files", jo.Value<string>("pr_url"));
                Assert.Null(jo["content"]);
                Assert.Null(jo["blocks"]);
            }, new AgentSetViewResponse { OK = true, Warning = "github_not_connected", PrUrl = "https://github.com/borant/billing/pull/42" });
            Assert.Equal("github_not_connected", response.Warning);
        }

        [Fact]
        public async Task Agents_SetView_List_And_HtmlFile()
        {
            await Utility.AssertWebApi(c => c.Agents.Conversations.SetView(new AgentSetViewRequest
            {
                ChannelId = "C9876543210",
                Type = AgentViewType.List,
                ListId = "F0123456792"
            }), "agents.conversations.setView", jo =>
            {
                Assert.Equal("list", jo.Value<string>("type"));
                Assert.Equal("F0123456792", jo.Value<string>("list_id"));
            }, new AgentSetViewResponse());

            await Utility.AssertWebApi(c => c.Agents.Conversations.SetView(new AgentSetViewRequest
            {
                ChannelId = "C9876543210",
                ViewKey = "reports/coverage.html",
                FileId = "F0123456789"
            }), "agents.conversations.setView", jo =>
            {
                Assert.Equal("F0123456789", jo.Value<string>("file_id"));
                Assert.Null(jo["type"]);
            }, new AgentSetViewResponse());
        }

        [Fact]
        public async Task Agents_SetProperties_PrStatus()
        {
            await Utility.AssertWebApi(c => c.Agents.Conversations.SetProperties(new AgentSetPropertiesRequest
            {
                ChannelId = "C9876543210",
                CodeChannel = new AgentCodeChannelProperties { PrStatus = AgentPrStatus.Draft }
            }), "agents.conversations.setProperties", jo =>
            {
                var codeChannel = jo.Value<JObject>("code_channel");
                Assert.Equal("draft", codeChannel.Value<string>("pr_status"));
                Assert.Null(codeChannel["context_bar_items"]);
            }, new AgentChannelResponse());
        }

        [Fact]
        public async Task Agents_SetProperties_ClearPrStatus_SendsEmptyString()
        {
            await Utility.AssertWebApi(c => c.Agents.Conversations.SetProperties(new AgentSetPropertiesRequest
            {
                ChannelId = "C9876543210",
                CodeChannel = new AgentCodeChannelProperties { PrStatus = AgentPrStatus.None }
            }), "agents.conversations.setProperties",
                jo => Assert.Equal("", jo["code_channel"].Value<string>("pr_status")), new AgentChannelResponse());
        }

        [Fact]
        public async Task Agents_ListViews_SessionViews()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.ListViews("C9876543210"), "agents.conversations.listViews",
                "Web/AgentsListSessionViews.json", jo => Assert.Equal("C9876543210", jo.Value<string>("channel_id")));
            Assert.Single(response.Views);
            Assert.Equal(5, response.SessionViews.Count);
            Assert.Equal("code", response.SessionViews[1].ViewId);
            Assert.Null(response.SessionViews[1].OwnerBotUserId);
            var pr = response.SessionViews[4];
            Assert.Equal(AgentViewType.PullRequest, pr.Type);
            Assert.Equal("https://github.com/borant/billing/pull/42", pr.PrUrl);
            Assert.Null(pr.FileId);
        }

        [Fact]
        public void Manifest_AgentTasksEnabled()
        {
            var appHome = JsonConvert.DeserializeObject<AppHomeFeature>("{\"messages_tab_enabled\":true,\"agent_tasks_enabled\":false}");
            Assert.False(appHome.AgentTasksEnabled);
            Assert.Null(JObject.FromObject(new AppHomeFeature())["agent_tasks_enabled"]);
        }
    }
}
