using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Todos;

namespace Slack.NetStandard.WebApi
{
    /// <summary>To-dos of the user who authorized the token (user token, todos:read / todos:write).</summary>
    public interface ITodosApi
    {
        Task<TodoResponse> Create(TodoCreateRequest request);

        /// <summary>Marks complete, reschedules, snoozes or retitles a to-do. There is no delete method.</summary>
        Task<TodoResponse> Update(TodoUpdateRequest request);

        /// <summary>Pending to-dos sorted by due date when no request is given.</summary>
        Task<TodoListResponse> List(TodoListRequest request = null);
    }

    internal class TodosApi : ITodosApi
    {
        private readonly IWebApiClient _client;

        public TodosApi(IWebApiClient client)
        {
            _client = client;
        }

        public Task<TodoResponse> Create(TodoCreateRequest request)
        {
            return _client.MakeJsonCall<TodoCreateRequest, TodoResponse>("todos.create", request);
        }

        public Task<TodoResponse> Update(TodoUpdateRequest request)
        {
            return _client.MakeJsonCall<TodoUpdateRequest, TodoResponse>("todos.update", request);
        }

        public Task<TodoListResponse> List(TodoListRequest request = null)
        {
            return _client.MakeJsonCall<TodoListRequest, TodoListResponse>("todos.list", request ?? new TodoListRequest());
        }
    }
}
