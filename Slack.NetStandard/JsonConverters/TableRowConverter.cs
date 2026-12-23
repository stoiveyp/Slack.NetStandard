using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Blocks;
using System;

namespace Slack.NetStandard.JsonConverters
{
    internal class TableRowConverter : JsonConverter<TableRow>
    {
        public override TableRow ReadJson(JsonReader reader, Type objectType, TableRow existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var tableRow = new TableRow();
            reader.Read();
            while(reader.TokenType != JsonToken.EndArray)
            {
                if (reader.TokenType == JsonToken.Null)
                {
                    // Slack renvoie parfois une cellule null (ex. cellule vide d'un tableau collé) : on garde une
                    // cellule vide pour conserver l'alignement des colonnes au lieu de faire échouer toute la réponse.
                    tableRow.Cells.Add(new RawTextCell(string.Empty));
                    reader.Read();
                    continue;
                }

                var jObject = JObject.Load(reader);
                var type = jObject.Value<string>("type");
                switch (type)
                {
                    case "raw_number":
                    {
                        var valueToken = jObject["value"];
                        var text = jObject.Value<string>("text");
                        if (valueToken != null)
                        {
                            switch (valueToken.Type)
                            {
                            case JTokenType.Integer:
                            {
                                var intVal = valueToken.Value<int>();
                                if (text != null)
                                    tableRow.Cells.Add(new RawNumberCell(intVal, text));
                                else
                                    tableRow.Cells.Add(new RawNumberCell(intVal));
                                break;
                            }
                            case JTokenType.Float:
                            {
                                var decVal = valueToken.Value<decimal>();
                                if (text != null)
                                    tableRow.Cells.Add(new RawNumberCell(decVal, text));
                                else
                                    tableRow.Cells.Add(new RawNumberCell(decVal));
                                break;
                            }
                            default:
                            {
                                // value must be numeric; attempt a decimal conversion for other numeric-like tokens
                                var decVal = valueToken.Value<decimal>();
                                if (text != null) tableRow.Cells.Add(new RawNumberCell(decVal, text));
                                else tableRow.Cells.Add(new RawNumberCell(decVal));
                                break;
                            }
                            }
                        }

                        break;
                    }
                    case "raw_text":
                    {
                        tableRow.Cells.Add(new RawTextCell(jObject.Value<string>("text")));
                        break;
                    }
                    case "action_cell":
                    {
                        var cell = new ActionCell
                        {
                            Element = jObject["element"]?.ToObject<Slack.NetStandard.Messages.Elements.Button>(serializer)
                        };
                        if (jObject["fallback"] is JObject fallback)
                        {
                            cell.Fallback = ParseFallback(fallback);
                        }
                        tableRow.Cells.Add(cell);
                        break;
                    }
                    case "rich_text":
                    {
                        var richItem = new RichText();
                        serializer.Populate(jObject.CreateReader(), richItem);
                        tableRow.Cells.Add(new RichTextCell(richItem));
                        break;
                    }
                }

                reader.Read();
            }

            return tableRow;
        }

        private static ITableRowCell ParseFallback(JObject fallback)
        {
            switch (fallback.Value<string>("type"))
            {
                case "raw_text":
                    return new RawTextCell(fallback.Value<string>("text"));
                case "raw_number":
                {
                    var text = fallback.Value<string>("text");
                    var value = fallback["value"];
                    if (value == null) return null;
                    if (value.Type == JTokenType.Integer)
                    {
                        return text != null ? new RawNumberCell(value.Value<int>(), text) : new RawNumberCell(value.Value<int>());
                    }
                    return text != null ? new RawNumberCell(value.Value<decimal>(), text) : new RawNumberCell(value.Value<decimal>());
                }
                default:
                    return null;
            }
        }

        public override void WriteJson(JsonWriter writer, TableRow value, JsonSerializer serializer)
        {
            writer.WriteStartArray();

            foreach(var item in value.Cells)
            {
                serializer.Serialize(writer, item.GenerateCell());
            }

            writer.WriteEndArray();
        }
    }
}
