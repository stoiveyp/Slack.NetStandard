namespace Slack.NetStandard.Messages.Blocks
{
    /// <summary>
    /// Diagnostic id raised by the compiler when using blocks or properties that work in Slack
    /// (they are produced by Block Kit Builder) but are missing from the public Block Kit reference.
    /// Their shape may change if Slack documents them differently.
    /// Suppress with <c>#pragma warning disable SLACKEXP001</c> or <c>&lt;NoWarn&gt;SLACKEXP001&lt;/NoWarn&gt;</c>.
    /// </summary>
    internal static class ExperimentalFeatures
    {
        public const string DiagnosticId = "SLACKEXP001";
    }
}
