using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Slack.NetStandard.Messages;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.WebApi
{
    internal class BlocksApi : IBlocksApi
    {
        private readonly IWebApiClient _client;

        public BlocksApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<WebApiResponse> Validate(IEnumerable<IMessageBlock> blocks)
        {
            return Send("blocks", blocks);
        }

        public Task<WebApiResponse> Validate(Message message)
        {
            return Send("message", message);
        }

        public Task<WebApiResponse> Validate(Slack.NetStandard.Objects.View view)
        {
            return Send("view", view);
        }

        private Task<WebApiResponse> Send(string argument, object value)
        {
            // exactly one of blocks, message or view is accepted, as a JSON-encoded string
            return _client.MakeUrlEncodedCall("blocks.validate",
                new Dictionary<string, string> { { argument, JsonConvert.SerializeObject(value) } });
        }
    }
}
