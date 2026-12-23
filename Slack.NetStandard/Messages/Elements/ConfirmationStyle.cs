using System.Runtime.Serialization;

namespace Slack.NetStandard.Messages.Elements
{
    public enum ConfirmationStyle
    {
        [EnumMember(Value = "primary")]
        Primary,
        [EnumMember(Value = "danger")]
        Danger
    }
}
