using System;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public abstract class BaseField : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private TMP_Text label;

	[HideInInspector]
	private string key;

	[HideInInspector]
	private string tooltipText;

	public TMP_Text Tooltip { get; set; }

	protected MacroRequest Request { get; set; }

	protected string Key => key;

	protected TMP_Text Label => label;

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

	public abstract void UpdateResult();
}
