using System.Collections.Generic;
using System.Threading.Tasks;
using Slack.NetStandard.Messages;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.WebApi
{
    public interface IBlocksApi
    {
        /// <summary>Validates an array of blocks. Errors are returned in <see cref="WebApiResponseBase.Errors"/>.</summary>
        Task<WebApiResponse> Validate(IEnumerable<IMessageBlock> blocks);

        /// <summary>Validates a message payload.</summary>
        Task<WebApiResponse> Validate(Message message);

        /// <summary>Validates a view payload.</summary>
        Task<WebApiResponse> Validate(Slack.NetStandard.Objects.View view);
    }
}
