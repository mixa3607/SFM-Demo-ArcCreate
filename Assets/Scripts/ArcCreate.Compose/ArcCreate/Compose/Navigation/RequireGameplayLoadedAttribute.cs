namespace ArcCreate.Compose.Navigation
{
	/// <summary>Navigation requirement that marks a command as executable only when the gameplay service exists and has finished loading.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class RequireGameplayLoadedAttribute : ContextRequirementAttribute
	{
		public override bool CheckRequirement()
		{
			if (Services.Gameplay != null)
			{
				return Services.Gameplay.IsLoaded;
			}
			return false;
		}
	}
	
}