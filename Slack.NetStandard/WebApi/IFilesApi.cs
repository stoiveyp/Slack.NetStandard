using System.IO;
using System.Threading.Tasks;
using Slack.NetStandard.WebApi.Files;

namespace Slack.NetStandard.WebApi
{
    public interface IFilesApi
    {
        Task<WebApiResponse> Delete(string file);

        /// <summary>Deletes a file comment (files.comments.delete).</summary>
        Task<WebApiResponse> DeleteComment(string file, string commentId);
        Task<FileResponse> Info(string file);

        Task<FileListResponse> List(FileListRequest request);

        Task<FileResponse> RevokePublicUrl(string file);

        Task<FileResponse> SharedPublicUrl(string file);

        Task<FileResponse> Upload(FileUploadRequest request);

        Task<GetExternalUploadUrlResponse> GetExternalUploadUrl(GetExternalUploadUrlRequest request);
        Task<CompleteExternalUploadResponse> CompleteExternalUpload(CompleteExternalUploadRequest request);

        IFilesRemoteApi Remote { get; }
    }
}