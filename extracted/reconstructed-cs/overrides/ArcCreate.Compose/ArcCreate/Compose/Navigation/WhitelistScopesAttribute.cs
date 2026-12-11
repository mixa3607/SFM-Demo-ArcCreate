using System;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class WhitelistScopesAttribute : Attribute
{
	public Type[] Scopes { get; private set; }

	public bool All { get; private set; }

	public WhitelistScopesAttribute(params Type[] scopes)
	{
		Scopes = scopes;
		All = false;
	}

	public WhitelistScopesAttribute(bool all)
	{
		Type[] array = new Type[0];
		Scopes = array;
		All = all;
	}
}
