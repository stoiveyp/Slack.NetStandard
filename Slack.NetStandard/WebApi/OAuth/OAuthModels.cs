using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.OAuth
{
    /// <summary>
    /// Arguments of oauth.v2.access, oauth.v2.user.access and openid.connect.token. All of them are optional;
    /// Slack recommends sending the client id and secret with HTTP Basic authentication rather than as parameters.
    /// </summary>
    public class OAuthTokenRequest
    {
        [JsonProperty("client_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientId { get; set; }

        [JsonProperty("client_secret", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientSecret { get; set; }

        /// <summary>Temporary code returned to the OAuth callback.</summary>
        [JsonProperty("code", NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }

        /// <summary>PKCE verifier used to generate the code challenge (RFC 7636).</summary>
        [JsonProperty("code_verifier", NullValueHandling = NullValueHandling.Ignore)]
        public string CodeVerifier { get; set; }

        /// <summary>Must match the redirect uri of the authorization step, if one was sent.</summary>
        [JsonProperty("redirect_uri", NullValueHandling = NullValueHandling.Ignore)]
        public string RedirectUri { get; set; }

        /// <summary>For example "authorization_code" or "refresh_token".</summary>
        [JsonProperty("grant_type", NullValueHandling = NullValueHandling.Ignore)]
        public string GrantType { get; set; }

        [JsonProperty("refresh_token", NullValueHandling = NullValueHandling.Ignore)]
        public string RefreshToken { get; set; }

        /// <summary>Identity assertion JWT used as the authorization grant (oauth.v2.access and oauth.v2.user.access only).</summary>
        [JsonProperty("assertion", NullValueHandling = NullValueHandling.Ignore)]
        public string Assertion { get; set; }
    }

    public static class OAuthGrantType
    {
        public const string AuthorizationCode = "authorization_code";
        public const string RefreshToken = "refresh_token";
    }

    /// <summary>Migrates a legacy token to token rotation (oauth.v2.exchange).</summary>
    public class OAuthExchangeRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        /// <summary>The legacy xoxb or xoxp token being migrated.</summary>
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    /// <summary>Starts the rotation of a short xoxp token (oauth.v2.beginShortTokenRotation).</summary>
    public class BeginShortTokenRotationRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        /// <summary>The xoxp token to rotate.</summary>
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    public class BeginShortTokenRotationResponse : WebApiResponse
    {
        /// <summary>Not active until <c>CompleteShortTokenRotation</c> is called, within 10 minutes.</summary>
        [JsonProperty("new_token", NullValueHandling = NullValueHandling.Ignore)]
        public string NewToken { get; set; }
    }

    public class CompleteShortTokenRotationRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        /// <summary>The original token being rotated; it also authenticates the request.</summary>
        [JsonProperty("token")]
        public string Token { get; set; }

        /// <summary>The token returned by <c>BeginShortTokenRotation</c>.</summary>
        [JsonProperty("new_token")]
        public string NewToken { get; set; }
    }

    public class CompleteShortTokenRotationResponse : WebApiResponse
    {
        [JsonProperty("token", NullValueHandling = NullValueHandling.Ignore)]
        public string Token { get; set; }
    }

    public class OpenIdConnectTokenResponse : WebApiResponse
    {
        [JsonProperty("access_token", NullValueHandling = NullValueHandling.Ignore)]
        public string AccessToken { get; set; }

        [JsonProperty("token_type", NullValueHandling = NullValueHandling.Ignore)]
        public string TokenType { get; set; }

        [JsonProperty("id_token", NullValueHandling = NullValueHandling.Ignore)]
        public string IdToken { get; set; }

        /// <summary>Present when the grant is a refresh token and rotation is enabled.</summary>
        [JsonProperty("refresh_token", NullValueHandling = NullValueHandling.Ignore)]
        public string RefreshToken { get; set; }

        [JsonProperty("expires_in", NullValueHandling = NullValueHandling.Ignore)]
        public long? ExpiresIn { get; set; }
    }

    /// <summary>Claims returned by openid.connect.userInfo (user token with the openid scope).</summary>
    public class OpenIdConnectUserInfoResponse : WebApiResponse
    {
        /// <summary>User id.</summary>
        [JsonProperty("sub", NullValueHandling = NullValueHandling.Ignore)]
        public string Subject { get; set; }

        [JsonProperty("https://slack.com/user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("https://slack.com/team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("email_verified", NullValueHandling = NullValueHandling.Ignore)]
        public bool? EmailVerified { get; set; }

        /// <summary>Epoch seconds.</summary>
        [JsonProperty("date_email_verified", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateEmailVerified { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("picture", NullValueHandling = NullValueHandling.Ignore)]
        public string Picture { get; set; }

        [JsonProperty("given_name", NullValueHandling = NullValueHandling.Ignore)]
        public string GivenName { get; set; }

        [JsonProperty("family_name", NullValueHandling = NullValueHandling.Ignore)]
        public string FamilyName { get; set; }

        [JsonProperty("locale", NullValueHandling = NullValueHandling.Ignore)]
        public string Locale { get; set; }

        [JsonProperty("https://slack.com/team_name", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamName { get; set; }

        [JsonProperty("https://slack.com/team_domain", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamDomain { get; set; }

        [JsonProperty("https://slack.com/user_image_24", NullValueHandling = NullValueHandling.Ignore)]
        public string UserImage24 { get; set; }

        [JsonProperty("https://slack.com/user_image_32", NullValueHandling = NullValueHandling.Ignore)]
        public string UserImage32 { get; set; }

        [JsonProperty("https://slack.com/user_image_48", NullValueHandling = NullValueHandling.Ignore)]
        public string UserImage48 { get; set; }

        [JsonProperty("https://slack.com/user_image_72", NullValueHandling = NullValueHandling.Ignore)]
        public string UserImage72 { get; set; }

        [JsonProperty("https://slack.com/user_image_192", NullValueHandling = NullValueHandling.Ignore)]
        public string UserImage192 { get; set; }

        [JsonProperty("https://slack.com/user_image_512", NullValueHandling = NullValueHandling.Ignore)]
        public string UserImage512 { get; set; }

        [JsonProperty("https://slack.com/team_image_34", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage34 { get; set; }

        [JsonProperty("https://slack.com/team_image_44", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage44 { get; set; }

        [JsonProperty("https://slack.com/team_image_68", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage68 { get; set; }

        [JsonProperty("https://slack.com/team_image_88", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage88 { get; set; }

        [JsonProperty("https://slack.com/team_image_102", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage102 { get; set; }

        [JsonProperty("https://slack.com/team_image_132", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage132 { get; set; }

        [JsonProperty("https://slack.com/team_image_230", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamImage230 { get; set; }

        /// <summary>True when the workspace icon is the default one.</summary>
        [JsonProperty("https://slack.com/team_image_default", NullValueHandling = NullValueHandling.Ignore)]
        public bool? TeamImageDefault { get; set; }
    }

    /// <summary>New app configuration token (tooling.tokens.rotate, App Manifest API).</summary>
    public class RotateToolingTokenResponse : WebApiResponse
    {
        [JsonProperty("token", NullValueHandling = NullValueHandling.Ignore)]
        public string Token { get; set; }

        /// <summary>Refresh token to use for the next rotation.</summary>
        [JsonProperty("refresh_token", NullValueHandling = NullValueHandling.Ignore)]
        public string RefreshToken { get; set; }

        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        /// <summary>Issued at, epoch seconds.</summary>
        [JsonProperty("iat", NullValueHandling = NullValueHandling.Ignore)]
        public long? IssuedAt { get; set; }

        /// <summary>Expiration, epoch seconds.</summary>
        [JsonProperty("exp", NullValueHandling = NullValueHandling.Ignore)]
        public long? ExpiresAt { get; set; }
    }
}
