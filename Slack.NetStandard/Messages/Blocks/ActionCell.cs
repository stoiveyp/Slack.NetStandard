using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Elements;

namespace Slack.NetStandard.Messages.Blocks
{
    /// <summary>A data_table cell holding a button, with an optional raw_text / raw_number fallback.</summary>
    public class ActionCell : ITableRowCell
    {
        public ActionCell() { }

        public ActionCell(Button element, ITableRowCell fallback = null)
        {
            Element = element;
            Fallback = fallback;
        }

        public Button Element { get; set; }

        public ITableRowCell Fallback { get; set; }

        public object GenerateCell()
        {
            var cell = new JObject(
                new JProperty("type", "action_cell"),
                new JProperty("element", JObject.FromObject(Element)));
            if (Fallback != null)
            {
                cell["fallback"] = JToken.FromObject(Fallback.GenerateCell());
            }
            return cell;
        }
    }
}
