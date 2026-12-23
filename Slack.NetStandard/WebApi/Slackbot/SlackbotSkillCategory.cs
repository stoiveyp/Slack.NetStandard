namespace Slack.NetStandard.WebApi.Slackbot
{
    /// <summary>Categories accepted for a Slackbot skill.</summary>
    public static class SlackbotSkillCategory
    {
        public const string Communication = "communication";
        public const string CustomerSupport = "customer_support";
        public const string DataAndAnalytics = "data_and_analytics";
        public const string Engineering = "engineering";
        public const string ProductManagement = "product_management";
        public const string Productivity = "productivity";
        public const string ProfessionalDevelopment = "professional_development";
        public const string ProjectManagement = "project_management";
        public const string Sales = "sales";
        public const string System = "system";
        public const string TeamManagement = "team_management";
        public const string Other = "other";
    }

    /// <summary>Values of the filter argument of slackbot.skills.list.</summary>
    public static class SlackbotSkillFilter
    {
        /// <summary>Skills enabled for the caller (default).</summary>
        public const string Library = "library";
        /// <summary>Skills created by the caller.</summary>
        public const string Owned = "owned";
        /// <summary>Official skills of the organization.</summary>
        public const string Catalog = "catalog";
    }
}
