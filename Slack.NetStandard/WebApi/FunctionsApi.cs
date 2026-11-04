using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.WebApi.Functions;

namespace Slack.NetStandard.WebApi;

internal class FunctionsApi : IFunctionsApi
{
    private readonly IWebApiClient _client;

    public FunctionsApi(IWebApiClient client)
    {
        _client = client;
        WorkflowSteps = new WorkflowStepsApi(client);
        Distributions = new FunctionsDistributionsApi(client);
    }

    public IWorkflowStepsApi WorkflowSteps { get; }

    public IFunctionsDistributionsApi Distributions { get; }

    public Task<WebApiResponse> CompleteSuccess(string functionExecutionId, JObject outputs)
    {
        return _client.MakeJsonCall("functions.completeSuccess",
            new FunctionCompleteSuccessRequest { FunctionExecutionId = functionExecutionId, Outputs = outputs ?? new JObject() });
    }

    public Task<WebApiResponse> CompleteError(string functionExecutionId, string error)
    {
        return _client.MakeJsonCall("functions.completeError",
            new FunctionCompleteErrorRequest { FunctionExecutionId = functionExecutionId, Error = error });
    }
}