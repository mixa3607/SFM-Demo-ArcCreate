using System;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class EditorScope
{
	public Type Type { get; private set; }

	public string Id { get; private set; }

	public object Instance { get; private set; }

	public string I18nName { get; private set; }

	public EditorScope(Type type, string scopeName, object scopeInstance)
	{
		Type = type;
		Id = scopeName;
		Instance = scopeInstance;
		I18nName = "Compose.Navigation.Actions." + scopeName + ".Name";
	}
}
