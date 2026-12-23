using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_leave".</summary>
    public class ChannelLeave : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_leave";
    }
}
