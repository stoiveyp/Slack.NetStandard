using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_convert_to_public".</summary>
    public class ChannelConvertToPublic : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_convert_to_public";
    }
}
