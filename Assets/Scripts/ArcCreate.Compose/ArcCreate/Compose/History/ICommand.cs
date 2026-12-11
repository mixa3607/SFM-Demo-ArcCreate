namespace ArcCreate.Compose.History
{
	/// <summary>Undoable editor action owned by HistoryService, which pushes it onto the undo/redo stacks and invokes Execute and Undo.</summary>
	public interface ICommand
	{
		/// <summary>Display name surfaced in history undo/redo notification messages.</summary>
		string Name { get; }
	
		/// <summary>Reverts the change previously applied by Execute when the command is popped from the undo stack.</summary>
		void Undo();
	
		/// <summary>Applies the command's change when it is added to the undo stack or redone.</summary>
		void Execute();
	}
	
}