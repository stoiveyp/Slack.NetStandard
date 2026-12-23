using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "reminder_add".</summary>
    public class ReminderAdd : MessageCallbackEvent
    {
        public const string MessageSubType = "reminder_add";
    }
}
