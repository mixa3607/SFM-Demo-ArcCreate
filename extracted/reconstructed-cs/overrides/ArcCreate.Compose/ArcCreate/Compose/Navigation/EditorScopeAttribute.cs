using System;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class EditorScopeAttribute : Attribute
{
	public string Id { get; private set; }

	public EditorScopeAttribute(string id)
	{
		Id = id;
	}
}
