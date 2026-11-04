using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Auth;
using Slack.NetStandard.WebApi.OAuth;

namespace Slack.NetStandard.WebApi
{
    internal class OAuthApi : IOAuthApi
    {
        public OAuthApi(IWebApiClient client)
        {
            V2 = new OAuthV2Api(client);
        }

        public IOAuthV2Api V2 { get; }
    }

    internal class OAuthV2Api : IOAuthV2Api
    {
        private readonly IWebApiClient _client;

        public OAuthV2Api(IWebApiClient client)
        {
            _client = client;
        }

        public Task<AccessTokenInformation> Access(OAuthTokenRequest request)
            => _client.MakeUrlEncodedCall<AccessTokenInformation>("oauth.v2.access", request);

        public Task<AccessTokenInformation> UserAccess(OAuthTokenRequest request)
            => _client.MakeUrlEncodedCall<AccessTokenInformation>("oauth.v2.user.access", request);

        public Task<AccessTokenInformation> Exchange(OAuthExchangeRequest request)
            => _client.MakeUrlEncodedCall<AccessTokenInformation>("oauth.v2.exchange", request);

        public Task<BeginShortTokenRotationResponse> BeginShortTokenRotation(BeginShortTokenRotationRequest request)
            => _client.MakeUrlEncodedCall<BeginShortTokenRotationResponse>("oauth.v2.beginShortTokenRotation", request);

        public Task<CompleteShortTokenRotationResponse> CompleteShortTokenRotation(CompleteShortTokenRotationRequest request)
            => _client.MakeUrlEncodedCall<CompleteShortTokenRotationResponse>("oauth.v2.completeShortTokenRotation", request);
    }

    internal class OpenIdConnectApi : IOpenIdConnectApi
    {
        private readonly IWebApiClient _client;

        public OpenIdConnectApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<OpenIdConnectTokenResponse> Token(OAuthTokenRequest request)
            => _client.MakeUrlEncodedCall<OpenIdConnectTokenResponse>("openid.connect.token", request);

        public Task<OpenIdConnectUserInfoResponse> UserInfo()
            => _client.MakeUrlEncodedCall<OpenIdConnectUserInfoResponse>("openid.connect.userInfo");
    }

    internal class ToolingApi : IToolingApi
    {
        public ToolingApi(IWebApiClient client)
        {
            Tokens = new ToolingTokensApi(client);
        }

        public IToolingTokensApi Tokens { get; }
    }

    internal class ToolingTokensApi : IToolingTokensApi
    {
        private readonly IWebApiClient _client;

        public ToolingTokensApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<RotateToolingTokenResponse> Rotate(string refreshToken)
            => _client.MakeUrlEncodedCall<RotateToolingTokenResponse>("tooling.tokens.rotate", new System.Collections.Generic.Dictionary<string, string> { { "refresh_token", refreshToken } });
    }
}
