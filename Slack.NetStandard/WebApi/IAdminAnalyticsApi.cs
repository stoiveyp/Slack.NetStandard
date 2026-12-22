using System;
using System.Net.Http;
using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Admin;

namespace Slack.NetStandard.WebApi
{
    public interface IAdminAnalyticsApi
    {
        Task<HttpResponseMessage> GetFile(string type, DateTime? date = null);
        Task<HttpResponseMessage> GetFile(bool metadataOnly);

        /// <summary>Activity of each channel for one day (admin.analytics.channels.activity).</summary>
        Task<ChannelsActivityResponse> GetChannelsActivity(ChannelsActivityRequest request = null);

        /// <summary>Name, topic, sharing and member counts of each channel (admin.analytics.channels.metadata).</summary>
        Task<ChannelsMetadataResponse> GetChannelsMetadata(ChannelsMetadataRequest request = null);
    }
}