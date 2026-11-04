using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Objects;
using Slack.NetStandard.WebApi;
using Slack.NetStandard.WebApi.Apps;
using Slack.NetStandard.WebApi.Entity;
using Xunit;

namespace Slack.NetStandard.Tests
{
    /// <summary>Methods added after comparing the library with the methods reference.</summary>
    public class WebApiTests_Additions
    {
        [Fact]
        public async Task Conversations_Mark()
        {
            await Utility.AssertWebApi(c => c.Conversations.Mark("C012345678", "1593473566.000200"), "conversations.mark", jo =>
            {
                Assert.Equal("C012345678", jo.Value<string>("channel"));
                Assert.Equal("1593473566.000200", jo.Value<string>("ts"));
            });
        }

        [Fact]
        public async Task Canvases_GetContent()
        {
            var response = await Utility.AssertWebApi(c => c.Canvases.GetContent("F1234ABCD", "html"), "canvases.getContent", "Web/CanvasContent.json", jo =>
            {
                Assert.Equal("F1234ABCD", jo.Value<string>("canvas_id"));
                Assert.Equal("html", jo.Value<string>("content_type"));
            });
            Assert.StartsWith("# Project plan", response.Content);
        }

        [Fact]
        public async Task Blocks_Validate_Blocks()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.Blocks.Validate(new IMessageBlock[] { new Header("Hello") }), "blocks.validate", nvc =>
            {
                Assert.Single(nvc.AllKeys, k => k != "token");
                var blocks = JArray.Parse(nvc["blocks"]);
                Assert.Equal("header", blocks[0].Value<string>("type"));
            });
            Assert.True(response.OK);
        }

        [Fact]
        public async Task Blocks_Validate_View()
        {
            await Utility.AssertEncodedWebApi(c => c.Blocks.Validate(new View { Type = "modal" }), "blocks.validate", nvc =>
            {
                Assert.Equal("modal", JObject.Parse(nvc["view"]).Value<string>("type"));
                Assert.Null(nvc["blocks"]);
            });
        }

        [Fact]
        public async Task Blocks_Validate_Error()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.Blocks.Validate(new Slack.NetStandard.Messages.Message()), "blocks.validate", "Web/BlocksValidateError.json", nvc =>
            {
                Assert.NotNull(nvc["message"]);
            });
            Assert.False(response.OK);
            Assert.Equal("/0/text/type", response.Errors.Single().Pointer);
            Assert.Equal("enum", response.Errors.Single().Constraint.Value<string>("type"));
        }

        [Fact]
        public async Task Files_DeleteComment()
        {
            await Utility.AssertEncodedWebApi(c => c.Files.DeleteComment("F1234567890", "Fc1234567890"), "files.comments.delete", nvc =>
            {
                Assert.Equal("F1234567890", nvc["file"]);
                Assert.Equal("Fc1234567890", nvc["id"]);
            });
        }

        [Fact]
        public async Task Functions_CompleteSuccess()
        {
            await Utility.AssertWebApi(c => c.Functions.CompleteSuccess("Fx12345ABCDE", new JObject(new JProperty("customer_id", "U0BPQUNTA"))), "functions.completeSuccess", jo =>
            {
                Assert.Equal("Fx12345ABCDE", jo.Value<string>("function_execution_id"));
                Assert.Equal("U0BPQUNTA", jo.Value<JObject>("outputs").Value<string>("customer_id"));
            });
        }

        [Fact]
        public async Task Functions_CompleteError()
        {
            await Utility.AssertWebApi(c => c.Functions.CompleteError("Fx12345ABCDE", "It failed"), "functions.completeError", jo =>
            {
                Assert.Equal("Fx12345ABCDE", jo.Value<string>("function_execution_id"));
                Assert.Equal("It failed", jo.Value<string>("error"));
            });
        }

        [Fact]
        public async Task AppsDataStore_Delete()
        {
            await Utility.AssertWebApi(c => c.Apps.Datastore.Delete("good_tunes", "4", "A123"), "apps.datastore.delete", jo =>
            {
                Assert.Equal("good_tunes", jo.Value<string>("datastore"));
                Assert.Equal("4", jo.Value<string>("id"));
                Assert.Equal("A123", jo.Value<string>("app_id"));
            });
        }

        [Fact]
        public async Task AppsDataStore_BulkGet()
        {
            var response = await Utility.AssertWebApi(c => c.Apps.Datastore.BulkGet("delicious_meals", new[] { "12462", "7" }), "apps.datastore.bulkGet", "Web/DatastoreBulkGet.json", jo =>
            {
                Assert.Equal("delicious_meals", jo.Value<string>("datastore"));
                Assert.Equal(new[] { "12462", "7" }, jo.Value<JArray>("ids").Values<string>().ToArray());
            });
            Assert.Equal("Shawarma", response.Items.Single()["meal"]);
        }

        [Fact]
        public async Task AppsDataStore_BulkPut()
        {
            var items = new List<Dictionary<string, object>> { new() { { "meal", "Shawarma" } } };
            var response = await Utility.AssertWebApi(c => c.Apps.Datastore.BulkPut("delicious_meals", items, "A123"), "apps.datastore.bulkPut", "Web/DatastoreBulkPut.json", jo =>
            {
                Assert.Equal("A123", jo.Value<string>("app_id"));
                Assert.Equal("Shawarma", jo.Value<JArray>("items")[0].Value<string>("meal"));
            });
            Assert.Empty(response.FailedItems);
        }

        [Fact]
        public async Task AppsDataStore_BulkDelete()
        {
            var response = await Utility.AssertWebApi(c => c.Apps.Datastore.BulkDelete("delicious_meals", new[] { "1", "2" }), "apps.datastore.bulkDelete", "Web/DatastoreBulkDelete.json", jo =>
            {
                Assert.Equal(2, jo.Value<JArray>("ids").Count);
            });
            Assert.Empty(response.FailedItems);
        }

        [Fact]
        public async Task AppsDataStore_Count()
        {
            var request = new DatastoreCountRequest("good_tunes")
            {
                Expression = "#artist = :artist_name",
                ExpressionAttributes = new Dictionary<string, object> { { "#artist", "artist" } },
                ExpressionValues = new Dictionary<string, object> { { ":artist_name", "Fred Rogers" } }
            };
            var response = await Utility.AssertWebApi(c => c.Apps.Datastore.Count(request), "apps.datastore.count", "Web/DatastoreCount.json", jo =>
            {
                Assert.Equal("good_tunes", jo.Value<string>("datastore"));
                Assert.Equal("#artist = :artist_name", jo.Value<string>("expression"));
                Assert.Equal("Fred Rogers", jo.Value<JObject>("expression_values").Value<string>(":artist_name"));
            });
            Assert.Equal(2, response.Count);
        }

        [Fact]
        public async Task Entity_PresentComments()
        {
            var request = new PresentCommentsRequest
            {
                TriggerId = "1234567890123.1234567890123.abcdef",
                CanPostComment = true,
                DeleteActionId = "delete-comment",
                Comments =
                {
                    new EntityComment
                    {
                        Id = "comment-1",
                        Sender = new Slack.NetStandard.Objects.WorkObjects.EntityPayloadFieldInnerUser { UserId = "U123456789" },
                        Timestamp = 1741164235,
                        CanDelete = true,
                        Comment = new EntityCommentContent { Value = "Plain text comment", Format = "markdown" }
                    }
                }
            };
            await Utility.AssertWebApi(c => c.Entity.PresentComments(request), "entity.presentComments", jo =>
            {
                Assert.Equal("delete-comment", jo.Value<string>("delete_action_id"));
                var comment = jo.Value<JArray>("comments")[0];
                Assert.Equal("U123456789", comment["sender"].Value<string>("user_id"));
                Assert.Equal(1741164235, comment.Value<long>("timestamp"));
                Assert.Equal("markdown", comment["comment"].Value<string>("format"));
            });
        }

        [Fact]
        public async Task Entity_AcknowledgeCommentAction()
        {
            await Utility.AssertWebApi(c => c.Entity.AcknowledgeCommentAction(new AcknowledgeCommentActionRequest
            {
                TriggerId = "123.456.abc",
                Error = "could not save"
            }), "entity.acknowledgeCommentAction", jo =>
            {
                Assert.Equal("123.456.abc", jo.Value<string>("trigger_id"));
                Assert.Equal("could not save", jo.Value<string>("error"));
                Assert.Null(jo["comment"]);
            });
        }

        // ---- slackbot.skills

        [Fact]
        public async Task Slackbot_Skills_Create()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.Skills.Create(new Slack.NetStandard.WebApi.Slackbot.SlackbotSkillCreateRequest
            {
                DisplayName = "Daily priorities",
                Instructions = "# Purpose",
                Category = Slack.NetStandard.WebApi.Slackbot.SlackbotSkillCategory.Productivity,
                McpServers = { new Slack.NetStandard.WebApi.Slackbot.SlackbotSkillMcpServer { AppId = "A0123ABCD" } }
            }), "slackbot.skills.create", "Web/SlackbotSkill.json", jo =>
            {
                Assert.Equal("Daily priorities", jo.Value<string>("display_name"));
                Assert.Equal("productivity", jo.Value<string>("category"));
                Assert.Null(jo["canvas_id"]);
                Assert.Equal("A0123ABCD", jo.Value<JArray>("mcp_servers")[0].Value<string>("app_id"));
            });
            Assert.Equal("F0123ABCD", response.Skill.Id);
            Assert.Null(response.Skill.Name);
        }

        [Fact]
        public async Task Slackbot_Skills_Update_ClearMcpServers()
        {
            await Utility.AssertWebApi(c => c.Slackbot.Skills.Update(new Slack.NetStandard.WebApi.Slackbot.SlackbotSkillUpdateRequest
            {
                SkillId = "F0123ABCD",
                Description = "",
                ReplaceMcpServers = true
            }), "slackbot.skills.update", "Web/SlackbotSkill.json", jo =>
            {
                Assert.Equal("F0123ABCD", jo.Value<string>("skill_id"));
                Assert.Equal("", jo.Value<string>("description"));
                Assert.Empty(jo.Value<JArray>("mcp_servers"));
                Assert.Null(jo["display_name"]);
            });
        }

        [Fact]
        public async Task Slackbot_Skills_Update_Untouched_McpServers_Not_Sent()
        {
            await Utility.AssertWebApi(c => c.Slackbot.Skills.Update(new Slack.NetStandard.WebApi.Slackbot.SlackbotSkillUpdateRequest
            {
                SkillId = "F0123ABCD",
                DisplayName = "New"
            }), "slackbot.skills.update", "Web/SlackbotSkill.json", jo => Assert.Null(jo["mcp_servers"]));
        }

        [Fact]
        public async Task Slackbot_Skills_Delete()
        {
            await Utility.AssertWebApi(c => c.Slackbot.Skills.Delete("F0123ABCD"), "slackbot.skills.delete", jo =>
            {
                Assert.Single(jo.Children());
                Assert.Equal("F0123ABCD", jo.Value<string>("skill_id"));
            });
        }

        [Fact]
        public async Task Slackbot_Skills_Info()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.Skills.Info("F0123ABCD"), "slackbot.skills.info", "Web/SlackbotSkill.json",
                jo => Assert.Equal("F0123ABCD", jo.Value<string>("skill_id")));
            Assert.StartsWith("# Purpose", response.Skill.Instructions);
        }

        [Fact]
        public async Task Slackbot_Skills_List()
        {
            var response = await Utility.AssertWebApi(c => c.Slackbot.Skills.List(new Slack.NetStandard.WebApi.Slackbot.SlackbotSkillListRequest
            {
                Filter = Slack.NetStandard.WebApi.Slackbot.SlackbotSkillFilter.Owned,
                Limit = 10
            }), "slackbot.skills.list", "Web/SlackbotSkillList.json", jo =>
            {
                Assert.Equal("owned", jo.Value<string>("filter"));
                Assert.Equal(10, jo.Value<int>("limit"));
            });
            Assert.Equal("dGVhbTpDMDYxRkE1UEI=", response.ResponseMetadata.NextCursor);
            Assert.Single(response.Skills);
        }

        [Fact]
        public async Task Slackbot_Skills_Library()
        {
            await Utility.AssertWebApi(c => c.Slackbot.Skills.Library.Add("F0123ABCD"), "slackbot.skills.library.add", jo => Assert.Equal("F0123ABCD", jo.Value<string>("skill_id")));
            await Utility.AssertWebApi(c => c.Slackbot.Skills.Library.Remove("F0123ABCD"), "slackbot.skills.library.remove", jo => Assert.Equal("F0123ABCD", jo.Value<string>("skill_id")));
        }

        // ---- agents.conversations

        [Fact]
        public async Task Agents_Conversations_Create()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.Create(new Slack.NetStandard.WebApi.Agents.AgentConversationCreateRequest
            {
                Name = "Help me debug",
                SessionId = "ses_abc123",
                IsPrivate = true,
                OriginChannelId = "C1234567890",
                OriginMessageTimestamp = "1234567890.123456"
            }), "agents.conversations.create", "Web/AgentsConversationCreate.json", jo =>
            {
                Assert.Equal("ses_abc123", jo.Value<string>("session_id"));
                Assert.True(jo.Value<bool>("is_private"));
                Assert.Equal("1234567890.123456", jo.Value<string>("origin_message_ts"));
                Assert.Null(jo["team_id"]);
            });
            Assert.Equal("C9876543210", response.ChannelId);
        }

        [Fact]
        public async Task Agents_Conversations_Archive()
        {
            await Utility.AssertWebApi(c => c.Agents.Conversations.Archive("C9876543210"), "agents.conversations.archive", jo =>
            {
                Assert.Single(jo.Children());
                Assert.Equal("C9876543210", jo.Value<string>("channel_id"));
            });
        }

        [Fact]
        public async Task Agents_Conversations_GetCanvas()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.GetCanvas(new Slack.NetStandard.WebApi.Agents.AgentCanvasRequest
            {
                Channel = "C9876543210",
                CanvasId = "F1234567890",
                IncludeResolved = true
            }), "agents.conversations.getCanvas", "Web/AgentsGetCanvas.json", jo =>
            {
                Assert.Equal("C9876543210", jo.Value<string>("channel"));
                Assert.Equal("F1234567890", jo.Value<string>("canvas_id"));
                Assert.True(jo.Value<bool>("include_resolved"));
            });
            Assert.Equal("Migration plan", response.Title);
            Assert.Equal("+1, those are the riskiest", response.Comments.Single().Replies.Single().Text);
        }

        [Fact]
        public async Task Agents_Conversations_SetCanvasContent()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.SetCanvasContent(new Slack.NetStandard.WebApi.Agents.AgentSetCanvasContentRequest
            {
                Channel = "C9876543210",
                CanvasId = "F1234567890",
                Content = "# Migration plan"
            }), "agents.conversations.setCanvasContent", "Web/AgentsSetCanvasContent.json", jo => Assert.Equal("# Migration plan", jo.Value<string>("content")));
            Assert.Equal(2, response.SectionsChangedCount);
        }

        [Fact]
        public async Task Agents_Conversations_SetCommands()
        {
            var request = new Slack.NetStandard.WebApi.Agents.AgentSetCommandsRequest { ChannelId = "C9876543210" };
            request.Commands.Add(new Slack.NetStandard.WebApi.Agents.AgentCommand("plan", "Make a plan", "[title]"));
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.SetCommands(request), "agents.conversations.setCommands", "Web/AgentsSetCommands.json", jo =>
            {
                var command = jo.Value<JArray>("commands")[0];
                Assert.Equal("plan", command.Value<string>("name"));
                Assert.Equal("[title]", command.Value<string>("argument_hint"));
            });
            Assert.Equal(3, response.CommandCount);
        }

        [Fact]
        public async Task Agents_Conversations_SetCommands_Empty_Clears()
        {
            await Utility.AssertWebApi(c => c.Agents.Conversations.SetCommands(new Slack.NetStandard.WebApi.Agents.AgentSetCommandsRequest { ChannelId = "C1" }),
                "agents.conversations.setCommands", "Web/AgentsSetCommands.json", jo => Assert.Empty(jo.Value<JArray>("commands")));
        }

        [Fact]
        public async Task Agents_Conversations_SetProperties()
        {
            var request = new Slack.NetStandard.WebApi.Agents.AgentSetPropertiesRequest
            {
                ChannelId = "C9876543210",
                CodeChannel = new Slack.NetStandard.WebApi.Agents.AgentCodeChannelProperties
                {
                    ContextBarItems = { new Slack.NetStandard.WebApi.Agents.AgentContextBarItem { Key = "repo", Label = "Repository", Url = "https://example.com/repo" } }
                }
            };
            await Utility.AssertWebApi(c => c.Agents.Conversations.SetProperties(request), "agents.conversations.setProperties", "Web/AgentsConversationCreate.json", jo =>
            {
                Assert.Equal("repo", jo["code_channel"]["context_bar_items"][0].Value<string>("key"));
                Assert.Null(jo["agent_resource"]);
            });
        }

        [Fact]
        public async Task Agents_Conversations_SetView()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.SetView(new Slack.NetStandard.WebApi.Agents.AgentSetViewRequest
            {
                ChannelId = "C9876543210",
                Type = Slack.NetStandard.WebApi.Agents.AgentViewType.BlockKit,
                ViewKey = "plan",
                Blocks = { new Header("Plan") },
                Name = "Plan",
                ContentSecurityPolicy = new Slack.NetStandard.WebApi.Agents.AgentViewContentSecurityPolicy { ResourceDomains = { "https://cdn.example.com" } }
            }), "agents.conversations.setView", "Web/AgentsSetView.json", jo =>
            {
                Assert.Equal("block_kit", jo.Value<string>("type"));
                Assert.Equal("header", jo.Value<JArray>("blocks")[0].Value<string>("type"));
                Assert.Equal("https://cdn.example.com", jo["csp"]["resource_domains"][0].Value<string>());
                Assert.Null(jo["content"]);
            });
            Assert.Equal("Ct1234567890", response.ViewId);
            Assert.Equal(1, response.ContentVersion);
        }

        [Fact]
        public async Task Agents_Conversations_ListViews()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.ListViews("C9876543210"), "agents.conversations.listViews", "Web/AgentsListViews.json",
                jo => Assert.Equal("C9876543210", jo.Value<string>("channel_id")));
            Assert.Equal(2, response.Views.Count);
            Assert.Null(response.Views[1].ViewKey);
        }

        [Fact]
        public async Task Agents_Conversations_RemoveView()
        {
            var response = await Utility.AssertWebApi(c => c.Agents.Conversations.RemoveView(new Slack.NetStandard.WebApi.Agents.AgentRemoveViewRequest
            {
                ChannelId = "C9876543210",
                ViewKey = "plan"
            }), "agents.conversations.removeView", "Web/AgentsRemoveView.json", jo =>
            {
                Assert.Equal("plan", jo.Value<string>("view_key"));
                Assert.Null(jo["view_id"]);
            });
            Assert.Equal("T1234567890", response.ViewId);
        }

        // ---- Slack Connect and distribution permissions

        [Fact]
        public async Task Conversations_SetExternalInvitePermissions()
        {
            await Utility.AssertWebApi(c => c.Conversations.SetExternalInvitePermissions("C123456", "T726G27TT", Slack.NetStandard.WebApi.Conversations.ExternalInvitePermissionAction.Upgrade),
                "conversations.externalInvitePermissions.set", jo =>
                {
                    Assert.Equal("C123456", jo.Value<string>("channel"));
                    Assert.Equal("T726G27TT", jo.Value<string>("target_team"));
                    Assert.Equal("upgrade", jo.Value<string>("action"));
                });
        }

        [Fact]
        public async Task Conversations_RequestSharedInvite_Approve()
        {
            var response = await Utility.AssertWebApi(c => c.Conversations.RequestSharedInvite.Approve(new Slack.NetStandard.WebApi.Conversations.RequestSharedInviteApproveRequest
            {
                InviteId = "I012345ABCD",
                IsExternalLimited = true,
                Message = new Slack.NetStandard.WebApi.Conversations.RequestSharedInviteMessage { Text = "hello", IsOverride = true }
            }), "conversations.requestSharedInvite.approve", "Web/RequestSharedInvite.json", jo =>
            {
                Assert.Equal("I012345ABCD", jo.Value<string>("invite_id"));
                Assert.True(jo.Value<bool>("is_external_limited"));
                Assert.True(jo["message"].Value<bool>("is_override"));
                Assert.Null(jo["channel_id"]);
            });
            Assert.Equal("I012345ABCD", response.InviteId);
        }

        [Fact]
        public async Task Conversations_RequestSharedInvite_Deny()
        {
            await Utility.AssertWebApi(c => c.Conversations.RequestSharedInvite.Deny("I012345ABCD", "Not now"), "conversations.requestSharedInvite.deny", "Web/RequestSharedInvite.json", jo =>
            {
                Assert.Equal("I012345ABCD", jo.Value<string>("invite_id"));
                Assert.Equal("Not now", jo.Value<string>("message"));
            });
        }

        [Fact]
        public async Task Conversations_RequestSharedInvite_List()
        {
            var response = await Utility.AssertWebApi(c => c.Conversations.RequestSharedInvite.List(new Slack.NetStandard.WebApi.Conversations.RequestSharedInviteListRequest
            {
                IncludeDenied = true,
                Limit = 50
            }), "conversations.requestSharedInvite.list", "Web/RequestSharedInviteList.json", jo =>
            {
                Assert.True(jo.Value<bool>("include_denied"));
                Assert.Equal(50, jo.Value<int>("limit"));
                Assert.Null(jo["invite_ids"]);
            });
            Assert.Equal(2, response.InviteRequests.Count);
            Assert.Equal("acme-corp", response.InviteRequests[0].InvitingTeam.Domain);
            Assert.Equal("U123456", response.InviteRequests[0].TargetUser.RecipientUserId);
            Assert.Equal("E12345", response.InviteRequests[1].Channel.Connections.Single().Team.Id);
            Assert.Equal("aWQ6STAxNkszN0FBQUU=", response.ResponseMetadata.NextCursor);
        }

        [Fact]
        public async Task Functions_Distributions_Permissions()
        {
            var response = await Utility.AssertWebApi(c => c.Functions.Distributions.Permissions.Add(new Slack.NetStandard.WebApi.Functions.FunctionDistributionRequest
            {
                FunctionCallbackId = "my_function",
                FunctionAppId = "A12345",
                UserIds = { "U1234", "U2345" }
            }), "functions.distributions.permissions.add", "Web/FunctionDistribution.json", jo =>
            {
                Assert.Equal("my_function", jo.Value<string>("function_callback_id"));
                Assert.Equal(2, jo.Value<JArray>("user_ids").Count);
                Assert.Null(jo["function_id"]);
            });
            Assert.Equal("named_entities", response.PermissionType);
            Assert.Equal("joe_smith", response.Users.Single().Username);

            await Utility.AssertWebApi(c => c.Functions.Distributions.Permissions.List(new Slack.NetStandard.WebApi.Functions.FunctionDistributionListRequest { FunctionId = "Fn12345" }),
                "functions.distributions.permissions.list", "Web/FunctionDistribution.json", jo => Assert.Equal("Fn12345", jo.Value<string>("function_id")));

            await Utility.AssertWebApi(c => c.Functions.Distributions.Permissions.Remove(new Slack.NetStandard.WebApi.Functions.FunctionDistributionRequest { FunctionId = "Fn12345", UserIds = { "U1234" } }),
                "functions.distributions.permissions.remove", "Web/FunctionDistribution.json", jo => Assert.Equal("U1234", jo.Value<JArray>("user_ids")[0].Value<string>()));

            await Utility.AssertWebApi(c => c.Functions.Distributions.Permissions.Set(new Slack.NetStandard.WebApi.Functions.FunctionDistributionSetRequest
            {
                FunctionId = "Fn12345",
                PermissionType = Slack.NetStandard.WebApi.Functions.FunctionPermissionType.NamedEntities,
                TeamIds = { "T00000001" },
                OrgIds = { "E00000001" }
            }), "functions.distributions.permissions.set", "Web/FunctionDistribution.json", jo =>
            {
                Assert.Equal("named_entities", jo.Value<string>("permission_type"));
                Assert.Equal("T00000001", jo.Value<JArray>("team_ids")[0].Value<string>());
                Assert.Equal("E00000001", jo.Value<JArray>("org_ids")[0].Value<string>());
            });
        }

        // ---- apps, team, users

        [Fact]
        public async Task Apps_SetIcon_Url()
        {
            await Utility.AssertWebApi(c => c.Apps.SetIcon("A12345", "https://example.com/icon.png"), "apps.icon.set", jo =>
            {
                Assert.Equal("A12345", jo.Value<string>("app_id"));
                Assert.Equal("https://example.com/icon.png", jo.Value<string>("url"));
            });
        }

        [Fact]
        public async Task Apps_SetManagedPermissions()
        {
            await Utility.AssertWebApi(c => c.Apps.SetManagedPermissions("A12345", "app_owner"), "apps.managed.permissions.set", jo =>
            {
                Assert.Equal("A12345", jo.Value<string>("app_id"));
                Assert.Equal("app_owner", jo.Value<string>("permissions"));
            });
        }

        [Fact]
        public async Task Apps_UpdateUserConnection()
        {
            await Utility.AssertWebApi(c => c.Apps.UpdateUserConnection("U12345678", "connected"), "apps.user.connection.update", jo =>
            {
                Assert.Equal("U12345678", jo.Value<string>("user_id"));
                Assert.Equal("connected", jo.Value<string>("status"));
            });
        }

        [Fact]
        public async Task Team_ExternalTeams_List()
        {
            var response = await Utility.AssertWebApi(c => c.Team.ExternalTeams.List(new Slack.NetStandard.WebApi.Teams.ExternalTeamsListRequest
            {
                Limit = 5,
                SortField = "last_active_timestamp",
                ConnectionStatusFilter = Slack.NetStandard.WebApi.Teams.ExternalTeamConnectionStatus.Connected,
                SlackConnectPrefFilter = { "approved_orgs_only" }
            }), "team.externalTeams.list", "Web/ExternalTeamsList.json", jo =>
            {
                Assert.Equal(5, jo.Value<int>("limit"));
                Assert.Equal("CONNECTED", jo.Value<string>("connection_status_filter"));
                Assert.Equal("approved_orgs_only", jo.Value<JArray>("slack_connect_pref_filter")[0].Value<string>());
                Assert.Null(jo["workspace_filter"]);
            });
            Assert.Equal("Sandra Inc.", response.Organizations.Single().TeamName);
            Assert.Equal(1, response.Organizations.Single().Canvas.TotalCount);
            Assert.Equal("T123ABC999", response.ResponseMetadata.NextCursor);
        }

        [Fact]
        public async Task Team_ExternalTeams_Disconnect()
        {
            await Utility.AssertWebApi(c => c.Team.ExternalTeams.Disconnect("T726G27TT"), "team.externalTeams.disconnect", jo =>
            {
                Assert.Single(jo.Children());
                Assert.Equal("T726G27TT", jo.Value<string>("target_team"));
            });
        }

        [Fact]
        public async Task Users_LookupDiscoverableContact()
        {
            var response = await Utility.AssertWebApi(c => c.Users.LookupDiscoverableContact("scott@example.com"), "users.discoverableContacts.lookup", "Web/DiscoverableContact.json",
                jo => Assert.Equal("scott@example.com", jo.Value<string>("email")));
            Assert.True(response.IsDiscoverable);
        }

        // ---- OAuth, OpenID Connect and tooling

        [Fact]
        public async Task OAuth_V2_UserAccess()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.OAuth.V2.UserAccess(new Slack.NetStandard.WebApi.OAuth.OAuthTokenRequest
            {
                Code = "abc",
                CodeVerifier = "verifier",
                GrantType = Slack.NetStandard.WebApi.OAuth.OAuthGrantType.AuthorizationCode
            }), "oauth.v2.user.access", "Web/OAuthUserAccess.json", nvc =>
            {
                Assert.Equal("abc", nvc["code"]);
                Assert.Equal("verifier", nvc["code_verifier"]);
                Assert.Equal("authorization_code", nvc["grant_type"]);
                Assert.Null(nvc["client_secret"]);
            });
            Assert.Equal("user", response.TokenType);
            Assert.StartsWith("eyJ", response.IdToken);
            Assert.Equal("openid,email,profile", response.AuthedUser.Scope);
        }

        [Fact]
        public async Task OAuth_V2_Access_RefreshToken()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.OAuth.V2.Access(new Slack.NetStandard.WebApi.OAuth.OAuthTokenRequest
            {
                ClientId = "123.456",
                ClientSecret = "secret",
                GrantType = Slack.NetStandard.WebApi.OAuth.OAuthGrantType.RefreshToken,
                RefreshToken = "xoxe-1-abc"
            }), "oauth.v2.access", "AccessTokenInformation.json", nvc =>
            {
                Assert.Equal("123.456", nvc["client_id"]);
                Assert.Equal("refresh_token", nvc["grant_type"]);
                Assert.Equal("xoxe-1-abc", nvc["refresh_token"]);
            });
            Assert.True(response.OK);
        }

        [Fact]
        public void OAuth_SignInWithSlack_Response()
        {
            var info = Newtonsoft.Json.JsonConvert.DeserializeObject<Slack.NetStandard.Auth.AccessTokenInformation>(
                "{\"ok\":true,\"app_id\":\"A1\",\"authed_user\":{\"id\":\"U1\",\"scope\":\"identity.basic\",\"access_token\":\"xoxp-1\",\"token_type\":\"user\"},\"team\":{\"id\":\"T1\"},\"enterprise\":null,\"is_enterprise_install\":false}");
            Assert.Null(info.Enterprise);
            Assert.False(info.IsEnterpriseInstall);
            Assert.Equal("user", info.AuthedUser.TokenType);
            Assert.Null(info.OtherFields);
        }

        [Fact]
        public async Task OAuth_V2_Exchange()
        {
            await Utility.AssertEncodedWebApi(c => c.OAuth.V2.Exchange(new Slack.NetStandard.WebApi.OAuth.OAuthExchangeRequest
            {
                ClientId = "123.456",
                ClientSecret = "secret",
                Token = "xoxp-12345"
            }), "oauth.v2.exchange", "AccessTokenInformation.json", nvc =>
            {
                Assert.Equal("123.456", nvc["client_id"]);
                Assert.Equal("secret", nvc["client_secret"]);
                Assert.Equal("xoxp-12345", nvc["token"]);
            });
        }

        [Fact]
        public async Task OAuth_V2_ShortTokenRotation()
        {
            var begin = await Utility.AssertEncodedWebApi(c => c.OAuth.V2.BeginShortTokenRotation(new Slack.NetStandard.WebApi.OAuth.BeginShortTokenRotationRequest
            {
                ClientId = "123.456",
                ClientSecret = "secret",
                Token = "xoxp-old"
            }), "oauth.v2.beginShortTokenRotation", "Web/OAuthBeginShortTokenRotation.json", nvc => Assert.Equal("xoxp-old", nvc["token"]));
            Assert.StartsWith("xoxp-", begin.NewToken);

            var complete = await Utility.AssertEncodedWebApi(c => c.OAuth.V2.CompleteShortTokenRotation(new Slack.NetStandard.WebApi.OAuth.CompleteShortTokenRotationRequest
            {
                ClientId = "123.456",
                ClientSecret = "secret",
                Token = "xoxp-old",
                NewToken = begin.NewToken
            }), "oauth.v2.completeShortTokenRotation", "Web/OAuthCompleteShortTokenRotation.json", nvc =>
            {
                Assert.Equal("xoxp-old", nvc["token"]);
                Assert.Equal(begin.NewToken, nvc["new_token"]);
            });
            Assert.Equal(begin.NewToken, complete.Token);
        }

        [Fact]
        public async Task OpenIdConnect_Token()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.OpenIdConnect.Token(new Slack.NetStandard.WebApi.OAuth.OAuthTokenRequest
            {
                ClientId = "123.456",
                ClientSecret = "secret",
                Code = "code",
                RedirectUri = "http://example.com",
                GrantType = "authorization_code"
            }), "openid.connect.token", "Web/OpenIdConnectToken.json", nvc =>
            {
                Assert.Equal("code", nvc["code"]);
                Assert.Equal("http://example.com", nvc["redirect_uri"]);
            });
            Assert.Equal("Bearer", response.TokenType);
        }

        [Fact]
        public async Task OpenIdConnect_UserInfo()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.OpenIdConnect.UserInfo(), "openid.connect.userInfo", "Web/OpenIdConnectUserInfo.json", nvc => { });
            Assert.Equal("U0R7JM", response.Subject);
            Assert.Equal("U0R7JM", response.UserId);
            Assert.Equal("T0R7GR", response.TeamId);
            Assert.Equal("kraneflannel", response.TeamDomain);
            Assert.True(response.EmailVerified);
            Assert.True(response.TeamImageDefault);
        }

        [Fact]
        public async Task Tooling_Tokens_Rotate()
        {
            var response = await Utility.AssertEncodedWebApi(c => c.Tooling.Tokens.Rotate("xoxe-1-abcdefg"), "tooling.tokens.rotate", "Web/ToolingTokensRotate.json",
                nvc => Assert.Equal("xoxe-1-abcdefg", nvc["refresh_token"]));
            Assert.Equal("xoxe-1-example", response.RefreshToken);
            Assert.Equal(1633138860, response.ExpiresAt);
        }
    }
}
