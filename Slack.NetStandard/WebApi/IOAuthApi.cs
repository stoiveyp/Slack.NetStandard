using System.Threading.Tasks;
using Slack.NetStandard.Auth;
using Slack.NetStandard.WebApi.OAuth;

namespace Slack.NetStandard.WebApi
{
    /// <summary>OAuth methods. For building the authorization url and exchanging a code with Basic authentication see <see cref="OAuthV2Builder"/>.</summary>
    public interface IOAuthApi
    {
        IOAuthV2Api V2 { get; }
    }

    public interface IOAuthV2Api
    {
        /// <summary>Exchanges a code, a refresh token or an assertion for tokens (oauth.v2.access).</summary>
        Task<AccessTokenInformation> Access(OAuthTokenRequest request);

        /// <summary>Same as <see cref="Access"/> for Sign in with Slack user tokens; the response can contain an id_token (oauth.v2.user.access).</summary>
        Task<AccessTokenInformation> UserAccess(OAuthTokenRequest request);

        /// <summary>Migrates a legacy xoxb or xoxp token to token rotation (oauth.v2.exchange). The reference gives no sample response.</summary>
        Task<AccessTokenInformation> Exchange(OAuthExchangeRequest request);

        Task<BeginShortTokenRotationResponse> BeginShortTokenRotation(BeginShortTokenRotationRequest request);
        Task<CompleteShortTokenRotationResponse> CompleteShortTokenRotation(CompleteShortTokenRotationRequest request);
    }

    public interface IOpenIdConnectApi
    {
        Task<OpenIdConnectTokenResponse> Token(OAuthTokenRequest request);

        /// <summary>Claims of the user of the token (scope openid).</summary>
        Task<OpenIdConnectUserInfoResponse> UserInfo();
    }

    public interface IToolingApi
    {
        IToolingTokensApi Tokens { get; }
    }

    public interface IToolingTokensApi
    {
        /// <summary>Rotates an app configuration token with its xoxe refresh token.</summary>
        Task<RotateToolingTokenResponse> Rotate(string refreshToken);
    }
}
