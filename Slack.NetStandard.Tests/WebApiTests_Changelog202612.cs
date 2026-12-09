using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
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
    }
}
