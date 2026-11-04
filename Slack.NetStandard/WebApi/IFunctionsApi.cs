using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.WebApi;

public interface IFunctionsApi
{
    IWorkflowStepsApi WorkflowSteps { get; }

    /// <summary>Completes a function execution successfully (functions.completeSuccess).</summary>
    Task<WebApiResponse> CompleteSuccess(string functionExecutionId, JObject outputs);

    /// <summary>Completes a function execution with an error (functions.completeError).</summary>
    Task<WebApiResponse> CompleteError(string functionExecutionId, string error);
}