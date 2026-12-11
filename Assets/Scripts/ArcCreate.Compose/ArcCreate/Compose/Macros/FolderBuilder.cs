using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Fluent builder exposed to Lua macros that stages a folder's id, name, icon, and parent before registering it via MacroLuaEnvironment.AddNode.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 1)]
	[MoonSharpUserData]
	[EmmyGroup("Macros")]
	public class FolderBuilder
	{
		private readonly MacroLuaEnvironment env;
	
		private readonly Script script;
	
		private readonly string id;
	
		private string name;
	
		private string icon;
	
		private string parent;
	
		public FolderBuilder(MacroLuaEnvironment env, Script script, string id)
		{
			this.id = id;
			this.env = env;
			this.script = script;
			name = id;
		}
	
		[EmmyDoc("Set the macro display name.")]
		public FolderBuilder WithName(string name)
		{
			this.name = name;
			return this;
		}
	
		[EmmyDoc("Set the display icon display code. Should be a Material icon unicode (example: e1666).")]
		public FolderBuilder WithIcon(string icon)
		{
			this.icon = icon;
			return this;
		}
	
		[EmmyDoc("Set the parent node. The value should be the id of the parent node.")]
		public FolderBuilder WithParent(string parent)
		{
			this.parent = parent;
			return this;
		}
	
		[EmmyDoc("Add the folder to the application.")]
		public FolderBuilder Add()
		{
			env.AddNode(parent, id, name, icon, null, script);
			return this;
		}
	
		[EmmyDoc("Create a new folder builder inheriting the same settings from the current instance")]
		public FolderBuilder New(string id)
		{
			return new FolderBuilder(env, script, id)
			{
				name = name,
				icon = icon,
				parent = parent
			};
		}
	}
	
}