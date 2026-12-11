namespace ArcCreate.Compose.History
{
	/// <summary>Undo/redo command stack contract consumed by editor UI and keyboard shortcuts, tracking undo and redo depths for requirement checks.</summary>
	public interface IHistoryService
	{
		int UndoCount { get; }
	
		int RedoCount { get; }
	
		/// <summary>Pushes the command onto the undo stack, clears the redo stack, then executes it.</summary>
		void AddCommand(ICommand command);
	
		/// <summary>Records an already-applied command for undo without executing it again, clearing the redo stack.</summary>
		void AddCommandWithoutExecuting(ICommand command);
	
		void Undo();
	
		void Redo();
	}
	
}