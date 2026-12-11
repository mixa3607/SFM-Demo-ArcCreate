using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Marks a class as an editor scope whose instance hosts EditorAction methods; NavigationService registers these types and derives each action's full path from the scope id.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class EditorScopeAttribute : Attribute
	{
		/// <summary>Scope identifier used as the path prefix for registered actions, falling back to the declaring type's name when null.</summary>
		public string Id { get; private set; }
	
		public EditorScopeAttribute(string id)
		{
			Id = id;
		}
	}
	
}