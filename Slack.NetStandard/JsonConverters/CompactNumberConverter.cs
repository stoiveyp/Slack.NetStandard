using System;
using Newtonsoft.Json;

namespace Slack.NetStandard.JsonConverters
{
    /// <summary>Writes whole doubles as integers (10 instead of 10.0) and keeps decimals otherwise.</summary>
    public class CompactNumberConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(double);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var d = (double)value;
            if (Math.Abs(d) < 1e15 && d == Math.Floor(d))
            {
                writer.WriteValue((long)d);
            }
            else
            {
                writer.WriteValue(d);
            }
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            => Convert.ToDouble(reader.Value, System.Globalization.CultureInfo.InvariantCulture);
    }
}
