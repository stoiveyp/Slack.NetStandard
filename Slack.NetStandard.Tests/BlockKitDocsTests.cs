using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Messages.Elements;
using Slack.NetStandard.Messages.Elements.RichText;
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
        public void AlertSuccess()
        {
            var alert = Utility.AssertSubType<IMessageBlock, Alert>("BlockKit/Alert_Success.json");
            Assert.Equal(AlertLevel.Success, alert.Level);
        }
    }
}
