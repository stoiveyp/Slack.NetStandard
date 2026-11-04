using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Messages.Elements;
using Slack.NetStandard.Messages.Elements.RichText;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Slack.NetStandard.Tests
{
    /// <summary>Tests for elements and properties added to match the Slack Block Kit reference.</summary>
    public class BlockKitDocsTests
    {
        [Fact]
        public void ActionsNewProperties()
        {
            var actions = Utility.AssertSubType<IMessageBlock, Actions>("BlockKit/Actions_NewProperties.json");
            var button = Assert.IsType<Button>(actions.Elements[0]);
            Assert.Equal("Summarize this thread", button.AgentPrompt);
            Assert.Equal(ConfirmationStyle.Danger, button.Confirm.Style);
            Assert.Equal("Europe/Paris", Assert.IsType<TimePicker>(actions.Elements[2]).Timezone);
        }

        [Fact]
        public void RichTextInputLines()
        {
            var input = Utility.AssertSubType<IMessageBlock, Input>("BlockKit/Input_RichTextLines.json");
            var element = Assert.IsType<RichTextInput>(input.Element);
            Assert.Equal(3, element.MinLines);
            Assert.Equal(20, element.MaxLines);
        }

        [Fact]
        public void ContainerRichTextTitle()
        {
            var container = Utility.AssertSubType<IMessageBlock, Container>("BlockKit/Container_RichTextTitle.json");
            Assert.NotNull(container.RichTextTitle);
            Assert.True(container.HasHeaderDivider);
        }

        [Fact]
        public void TaskCardHideTitle()
        {
            var card = Utility.AssertSubType<IMessageBlock, TaskCard>("BlockKit/TaskCard_HideTitle.json");
            Assert.True(card.HideTitle);
        }

        [Fact]
        public void DecimalChartValues()
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(new DataPoint { Value = -1.5 });
            Assert.Contains("-1.5", json);
        }

        [Fact]
        public void RichTextNewElements()
        {
            var richText = Utility.AssertSubType<IMessageBlock, Slack.NetStandard.Messages.Blocks.RichText>("BlockKit/RichText_NewElements.json");
            var section = Assert.IsType<SectionElement>(richText.Elements[0]);
            Assert.IsType<TagElement>(section.Elements[0]);
            Assert.Equal(CitationDetails.File, Assert.IsType<CitationElement>(section.Elements[1]).Details.CitationType);
            Assert.IsType<FileElement>(section.Elements[11]);
            var unknown = Assert.IsType<UnknownRichTextElement>(section.Elements[^1]);
            Assert.Equal("some_future_element", unknown.Type);
        }

        [Fact]
        public void LayoutBlock()
        {
            var layout = Utility.AssertSubType<IMessageBlock, Layout>("BlockKit/Layout.json");
            Assert.Equal(LayoutGridLines.Rows, layout.GridLines);
            Assert.Equal(LayoutItemWidth.Wide, layout.Rows[0].Items[0].Width);
            Assert.IsType<Section>(layout.Rows[0].Items[0].Block);
        }

        [Fact]
        public void DataTableActionCell()
        {
            var table = Utility.AssertSubType<IMessageBlock, DataTable>("BlockKit/DataTable_ActionCell.json");
            var cell = Assert.IsType<ActionCell>(table.Rows[1].Cells[1]);
            Assert.Equal("open_1", cell.Element.ActionId);
            Assert.IsType<RawTextCell>(cell.Fallback);
        }

        [Fact]
        public void CardSlackIcon()
        {
            var card = Utility.AssertSubType<IMessageBlock, Card>("BlockKit/Card_SlackIcon.json");
            Assert.Equal(SlackIconName.Bookmark, card.SlackIcon.IconName);
        }

        [Fact]
        public void BuilderPlan()
        {
            var plan = Utility.AssertSubType<IMessageBlock, Plan>("BlockKit/Builder_Plan.json", "type");
            Assert.Equal("plan_1", plan.PlanId);
        }

        [Fact]
        public void BuilderContainerImage()
        {
            var container = Utility.AssertSubType<IMessageBlock, Container>("BlockKit/Builder_ContainerImage.json");
            var image = Assert.IsType<Slack.NetStandard.Messages.Blocks.Image>(container.ChildBlocks[0]);
            Assert.Equal(400, image.ImageWidth);
            Assert.Equal("A sample landscape image", image.Fallback);
        }

        [Fact]
        public void BuilderFallbackCanary()
        {
            var canary = Utility.AssertSubType<IMessageBlock, FallbackCanary>("BlockKit/Builder_FallbackCanary.json");
            Assert.Equal(3, canary.Fallback.Count);
        }

        [Fact]
        public void AlertSuccess()
        {
            var alert = Utility.AssertSubType<IMessageBlock, Alert>("BlockKit/Alert_Success.json");
            Assert.Equal(AlertLevel.Success, alert.Level);
        }

        [Fact]
        public void ConditionBlock()
        {
            var condition = Utility.AssertSubType<IMessageBlock, Condition>("BlockKit/Condition.json");
            Assert.Equal(3, condition.Cases.Count);
            var rule = condition.Cases[1].Conditions[0];
            Assert.Equal(ConditionRule.ClientType, rule.Type);
            Assert.Equal("=", rule.Op);
            Assert.Equal(ConditionClients.Ios, rule.Value);
            Assert.IsType<Section>(condition.Cases[2].Blocks[0]);
            Assert.IsType<Section>(Assert.Single(condition.Default));
        }

        [Fact]
        public void InteractionFunctionData()
        {
            var payload = Utility.AssertSubType<Slack.NetStandard.Interaction.InteractionPayload, Slack.NetStandard.Interaction.BlockActionsPayload>("BlockKit/Interaction_FunctionData.json");
            Assert.Equal("xwfp-000000-redacted", payload.BotAccessToken);
            Assert.Equal("Fx0123ABC", payload.FunctionData.Value<string>("execution_id"));
            Assert.Equal("1234.5678.abcdef", payload.Interactivity.Value<string>("interactivity_pointer"));
            Assert.Null(payload.OtherFields);
        }
    }
}
