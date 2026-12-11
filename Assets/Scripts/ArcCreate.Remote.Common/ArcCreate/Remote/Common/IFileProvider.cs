using System.IO;

namespace ArcCreate.Remote.Common
{
	/// <summary>Opens a stream for a requested relative path and reports the file extension used by FileHoster to resolve the HTTP MIME type.</summary>
	public interface IFileProvider
	{
		Stream RespondToFileRequest(string path, out string extension);
	}
	
}