using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements
{
    public class Checkboxes:IMessageElement
    {
        public Checkboxes(){}

        public Checkboxes(string actionId, params Option[] options)
        {
            ActionId = actionId;
            Options = options.ToList();
        }

        public string Type => nameof(Checkboxes).ToLower();

        [JsonProperty("action_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ActionId { get; set; }

        [JsonProperty("options", NullValueHandling = NullValueHandling.Ignore)]
        public IList<Option> Options { get; set; } = new List<Option>();

        [JsonProperty("initial_options", NullValueHandling = NullValueHandling.Ignore)]
        public IList<IOption> InitialOptions { get; set; } = new List<IOption>();

        [JsonProperty("confirm", NullValueHandling = NullValueHandling.Ignore)]
        public Confirmation Confirm { get; set; }

        [JsonProperty("focus_on_load", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FocusOnLoad { get; set; }

        [JsonProperty("visible_to_user_ids", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string> VisibleToUserIds { get; set; } = new List<string>();

        public bool ShouldSerializeVisibleToUserIds() => VisibleToUserIds?.Any() ?? false;

        public bool ShouldSerializeOptions() => Options.Any();
        public bool ShouldSerializeInitialOptions() => InitialOptions.Any();
    }
}
