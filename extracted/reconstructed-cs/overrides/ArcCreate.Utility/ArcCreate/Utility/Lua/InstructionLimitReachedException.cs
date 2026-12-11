using System;

namespace ArcCreate.Utility.Lua;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[Serializable]
public class InstructionLimitReachedException : Exception
{
	public InstructionLimitReachedException(int limit)
		: base(I18n.S("Compose.Exception.InstructionLimit", new object[] { limit }))
	{
	}
}
