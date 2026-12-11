using System;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class KeybindHintAttribute : Attribute
{
	public int Priority { get; set; }

	public bool Exclude { get; set; }

	public string SubActionId { get; private set; }

	public KeybindHintAttribute(string subActionId = null)
	{
		SubActionId = subActionId;
	}
}
