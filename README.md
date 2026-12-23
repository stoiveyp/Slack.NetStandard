# Slack.NetStandard
[![Latest NuGet version](https://img.shields.io/nuget/v/Slack.NetStandard.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/Slack.NetStandard)

.NET Core NuGet package that helps with Slack interactions
Available at https://www.nuget.org/packages/Slack.NetStandard

## Create OAuth URL

```csharp
using Slack.NetStandard.Auth;

var builder = new OAuthV2Builder("clientId")
{
    State = "stateGoesHere", 
    BotScope = "channels:read"
};
var redirectUri = builder.BuildUri(); 
```

## Get OAuth Access Token from Code

```csharp
using Slack.NetStandard.Auth;

var token = await OAuthV2Builder.Exchange(code,clientId,clientSecret);
```


## Verify Incoming Request is from Slack

```csharp
using Slack.NetStandard;

var verifier = new RequestVerifier(signingSecret);
var verified = verifier.Verify(request.Headers[RequestVerifier.SignatureHeaderName], long.Parse(request.Headers[RequestVerifier.TimestampHeaderName]), request.Body);
```

## Receive/Respond to a slash command payload

```csharp
var command = new SlashCommand(payloadText);

var message = new InteractionMessage();
message.Blocks.Add(new Section{Text = new PlainText("Only title is required")});
message.Blocks.Add(new Divider());
message.Send(command.ResponseUrl);

await command.Respond(message);

// or - if it's not from a slash command, any response url can use
await command.Response(responseUrl);
```

## Building & sending a modal

```csharp
var view = new View
{
    Type = "modal",
    Title = "Create New Story",
    Close = "Cancel",
    Submit = "Submit",
    Blocks = new List<IMessageBlock>
    {
       new Section{Text = new PlainText("Only title is required")}
    }
};

var client = new SlackWebApiClient(accessToken);
var response = await client.View.Open(triggerId,view);
```

## Sending a new message to a channel

```csharp
var request = new PostMessageRequest {Channel = "C123456"};
request.Blocks.Add(new Section{Text = new PlainText("Hi There!")});

var client = new SlackWebApiClient("token");
await client.Chat.Post(request);
```

## Parse Events API Body

```csharp
using Slack.NetStandard.EventsApi;
using Slack.NetStandard.EventsApi.CallbackEvents;

var eventObject = JsonConvert.DeserializeObject<Event>(input.Body);

if (eventObject is EventCallback callback)
{
    switch(callback.Event)
    {
        case AppHomeOpened appHome:
            break;
        case GroupClose groupClose:
            break;

    }
}
```

## Parse incoming text for entities (channels, users, links etc.)
```csharp
var entities = TextParser.FindEntities("<@W123456|Steven>");
if(entities.First() is UserMention mention)
{
    var userId = mention.UserId //W123456
    var label = mention.Label //Steven
}
```

## Experimental blocks and properties

Some blocks and properties are accepted by Slack and produced by Block Kit Builder, but are missing from the public
[Block Kit reference](https://docs.slack.dev/reference/block-kit). They are available in this library but marked with
`[Experimental("SLACKEXP001")]`: using them raises the compiler diagnostic `SLACKEXP001` (C# 12 or later compilers),
because Slack may document them differently or change them.

| Item | Type |
| --- | --- |
| `condition` | `Condition`, `ConditionCase`, `ConditionRule`, `ConditionClients` |
| `fallback_canary` | `FallbackCanary` |
| `plan_id` on `plan` | `Plan.PlanId` |
| `image_width`, `image_height`, `image_bytes`, `fallback` on `image` | `Image.ImageWidth`, `ImageHeight`, `ImageBytes`, `Fallback` |
| `question` (documented ahead of release then withdrawn by Slack, currently rejected with `invalid_blocks`) | `Question`, `QuestionItem`, `QuestionOption`, `QuestionAnswer` |

To use them knowingly, suppress the diagnostic:

```csharp
#pragma warning disable SLACKEXP001
var block = new FallbackCanary(new Header("Fallback title"));
#pragma warning restore SLACKEXP001
```

or in the project file: `<NoWarn>$(NoWarn);SLACKEXP001</NoWarn>`.

Note that Block Kit validates blocks per surface: `alert` is only accepted in modals and `fallback_canary` is rejected in App home.

## Socket Mode - getting to your payload
```csharp
if(msg.Contains("envelope_id")) //If there's no envelope ID it's a Hello or Disconnect object
{
   var env = JsonConvert.DeserializeObject<Envelope>(msg);
   switch(env.Payload) {
     case SlashCommand command:
       //logic here
       break;
     case EventCallback evt: 
       //logic here
       break;
     case InteractionPayload payload:
       //logic here
       break;
   }
   var ack = new Acknowledge{EnvelopeId=env.EnvelopeId} //All messages must be acknowledged within a few seconds
   Send(ack);
}
```
For a .NET 3.1 client that helps with a lot of the Socket Mode plumbing, the SocketSample app is now available at [Slack.NetStandard.AsyncEnumerable](https://www.nuget.org/packages/Slack.NetStandard.AsyncEnumerable)
