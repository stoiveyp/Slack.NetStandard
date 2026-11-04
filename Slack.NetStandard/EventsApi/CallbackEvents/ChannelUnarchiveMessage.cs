using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_unarchive".</summary>
    public class ChannelUnarchiveMessage : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_unarchive";
    }
}
