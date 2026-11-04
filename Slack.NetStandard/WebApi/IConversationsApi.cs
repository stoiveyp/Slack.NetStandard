using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Canvases;
using Slack.NetStandard.WebApi.Conversations;

namespace Slack.NetStandard.WebApi
{
    public interface IConversationsApi
    {
        Task<WebApiResponse> Archive(string channel);
        Task<CloseConversationResponse> Close(string channel);

        Task<ChannelResponse> Create(string name, bool isPrivate = false, string teamId = null);
        Task<ChannelResponse> Create(string name, string[] userIds, bool isPrivate = false, string teamId = null);

        Task<ConversationHistoryResponse> History(ConversationHistoryRequest request);

        Task<ChannelResponse> Info(string channel, bool? includeLocale, bool? include_num_members);

        Task<ChannelResponse> Invite(string channel, params string[] users);

        Task<ChannelResponse> Join(string channel);

        Task<WebApiResponse> Kick(string channel, string user);

        /// <summary>Sets the read cursor of a conversation to the message with the given timestamp (conversations.mark).</summary>
        Task<WebApiResponse> Mark(string channel, string ts);

        Task<WebApiResponse> Leave(string channel);

        Task<ChannelListResponse> List(ConversationListRequest request);

        Task<ConversationMembersResponse> Members(string channel);
        Task<ConversationMembersResponse> Members(string channel, string cursor);
        Task<ConversationMembersResponse> Members(string channel, int limit);

        Task<ConversationMembersResponse> Members(string channel, string cursor, int? limit);

        Task<ConversationOpenResponse> Open(ConversationOpenRequest request);

        Task<ChannelResponse> Rename(string channel, string name);
        Task<ConversationRepliesResponse> Replies(ConversationRepliesRequest request);
        Task<ConversationSetPurposeResponse> SetPurpose(string channel, string purpose);

        Task<ConversationSetTopicResponse> SetTopic(string channel, string topic);

        Task<WebApiResponse> Unarchive(string channel);

        Task<InviteSharedResponse> InviteShared(InviteSharedRequest request);
        Task<AcceptSharedInviteResponse> AcceptSharedInvite(AcceptSharedInviteRequest request);
        Task<WebApiResponse> ApproveSharedInvite(string inviteId, string teamId);
        Task<WebApiResponse> DeclineSharedInvite(string inviteId, string teamId);
        /// <summary>Upgrades or downgrades the external invite permissions of a channel for a team (conversations.externalInvitePermissions.set).</summary>
        Task<WebApiResponse> SetExternalInvitePermissions(string channel, string targetTeam, string action);

        IConversationsRequestSharedInviteApi RequestSharedInvite { get; }

        Task<WebApiResponse> DisconnectShared(string channelId, params string[] leavingTeamIds);

        Task<ListConnectInviteResponse> ListConnectInvites(int count);
        Task<ListConnectInviteResponse> ListConnectInvites(string cursorId = null, int? count = null);

        Task<ListConnectInviteResponse> ListConnectInvitesForTeam(string teamId, int count);
        Task<ListConnectInviteResponse> ListConnectInvitesForTeam(string teamId, string cursorId = null, int? count = null);
        Task<CanvasesCreateResponse> CreateCanvas(string channelId, CanvasContent content = null);
    }

    /// <summary>Requests to add external users to channels (scope conversations.connect:manage).</summary>
    public interface IConversationsRequestSharedInviteApi
    {
        Task<RequestSharedInviteResponse> Approve(RequestSharedInviteApproveRequest request);
        Task<RequestSharedInviteResponse> Approve(string inviteId);

        /// <param name="message">Explains why the invite was denied, sent to the requester. 560 characters at most.</param>
        Task<RequestSharedInviteResponse> Deny(string inviteId, string message = null);

        Task<RequestSharedInviteListResponse> List(RequestSharedInviteListRequest request = null);
    }
}
