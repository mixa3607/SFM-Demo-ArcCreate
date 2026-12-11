using System;

namespace ArcCreate.Compose;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class ComposeException : Exception
{
	public ComposeException(string reason)
		: base(reason)
	{
	}
}
