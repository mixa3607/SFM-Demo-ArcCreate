using UltraLiteDB;

namespace ArcCreate.Storage.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
public class FileReference
{
	[BsonId]
	public string VirtualPath { get; set; }

	public string RealPath { get; set; }

	public string CorrectHashPath { get; set; }
}
