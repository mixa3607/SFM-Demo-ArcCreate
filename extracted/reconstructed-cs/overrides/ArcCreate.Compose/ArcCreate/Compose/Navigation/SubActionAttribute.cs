using System;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class SubActionAttribute : Attribute
{
	public string Id { get; private set; }

	public bool ShouldDisplayOnContextMenu { get; private set; }

	public string[] DefaultHotkeys { get; private set; }

	public SubActionAttribute(string id = null, bool shouldDisplayOnContextMenu = true, params string[] defaultHotkeys)
	{
		Id = id;
		ShouldDisplayOnContextMenu = shouldDisplayOnContextMenu;
		DefaultHotkeys = defaultHotkeys;
	}
}
