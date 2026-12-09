using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.WebApi.Apps;
using Slack.NetStandard.WebApi.Apps.Manifest;
using Slack.NetStandard.WebApi.Bookmarks;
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
    }
}
