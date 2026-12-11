using System.Collections.Generic;
using ArcCreate.Compose.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.History
{
	/// <summary>Undo/redo command stack for the editor, exposed as Services.History and driving the undo/redo buttons, counts, and i18n notifications.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EditorScope("History")]
	public class HistoryService : MonoBehaviour, IHistoryService
	{
		/// <summary>Context requirement gating editor actions on a non-empty undo stack.</summary>
		public class RequireUndoStackAttribute : ContextRequirementAttribute
		{
			public override bool CheckRequirement()
			{
				return Services.History.UndoCount > 0;
			}
		}
	
		/// <summary>Context requirement gating editor actions on a non-empty redo stack.</summary>
		public class RequireRedoStackAttribute : ContextRequirementAttribute
		{
			public override bool CheckRequirement()
			{
				return Services.History.RedoCount > 0;
			}
		}
	
		[SerializeField]
		private Button undoButton;
	
		[SerializeField]
		private Button redoButton;
	
		[SerializeField]
		private TMP_Text undoCountText;
	
		[SerializeField]
		private TMP_Text redoCountText;
	
		/// <summary>Commands in application order; the most recent command is on top and is popped by Undo.</summary>
		private readonly Stack<ICommand> undoStack = new Stack<ICommand>();
	
		/// <summary>Commands undone most recently first, replayed by Redo and cleared whenever a new command is added.</summary>
		private readonly Stack<ICommand> redoStack = new Stack<ICommand>();
	
		public int UndoCount => undoStack.Count;
	
		public int RedoCount => redoStack.Count;
	
		/// <summary>Pushes and executes a command, discards the redo history, then refreshes UI state and notifies listeners.</summary>
		public void AddCommand(ICommand command)
		{
			undoStack.Push(command);
			redoStack.Clear();
			command.Execute();
			OnCommand();
			Notify("Compose.Notify.History.Execute", command);
		}
	
		/// <summary>Records an already-applied command without executing it again, discarding the redo history.</summary>
		public void AddCommandWithoutExecuting(ICommand command)
		{
			undoStack.Push(command);
			redoStack.Clear();
			OnCommand();
			Notify("Compose.Notify.History.Execute", command);
		}
	
		[EditorAction("Redo", false, new string[] { "<c-y>", "<c-Z>" })]
		[KeybindHint(null, Exclude = true)]
		[RequireRedoStack]
		public void Redo()
		{
			if (redoStack.Count > 0)
			{
				ICommand command = redoStack.Pop();
				command.Execute();
				undoStack.Push(command);
				OnCommand();
				Notify("Compose.Notify.History.Redo", command);
			}
		}
	
		[KeybindHint(null, Exclude = true)]
		[RequireUndoStack]
		[EditorAction("Undo", false, new string[] { "<c-z>" })]
		public void Undo()
		{
			if (undoStack.Count > 0)
			{
				ICommand command = undoStack.Pop();
				command.Undo();
				redoStack.Push(command);
				OnCommand();
				Notify("Compose.Notify.History.Undo", command);
			}
		}
	
		private void Awake()
		{
			undoButton.onClick.AddListener(Undo);
			redoButton.onClick.AddListener(Redo);
		}
	
		private void OnDestroy()
		{
			undoButton.onClick.RemoveListener(Undo);
			redoButton.onClick.RemoveListener(Redo);
		}
	
		/// <summary>Syncs undo/redo counts and button interactability, marks the project modified, and raises the edit action callback.</summary>
		private void OnCommand()
		{
			undoCountText.text = undoStack.Count.ToString();
			redoCountText.text = redoStack.Count.ToString();
			undoButton.interactable = undoStack.Count > 0;
			redoButton.interactable = redoStack.Count > 0;
			Values.ProjectModified = true;
			Values.OnEditAction?.Invoke();
		}
	
		private void Notify(string i18nKey, ICommand cmd)
		{
			Dictionary<string, object> args = new Dictionary<string, object>
			{
				{ "Name", cmd.Name }
			};
			string message = I18n.S(i18nKey, args);
			Debug.Log(message);
		}
	}
	
}