using System.Collections.Generic;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Groups several named actions into one action whose execution runs each child in order through the navigation service.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class CompositeAction : IAction
	{
		/// <summary>Ordered child actions executed sequentially when this composite action runs.</summary>
		private readonly List<IAction> actions;
	
		public string Id { get; private set; }
	
		public string FullPath => Id;
	
		public string CategoryI18nName => null;
	
		public string I18nName => null;
	
		public bool ShouldDisplayOnContextMenu => false;
	
		public CompositeAction(string id, List<IAction> actions)
		{
			Id = id;
			this.actions = actions;
		}
	
		/// <summary>Delegates to the navigation service so child editor actions are awaited in sequence while other actions run directly.</summary>
		public void Execute()
		{
			Services.Navigation.StartActionsInSequence(actions);
		}
	}
	
}