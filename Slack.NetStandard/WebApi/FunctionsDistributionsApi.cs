using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Functions;

namespace Slack.NetStandard.WebApi;

internal class FunctionsDistributionsApi : IFunctionsDistributionsApi
{
    public FunctionsDistributionsApi(IWebApiClient client)
    {
        Permissions = new FunctionsDistributionsPermissionsApi(client);
    }

    public IFunctionsDistributionsPermissionsApi Permissions { get; }
}

internal class FunctionsDistributionsPermissionsApi : IFunctionsDistributionsPermissionsApi
{
    private readonly IWebApiClient _client;

    public FunctionsDistributionsPermissionsApi(IWebApiClient client)
    {
        _client = client;
    }

    public Task<FunctionDistributionResponse> Add(FunctionDistributionRequest request)
        => _client.MakeJsonCall<FunctionDistributionRequest, FunctionDistributionResponse>("functions.distributions.permissions.add", request);

    public Task<FunctionDistributionResponse> List(FunctionDistributionListRequest request)
        => _client.MakeJsonCall<FunctionDistributionListRequest, FunctionDistributionResponse>("functions.distributions.permissions.list", request);

    public Task<FunctionDistributionResponse> Remove(FunctionDistributionRequest request)
        => _client.MakeJsonCall<FunctionDistributionRequest, FunctionDistributionResponse>("functions.distributions.permissions.remove", request);

    public Task<FunctionDistributionResponse> Set(FunctionDistributionSetRequest request)
        => _client.MakeJsonCall<FunctionDistributionSetRequest, FunctionDistributionResponse>("functions.distributions.permissions.set", request);
}
