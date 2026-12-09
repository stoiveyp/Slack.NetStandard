using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Bookmarks;

namespace Slack.NetStandard.WebApi;

public interface IBookmarksApi
{
    Task<BookmarkResponse> Add(AddBookmarkRequest request);
    Task<WebApiResponse> Remove(string bookmarkId, string channelId);
    Task<BookmarkResponse> Edit(UpdateBookmarkRequest request);
    Task<BookmarkListResponse> List(string channelId);

    /// <param name="includeFolders">When true, local_folder bookmarks are returned too.</param>
    Task<BookmarkListResponse> List(string channelId, bool includeFolders);
}