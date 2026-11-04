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
    }
}
