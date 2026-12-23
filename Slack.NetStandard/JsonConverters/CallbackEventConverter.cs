using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.EventsApi.CallbackEvents;

namespace Slack.NetStandard.JsonConverters
{
    public class CallbackEventConverter : JsonConverter<ICallbackEvent>
    {
        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, ICallbackEvent value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override ICallbackEvent ReadJson(JsonReader reader, Type objectType, ICallbackEvent existingValue, bool hasExistingValue,
            JsonSerializer serializer)
        {
            if (objectType != typeof(ICallbackEvent) && objectType != typeof(CallbackEvent) && objectType != typeof(IMessageCallbackEvent))
            {
                var known = Activator.CreateInstance(objectType);
                serializer.Populate(reader, known);
                return known as CallbackEvent;
            }
            var jObject = JObject.Load(reader);

            var target = GetEventType(jObject.Value<string>("type"),jObject);

            serializer.Populate(jObject.CreateReader(), target);

            return target;
        }

        internal static ICallbackEvent GetEventType(string type, JObject container)
        {
            return type switch
            {
                AppContextChanged.EventType => new AppContextChanged(),
                AppDeleted.EventType => new AppDeleted(),
                AppInstalled.EventType => new AppInstalled(),
                AppUninstalledTeam.EventType => new AppUninstalledTeam(),
                EntityCommentsRequested.EventType => new EntityCommentsRequested(),
                ManagedAppDeleted.EventType => new ManagedAppDeleted(),
                SharedChannelInviteRequested.EventType => new SharedChannelInviteRequested(),
                UserConnection.EventType => new UserConnection(),
                UserConnectionStatusRequested.EventType => new UserConnectionStatusRequested(),
                UserGuestStatusChanged.EventType => new UserGuestStatusChanged(),
                AppHomeOpened.EventType => new AppHomeOpened(),
                AppMention.EventType => new AppMention(),
                AppRequested.EventType => new AppRequested(),
                AppUninstalled.EventType => new AppUninstalled(),
                CallRejected.EventType => new CallRejected(),
                ChannelArchive.EventType => new ChannelArchive(),
                ChannelCreated.EventType => new ChannelCreated(),
                ChannelDeleted.EventType => new ChannelDeleted(),
                ChannelIdChanged.EventType => new ChannelIdChanged(),
                ChannelHistoryChanged.EventType => new ChannelHistoryChanged(),
                ChannelLeft.EventType => new ChannelLeft(),
                ChannelRename.EventType => new ChannelRename(),
                ChannelShared.EventType => new ChannelShared(),
                ChannelUnarchive.EventType => new ChannelUnarchive(),
                ChannelUnshared.EventType => new ChannelUnshared(),
                DndUpdated.EventType => new DndUpdated(),
                DndUpdatedUser.EventType => new DndUpdatedUser(),
                EmailDomainChanged.EventType => new EmailDomainChanged(),
                EmojiChanged.EventType => new EmojiChanged(),
                EntityDetailsRequested.EventType => new EntityDetailsRequested(),
                FileChange.EventType => new FileChange(),
                FileCreated.EventType => new FileCreated(),
                FileDeleted.EventType => new FileDeleted(),
                FilePublic.EventType => new FilePublic(),
                FileShared.EventType => new FileShared(),
                FileUnshared.EventType => new FileUnshared(),
                GridMigrationFinished.EventType => new GridMigrationFinished(),
                GridMigrationStarted.EventType => new GridMigrationStarted(),
                GroupArchive.EventType => new GroupArchive(),
                GroupClose.EventType => new GroupClose(),
                GroupDeleted.EventType => new GroupDeleted(),
                GroupHistoryChanged.EventType => new GroupHistoryChanged(),
                GroupLeft.EventType => new GroupLeft(),
                GroupOpen.EventType => new GroupOpen(),
                GroupRename.EventType => new GroupRename(),
                GroupUnarchive.EventType => new GroupUnarchive(),
                ImClose.EventType => new ImClose(),
                ImCreated.EventType => new ImCreated(),
                ImHistoryChanged.EventType => new ImHistoryChanged(),
                ImOpen.EventType => new ImOpen(),
                InviteRequested.EventType => new InviteRequested(),
                LinkShared.EventType => new LinkShared(),
                MemberJoinedChannel.EventType => new MemberJoinedChannel(),
                MemberLeftChannel.EventType => new MemberLeftChannel(),
                MessageCallbackEvent.EventType => MessageSubtype(container.Value<string>("subtype")),
                PinAdded.EventType => new PinAdded(),
                PinRemoved.EventType => new PinRemoved(),
                ReactionAdded.EventType => new ReactionAdded(),
                ReactionRemoved.EventType => new ReactionRemoved(),
                StarAdded.EventType => new StarAdded(),
                StarRemoved.EventType => new StarRemoved(),
                SubteamCreated.EventType => new SubteamCreated(),
                SubteamMembersChanged.EventType => new SubteamMembersChanged(),
                SubteamSelfAdded.EventType => new SubteamSelfAdded(),
                SubteamSelfRemoved.EventType => new SubteamSelfRemoved(),
                SubteamUpdated.EventType => new SubteamUpdated(),
                TeamAccessGranted.EventType => new TeamAccessGranted(),
                TeamAccessRevoked.EventType => new TeamAccessRevoked(),
                TeamDomainChange.EventType => new TeamDomainChange(),
                TeamJoin.EventType => new TeamJoin(),
                TeamRename.EventType => new TeamRename(),
                TokensRevoked.EventType => new TokensRevoked(),
                UserChange.EventType => new UserChange(),
                SharedChannelInviteReceived.EventType => new SharedChannelInviteReceived(),
                SharedChannelInviteAccepted.EventType => new SharedChannelInviteAccepted(),
                SharedChannelInviteApproved.EventType => new SharedChannelInviteApproved(),
                SharedChannelInviteDeclined.EventType => new SharedChannelInviteDeclined(),
                MessageMetadataPosted.EventType => new MessageMetadataPosted(),
                MessageMetadataUpdated.EventType => new MessageMetadataUpdated(),
                MessageMetadataDeleted.EventType => new MessageMetadataDeleted(),
                UserHuddleChanged.EventType => new UserHuddleChanged(),
                UserStatusChanged.EventType => new UserStatusChanged(),
                UserProfileChanged.EventType => new UserProfileChanged(),
                FunctionExecuted.EventType => new FunctionExecuted(),
#pragma warning disable CS0618 // assistant_thread_started is kept for apps still on assistant_view
                AssistantThreadStarted.EventType => new AssistantThreadStarted(),
#pragma warning restore CS0618
                AssistantThreadContextChanged.EventType => new AssistantThreadContextChanged(),
                AgentSessionStopped.EventType => new AgentSessionStopped(),
                AgentSessionTitleChanged.EventType => new AgentSessionTitleChanged(),
                _ => new CallbackEvent()
            };
        }

        private static IMessageCallbackEvent MessageSubtype(string subType)
        {
            return subType switch
            {
                ThreadBroadcast.MessageSubType => new ThreadBroadcast(),
                MessageReplied.MessageSubType => new MessageReplied(),
                MessageDeleted.MessageSubType => new MessageDeleted(),
                MessageChanged.MessageSubType => new MessageChanged(),
                MeMessage.MessageSubType => new MeMessage(),
                EkmAccessDenied.MessageSubType => new EkmAccessDenied(),
                BotMessage.MessageSubType => new BotMessage(),
                ChannelJoin.MessageSubType => new ChannelJoin(),
                ChannelLeave.MessageSubType => new ChannelLeave(),
                ChannelTopic.MessageSubType => new ChannelTopic(),
                ChannelPurpose.MessageSubType => new ChannelPurpose(),
                ChannelName.MessageSubType => new ChannelName(),
                ChannelArchiveMessage.MessageSubType => new ChannelArchiveMessage(),
                ChannelUnarchiveMessage.MessageSubType => new ChannelUnarchiveMessage(),
                ChannelConvertToPrivate.MessageSubType => new ChannelConvertToPrivate(),
                ChannelConvertToPublic.MessageSubType => new ChannelConvertToPublic(),
                ReminderAdd.MessageSubType => new ReminderAdd(),
                PinnedItemMessage.MessageSubType => new PinnedItemMessage(),
                UnpinnedItemMessage.MessageSubType => new UnpinnedItemMessage(),
                _ => (IMessageCallbackEvent)new MessageCallbackEvent()
            };
        }
    }
}
