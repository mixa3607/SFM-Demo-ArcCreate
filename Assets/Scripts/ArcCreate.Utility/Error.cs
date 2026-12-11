/// <summary>Base type for errors whose Message is resolved to a localized, user-facing description.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public abstract class Error
{
	public abstract string Message { get; }
}
