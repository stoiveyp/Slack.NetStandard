using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_archive".</summary>
    public class ChannelArchiveMessage : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_archive";
    }
}
