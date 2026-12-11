using System;
using System.Collections.Generic;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Editor-wide hotkey and action dispatcher that registers EditorAction/SubAction/CompositeAction instances and routes keybinds to them.</summary>
	public interface INavigationService
	{
		string ConfigFilePath { get; }
	
		/// <summary>Rebuilds all registered actions and keybinds from the keybind YAML config, reapplying user overrides.</summary>
		void ReloadHotkeys();
	
		void StartAction(EditorAction action);
	
		void StartAction(string path);
	
		/// <summary>Executes each action in order, skipping those failing ShouldExecute and awaiting nested EditorActions.</summary>
		void StartActionsInSequence(List<IAction> actions);
	
		/// <summary>Returns false while a text input or dialog has focus, and otherwise checks the action's scope whitelist and context requirements against the in-progress action.</summary>
		bool ShouldExecute(IAction action);
	
		/// <summary>Returns all actions passing the predicate and ShouldExecute; calledByAction temporarily pops the in-progress action to evaluate from the parent context.</summary>
		List<IAction> GetExecutableActions(bool calledByAction = false, Func<IAction, bool> predicate = null);
	
		/// <summary>Returns the hint-eligible keybinds whose actions currently pass ShouldExecute, ordered by descending priority.</summary>
		List<Keybind> GetKeybindsToDisplay();
	
		void RefreshKeybindHint();
	}
	
}