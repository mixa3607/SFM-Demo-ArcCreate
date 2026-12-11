using System;
using System.Collections.Generic;
using System.Reflection;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Keybind-invokable action registered by NavigationService from an [EditorAction]-attributed method, carrying its scope, context requirements, and sub-actions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class EditorAction : IAction
	{
		public string Id { get; private set; }
	
		public string FullPath { get; private set; }
	
		public string CategoryI18nName => Scope.I18nName;
	
		public string I18nName { get; private set; }
	
		public bool ShouldDisplayOnContextMenu { get; private set; }
	
		public List<IContextRequirement> ContextRequirements { get; private set; }
	
		public List<Type> Whitelist { get; private set; }
	
		public bool WhitelistAll { get; private set; }
	
		public EditorScope Scope { get; private set; }
	
		public MethodInfo Method { get; private set; }
	
		public List<SubAction> SubActions { get; private set; }
	
		/// <summary>Arguments forwarded to Method.Invoke: empty for parameterless methods, otherwise the action itself as the sole argument.</summary>
		public object[] ParamsToPass { get; private set; }
	
		public EditorAction(string id, bool shouldDisplayOnContextMenu, List<IContextRequirement> contextRequirements, List<Type> whitelist, bool whitelistAll, EditorScope scope, MethodInfo method, List<SubAction> subActions)
		{
			Whitelist = whitelist;
			ShouldDisplayOnContextMenu = shouldDisplayOnContextMenu;
			ContextRequirements = contextRequirements;
			WhitelistAll = whitelistAll;
			Id = id;
			Scope = scope;
			Method = method;
			SubActions = subActions;
			FullPath = scope.Id + "." + id;
			I18nName = "Compose.Navigation.Actions." + FullPath;
			if (subActions.Count > 0)
			{
				I18nName += ".Name";
			}
			if (method.GetParameters().Length == 0)
			{
				ParamsToPass = new object[0];
				return;
			}
			object[] methodArgs = new object[1];
			methodArgs[0] = this;
			ParamsToPass = methodArgs;
		}
	
		public void Execute()
		{
			Services.Navigation.StartAction(this);
		}
	
		public SubAction GetSubAction(string id)
		{
			foreach (SubAction subAction in SubActions)
			{
				if (subAction.Id == id)
				{
					return subAction;
				}
			}
			throw new Exception("Invalid sub-action id " + id);
		}
	
		public bool CheckRequirement()
		{
			foreach (IContextRequirement contextRequirement in ContextRequirements)
			{
				if (!contextRequirement.CheckRequirement())
				{
					return false;
				}
			}
			return true;
		}
	}
	
}