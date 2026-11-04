using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Functions;

namespace Slack.NetStandard.WebApi;

public interface IFunctionsDistributionsApi
{
    /// <summary>Who can use a custom function. Requires a configuration token (app_configurations scopes).</summary>
    IFunctionsDistributionsPermissionsApi Permissions { get; }
}

public interface IFunctionsDistributionsPermissionsApi
{
    /// <summary>Grants users access to a function whose permission type is named_entities.</summary>
    Task<FunctionDistributionResponse> Add(FunctionDistributionRequest request);

    Task<FunctionDistributionResponse> List(FunctionDistributionListRequest request);

    Task<FunctionDistributionResponse> Remove(FunctionDistributionRequest request);

    Task<FunctionDistributionResponse> Set(FunctionDistributionSetRequest request);
}
