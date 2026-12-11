namespace ArcCreate.Compose.Macros
{
	/// <summary>Contract for a request yielded by a macro coroutine; MacroLuaEnvironment polls Complete and resumes the script once it becomes true.</summary>
	public interface IRequest
	{
		bool Complete { get; }
	}
	
}