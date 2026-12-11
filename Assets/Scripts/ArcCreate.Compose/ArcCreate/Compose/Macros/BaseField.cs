using System;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Abstract UI field spawned by MacroDialog for one DialogField; registers its key in the MacroRequest result and reports validity/value back on confirm.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public abstract class BaseField : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private TMP_Text label;
	
		/// <summary>Result-dictionary key taken from DialogField.Key; identifies this field's value in MacroRequest.Result.</summary>
		[HideInInspector]
		private string key;
	
		/// <summary>Tooltip string copied from DialogField.Tooltip and shown in the shared Tooltip label while the pointer hovers this field.</summary>
		[HideInInspector]
		private string tooltipText;
	
		public TMP_Text Tooltip { get; set; }
	
		protected MacroRequest Request { get; set; }
	
		protected string Key => key;
	
		protected TMP_Text Label => label;
	
		/// <summary>Initializes label and tooltip from the field definition, then adds the key to the request result with a Nil placeholder, throwing on duplicate keys.</summary>
		public virtual void SetupField(DialogField field, MacroRequest request)
		{
			Request = request;
			key = field.Key;
			label.text = field.Label;
			tooltipText = field.Tooltip;
			if (request.Result.ContainsKey(key))
			{
				throw new Exception("Duplicate dialog field key " + key);
			}
			request.Result.Add(key, DynValue.Nil);
		}
	
		public virtual void OnPointerEnter(PointerEventData data)
		{
			Tooltip.text = tooltipText;
			Tooltip.gameObject.SetActive(value: true);
		}
	
		public virtual void OnPointerExit(PointerEventData data)
		{
			Tooltip.gameObject.SetActive(value: false);
		}
	
		public abstract bool IsFieldValid();
	
		/// <summary>Writes the current UI value into MacroRequest.Result under Key; called after setup and on dialog confirm.</summary>
		public abstract void UpdateResult();
	}
	
}