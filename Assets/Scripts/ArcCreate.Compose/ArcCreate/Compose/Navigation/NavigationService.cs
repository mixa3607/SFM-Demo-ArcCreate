using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ArcCreate.Compose.Components;
using ArcCreate.Utility;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YamlDotNet.RepresentationModel;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Discovers [EditorScope]/[EditorAction] methods by reflection, loads keybind overrides from keybind.yaml, and dispatches matched keybinds each frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 1)]
	[EditorScope("Navigation")]
	public class NavigationService : MonoBehaviour, INavigationService
	{
		private readonly List<IAction> allActions = new List<IAction>();
	
		private readonly List<Keybind> keybinds = new List<Keybind>();
	
		private readonly Dictionary<Type, object> instances = new Dictionary<Type, object>();
	
		/// <summary>Keybinds whose full keystroke sequence completed during the current frame.</summary>
		private readonly List<Keybind> activatingKeybinds = new List<Keybind>();
	
		/// <summary>Keybinds partially matched this frame that are awaiting further keystrokes.</summary>
		private readonly List<Keybind> inProgressKeybinds = new List<Keybind>();
	
		private readonly List<EditorAction> actionsInProgress = new List<EditorAction>();
	
		/// <summary>Last-known boolean state per context requirement, used to detect changes that trigger hint rebuilds.</summary>
		private readonly Dictionary<IContextRequirement, bool> contextRequirementStates = new Dictionary<IContextRequirement, bool>();
	
		private readonly List<IAction> cachedActionList = new List<IAction>();
	
		/// <summary>Keybinds promoted to the on-screen hint list, re-sorted by descending priority.</summary>
		private readonly List<Keybind> keybindsToDisplayHint = new List<Keybind>();
	
		private readonly List<Keybind> cachedKeybindList = new List<Keybind>();
	
		private List<IContextRequirement> contextRequirements = new List<IContextRequirement>();
	
		[SerializeField]
		private KeybindHintList keybindHintList;
	
		public string ConfigFilePath
		{
			get
			{
				string path = Path.Combine(Application.streamingAssetsPath, "keybind.yaml");
				if (!File.Exists(path))
				{
					return Path.Combine(Application.streamingAssetsPath, "keybind.yml");
				}
				return path;
			}
		}
	
		public void ReloadHotkeys()
		{
			allActions.Clear();
			keybinds.Clear();
			activatingKeybinds.Clear();
			inProgressKeybinds.Clear();
			contextRequirementStates.Clear();
			keybindsToDisplayHint.Clear();
	
			Dictionary<string, List<string>> keybindOverrides = new Dictionary<string, List<string>>();
			Dictionary<string, List<string>> keybindActions = new Dictionary<string, List<string>>();
	
			string path = ConfigFilePath;
			if (File.Exists(path))
			{
				using (Stream stream = File.OpenRead(path))
				using (StreamReader reader = new StreamReader(stream))
				{
					YamlStream yamlStream = new YamlStream();
					yamlStream.Load(reader);
					if (yamlStream.Documents.Count >= 1)
					{
						YamlMappingNode root = (YamlMappingNode)yamlStream.Documents[0].RootNode;
						foreach (KeyValuePair<YamlNode, YamlNode> entry in root.Children)
						{
							YamlScalarNode key = (YamlScalarNode)entry.Key;
							if (entry.Value is YamlMappingNode value)
							{
								if (key.Value == "Override")
								{
									YamlExtractor.ExtractListsTo(keybindOverrides, value, "");
								}
								else if (key.Value == "Action")
								{
									YamlExtractor.ExtractListsTo(keybindActions, value, "");
								}
							}
						}
					}
				}
			}
	
			RegisterMethods(keybindOverrides);
			RegisterCompositeActions(keybindActions);
		}
	
		public void StartAction(EditorAction action)
		{
			ExecuteActionTask(action).Forget();
		}
	
		public void StartActionsInSequence(List<IAction> actions)
		{
			ExecuteActionListTask(actions).Forget();
		}
	
		public void StartAction(string fullPath)
		{
			foreach (IAction action in allActions)
			{
				if (action.FullPath == fullPath)
				{
					action.Execute();
					return;
				}
			}
			Services.Macros.RunMacro(fullPath);
		}
	
		public List<IAction> GetExecutableActions(bool calledByAction = false, Func<IAction, bool> predicate = null)
		{
			if (!calledByAction)
			{
				cachedActionList.Clear();
				foreach (IAction action in allActions)
				{
					bool matchesPredicate = predicate(action);
					bool shouldExecute = ShouldExecute(action);
					if (matchesPredicate & shouldExecute)
					{
						cachedActionList.Add(action);
					}
				}
			}
			else
			{
				EditorAction currentAction = actionsInProgress[actionsInProgress.Count - 1];
				actionsInProgress.RemoveAt(actionsInProgress.Count - 1);
				cachedActionList.Clear();
				foreach (IAction action in allActions)
				{
					bool matchesPredicate = predicate(action);
					bool shouldExecute = ShouldExecute(action);
					if (matchesPredicate & shouldExecute)
					{
						cachedActionList.Add(action);
					}
				}
				actionsInProgress.Add(currentAction);
			}
			return cachedActionList;
		}
	
		public List<Keybind> GetKeybindsToDisplay()
		{
			cachedKeybindList.Clear();
			foreach (Keybind keybind in keybindsToDisplayHint)
			{
				if (ShouldExecute(keybind.Action))
				{
					cachedKeybindList.Add(keybind);
				}
			}
			return cachedKeybindList;
		}
	
		public void RefreshKeybindHint()
		{
			keybindHintList.RebuildList();
		}
	
		/// <summary>Blocks execution while a text input field or dialog has focus, and enforces the current action's scope whitelist.</summary>
		public bool ShouldExecute(IAction action)
		{
			GameObject selected = EventSystem.current.currentSelectedGameObject;
			if (selected != null &&
				(selected.GetComponent<TMP_InputField>() != null || selected.GetComponent<InputField>() != null))
			{
				return false;
			}
	
			if (Dialog.IsAnyOpen)
			{
				return false;
			}
	
			EditorAction currentAction = null;
			if (actionsInProgress.Count > 0)
			{
				currentAction = actionsInProgress[actionsInProgress.Count - 1];
			}
	
			if (action is EditorAction editorAction)
			{
				if (currentAction != null && !currentAction.WhitelistAll)
				{
					if (!currentAction.Whitelist.Contains(editorAction.Scope.Type))
					{
						return false;
					}
				}
				return editorAction.CheckRequirement();
			}
			if (action is SubAction subAction)
			{
				if (currentAction != null && !subAction.ForceDisabled)
				{
					return currentAction.SubActions.Contains(action);
				}
				return false;
			}
			if (action is CompositeAction)
			{
				return true;
			}
			if (action is MacroAction)
			{
				return true;
			}
			return false;
		}
	
		[EditorAction("Cancel", false, new string[] { "<esc>" })]
		[KeybindHint(null, Exclude = true)]
		private void CancelOngoingKeybinds()
		{
			foreach (Keybind keybind in keybinds)
			{
				keybind.Reset();
			}
		}
	
		private void Awake()
		{
			ReloadHotkeys();
		}
	
		private void Update()
		{
			GameObject selected = EventSystem.current.currentSelectedGameObject;
			bool enableDisplay = selected == null ||
				(selected.GetComponent<TMP_InputField>() == null && selected.GetComponent<InputField>() == null);
			keybindHintList.EnableDisplay = enableDisplay;
			CheckKeybind();
			CheckContextRequirementChanges();
		}
	
		private void OnDestroy()
		{
			keybinds.Clear();
		}
	
		private void RegisterMethods(Dictionary<string, List<string>> keybindOverrides)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			IEnumerable<Type> scopeTypes = executingAssembly.GetTypes().Where(scopeType => scopeType.IsDefined(typeof(EditorScopeAttribute)));
			foreach (Type type in scopeTypes)
			{
				EditorScopeAttribute scopeAttribute = type.GetCustomAttribute<EditorScopeAttribute>();
				string scopeId = scopeAttribute.Id ?? type.Name;
	
				if (!instances.TryGetValue(type, out object scopeInstance))
				{
					scopeInstance = type.IsSubclassOf(typeof(Component))
						? FindComponent(type)
						: Activator.CreateInstance(type);
					instances.Add(type, scopeInstance);
				}
	
				if (scopeInstance == null)
				{
					throw new Exception(string.Format("Can not get an instance for type {0}", type));
				}
	
				foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
				{
					EditorActionAttribute actionAttribute = method.GetCustomAttribute<EditorActionAttribute>();
					if (actionAttribute == null)
					{
						continue;
					}
	
					string actionId = actionAttribute.Id ?? method.Name;
					IEnumerable<Attribute> contextAttributes = method.GetCustomAttributes(typeof(ContextRequirementAttribute));
					IEnumerable<Attribute> subActionAttributes = method.GetCustomAttributes(typeof(SubActionAttribute));
					WhitelistScopesAttribute whitelistAttribute = method.GetCustomAttribute<WhitelistScopesAttribute>();
					IEnumerable<KeybindHintAttribute> hintAttributes = method.GetCustomAttributes(typeof(KeybindHintAttribute)).Cast<KeybindHintAttribute>();
					KeybindHintAttribute actionHint = hintAttributes.FirstOrDefault(hint => string.IsNullOrEmpty(hint.SubActionId));
	
					List<SubAction> subActions = new List<SubAction>();
					if (subActionAttributes != null)
					{
						foreach (SubActionAttribute subActionAttribute in subActionAttributes.Cast<SubActionAttribute>())
						{
							SubAction subAction = new SubAction(subActionAttribute.Id, scopeId, actionId, subActionAttribute.ShouldDisplayOnContextMenu);
							KeybindHintAttribute subActionHint = hintAttributes.FirstOrDefault(hint => hint.SubActionId == subActionAttribute.Id);
	
							IEnumerable<string> hotkeys = subActionAttribute.DefaultHotkeys;
							if (keybindOverrides.TryGetValue(subAction.FullPath, out List<string> overrides))
							{
								Debug.Log(I18n.S("Compose.Navigation.KeybindOverride", new object[] { subAction.FullPath }));
								hotkeys = overrides;
							}
	
							bool addedToHint = true;
							foreach (string hotkey in hotkeys)
							{
								if (string.IsNullOrEmpty(hotkey))
								{
									continue;
								}
								if (!KeybindUtils.TryParseKeybind(hotkey, subAction, out Keybind keybind, out string reason))
								{
									Debug.LogWarning(reason);
									continue;
								}
								keybinds.Add(keybind);
								if (addedToHint
									&& (subActionHint == null || !subActionHint.Exclude)
									&& (actionHint == null || !actionHint.Exclude))
								{
									keybind.Priority = subActionHint?.Priority ?? 0;
									keybindsToDisplayHint.Add(keybind);
									addedToHint = false;
								}
							}
	
							subActions.Add(subAction);
							allActions.Add(subAction);
						}
					}
	
					List<IContextRequirement> contextRequirementList = contextAttributes != null
						? contextAttributes.Cast<IContextRequirement>().ToList()
						: new List<IContextRequirement>();
					foreach (IContextRequirement contextRequirement in contextRequirementList)
					{
						if (!contextRequirementStates.ContainsKey(contextRequirement))
						{
							contextRequirementStates.Add(contextRequirement, false);
						}
					}
	
					List<Type> whitelist = whitelistAttribute != null
						? whitelistAttribute.Scopes.ToList()
						: new List<Type>();
					bool whitelistAll = whitelistAttribute != null && whitelistAttribute.All;
	
					EditorScope scope = new EditorScope(type, scopeId, scopeInstance);
					EditorAction action = new EditorAction(
						actionId,
						actionAttribute.ShouldDisplayOnContextMenu,
						contextRequirementList,
						whitelist,
						whitelistAll,
						scope,
						method,
						subActions);
					action.Whitelist.Add(GetType());
	
					IEnumerable<string> actionHotkeys = actionAttribute.DefaultHotkeys;
					if (keybindOverrides.TryGetValue(action.FullPath, out List<string> actionOverrides))
					{
						Debug.Log(I18n.S("Compose.Navigation.KeybindOverride", new object[] { action.FullPath }));
						actionHotkeys = actionOverrides;
					}
	
					bool actionAddedToHint = true;
					foreach (string hotkey in actionHotkeys)
					{
						if (string.IsNullOrEmpty(hotkey))
						{
							continue;
						}
						if (!KeybindUtils.TryParseKeybind(hotkey, action, out Keybind keybind, out string reason))
						{
							Debug.LogWarning(reason);
							continue;
						}
						keybind.Priority = actionHint?.Priority ?? 0;
						keybinds.Add(keybind);
						if (actionAddedToHint && (actionHint == null || !actionHint.Exclude))
						{
							keybindsToDisplayHint.Add(keybind);
							actionAddedToHint = false;
						}
					}
	
					allActions.Add(action);
				}
	
				keybindsToDisplayHint.Sort((left, right) => right.Priority.CompareTo(left.Priority));
				contextRequirements = contextRequirementStates.Keys.ToList();
			}
		}
	
		private void RegisterCompositeActions(Dictionary<string, List<string>> keybindActions)
		{
			foreach (KeyValuePair<string, List<string>> entry in keybindActions)
			{
				string key = entry.Key;
				List<IAction> actions = new List<IAction>();
				foreach (string path in entry.Value)
				{
					bool found = false;
					foreach (IAction action in allActions)
					{
						if (action.FullPath == path)
						{
							actions.Add(action);
							found = true;
							break;
						}
					}
					if (!found)
					{
						actions.Add(new MacroAction(path));
					}
				}
	
				CompositeAction compositeAction = new CompositeAction(key, actions);
				if (!string.IsNullOrEmpty(key))
				{
					if (!KeybindUtils.TryParseKeybind(key, compositeAction, out Keybind keybind, out string reason))
					{
						Debug.LogWarning(reason);
					}
					else
					{
						keybinds.Add(keybind);
					}
				}
			}
		}
	
		/// <summary>Matches keybinds against current input, suppressing keystrokes that are a prefix or modifier subset of a competing keybind.</summary>
		private void CheckKeybind()
		{
			activatingKeybinds.Clear();
			inProgressKeybinds.Clear();
	
			foreach (Keybind keybind in keybinds)
			{
				switch (keybind.CheckKeybind())
				{
					case KeybindState.Complete:
						activatingKeybinds.Add(keybind);
						break;
					case KeybindState.InProgress:
						inProgressKeybinds.Add(keybind);
						break;
				}
			}
	
			if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.LeftShift)
				|| Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyUp(KeyCode.LeftAlt)
				|| Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.LeftControl)
				|| Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyUp(KeyCode.RightShift)
				|| Input.GetKeyDown(KeyCode.RightAlt) || Input.GetKeyUp(KeyCode.RightAlt)
				|| Input.GetKeyDown(KeyCode.RightControl) || Input.GetKeyUp(KeyCode.RightControl))
			{
				keybindHintList.RebuildList();
			}
	
			for (int i = 0; i < activatingKeybinds.Count; i++)
			{
				Keybind keybind = activatingKeybinds[i];
				Keystroke[] keystrokes = keybind.Keystrokes;
				Keystroke lastKeystroke = keystrokes[keystrokes.Length - 1];
				KeyCode key = lastKeystroke.Key;
				bool shouldExecute = true;
	
				for (int j = 0; j < activatingKeybinds.Count; j++)
				{
					if (i == j)
					{
						continue;
					}
					Keybind other = activatingKeybinds[j];
					Keystroke[] otherKeystrokes = other.Keystrokes;
					Keystroke otherLastKeystroke = otherKeystrokes[otherKeystrokes.Length - 1];
					if (otherLastKeystroke.Modifiers.Contains(key))
					{
						shouldExecute = false;
					}
					if (key == otherLastKeystroke.Key
						&& lastKeystroke.Modifiers.Length < otherLastKeystroke.Modifiers.Length)
					{
						shouldExecute = false;
					}
				}
	
				bool blockExecution = false;
				for (int j = 0; j < inProgressKeybinds.Count; j++)
				{
					Keybind other = inProgressKeybinds[j];
					Keystroke[] otherKeystrokes = other.Keystrokes;
					Keystroke previousKeystroke = otherKeystrokes[other.CurrentIndex - 1];
					if (previousKeystroke.Modifiers.Contains(key))
					{
						shouldExecute = false;
					}
					if (key == previousKeystroke.Key)
					{
						if (lastKeystroke.Modifiers.Length < previousKeystroke.Modifiers.Length)
						{
							shouldExecute = false;
						}
						if (keystrokes.Length < other.CurrentIndex)
						{
							blockExecution = true;
						}
					}
				}
	
				if (shouldExecute && !blockExecution && ShouldExecute(keybind.Action))
				{
					keybind.Action.Execute();
				}
			}
		}
	
		private void CheckContextRequirementChanges()
		{
			bool changed = false;
			foreach (IContextRequirement contextRequirement in contextRequirements)
			{
				bool previousState = contextRequirementStates[contextRequirement];
				bool currentState = contextRequirement.CheckRequirement();
				if (previousState != currentState)
				{
					contextRequirementStates[contextRequirement] = currentState;
					changed = true;
				}
			}
	
			if (changed)
			{
				keybindHintList.RebuildList();
			}
		}
	
		private async UniTask ExecuteActionTask(EditorAction action)
		{
			await UniTask.WaitForEndOfFrame(this);
			CancelOngoingKeybinds();
			actionsInProgress.Add(action);
			bool rebuiltList = false;
			try
			{
				if (action.Method.Invoke(action.Scope.Instance, action.ParamsToPass) is UniTask task)
				{
					await UniTask.DelayFrame(5);
					rebuiltList = true;
					if (keybindHintList.gameObject.activeInHierarchy)
					{
						keybindHintList.RebuildList();
					}
					else
					{
						keybindHintList.RebuildList();
					}
					await task;
				}
			}
			catch (Exception e)
			{
				Debug.LogError(e);
			}
			actionsInProgress.Remove(action);
			if (rebuiltList)
			{
				if (keybindHintList.gameObject.activeInHierarchy)
				{
					keybindHintList.RebuildList();
				}
				else
				{
					keybindHintList.RebuildList();
				}
			}
		}
	
		private async UniTask ExecuteActionListTask(List<IAction> actions)
		{
			foreach (IAction action in actions)
			{
				if (!ShouldExecute(action))
				{
					continue;
				}
				if (action is EditorAction editorAction)
				{
					await ExecuteActionTask(editorAction);
				}
				else
				{
					action.Execute();
				}
			}
		}
	
		private object FindComponent(Type type)
		{
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene scene = SceneManager.GetSceneAt(i);
				GameObject[] rootGameObjects = scene.GetRootGameObjects();
				foreach (GameObject rootGameObject in rootGameObjects)
				{
					Component component = rootGameObject.GetComponentInChildren(type, includeInactive: true);
					if (component != null)
					{
						return component;
					}
				}
			}
			return null;
		}
	}
	
}