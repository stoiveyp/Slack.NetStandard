using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Slack.NetStandard.Messages.Blocks
{
    /// <summary>Arranges other blocks into a grid of rows and side-by-side items.</summary>
    public class Layout : IMessageBlock
    {
        public const string MessageBlockType = "layout";
        [JsonProperty("type")] public string Type => MessageBlockType;

        public Layout() { }

        public Layout(string label, params LayoutRow[] rows)
        {
            Label = label;
            Rows = rows.ToList();
        }

        [JsonProperty("block_id", NullValueHandling = NullValueHandling.Ignore)]
        public string BlockId { get; set; }

        /// <summary>Descriptive text, maximum 150 characters.</summary>
        [JsonProperty("label")]
        public string Label { get; set; }

        /// <summary>1 to 5 rows.</summary>
        [JsonProperty("rows")]
        public IList<LayoutRow> Rows { get; set; } = new List<LayoutRow>();

        public bool ShouldSerializeRows() => true;

        [JsonProperty("is_label_visible", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsLabelVisible { get; set; }

        [JsonProperty("grid_lines", NullValueHandling = NullValueHandling.Ignore)]
        public LayoutGridLines? GridLines { get; set; }

        /// <summary>Stable top-level blocks shown by clients that do not support layout blocks.</summary>
        [JsonProperty("fallback", NullValueHandling = NullValueHandling.Ignore)]
        public IList<IMessageBlock> Fallback { get; set; } = new List<IMessageBlock>();

        public bool ShouldSerializeFallback() => Fallback?.Any() ?? false;
    }

    public class LayoutRow
    {
        public LayoutRow() { }

        public LayoutRow(params LayoutItem[] items)
        {
            Items = items.ToList();
        }

        /// <summary>1 to 3 items, rendered horizontally.</summary>
        [JsonProperty("items")]
        public IList<LayoutItem> Items { get; set; } = new List<LayoutItem>();

        public bool ShouldSerializeItems() => true;
    }

    public class LayoutItem
    {
        public LayoutItem() { }

        public LayoutItem(IMessageBlock block)
        {
            Block = block;
        }

        [JsonProperty("block")]
        public IMessageBlock Block { get; set; }

        [JsonProperty("width", NullValueHandling = NullValueHandling.Ignore)]
        public LayoutItemWidth? Width { get; set; }

        [JsonProperty("horizontal_alignment", NullValueHandling = NullValueHandling.Ignore)]
        public LayoutHorizontalAlignment? HorizontalAlignment { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum LayoutGridLines
    {
        [EnumMember(Value = "none")] None,
        [EnumMember(Value = "rows")] Rows,
        [EnumMember(Value = "outer")] Outer
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum LayoutItemWidth
    {
        [EnumMember(Value = "narrow")] Narrow,
        [EnumMember(Value = "standard")] Standard,
        [EnumMember(Value = "wide")] Wide
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum LayoutHorizontalAlignment
    {
        [EnumMember(Value = "start")] Start,
        [EnumMember(Value = "center")] Center,
        [EnumMember(Value = "end")] End
    }
}
