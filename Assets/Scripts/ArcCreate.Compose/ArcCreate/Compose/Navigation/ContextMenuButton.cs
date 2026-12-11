using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Pooled context-menu entry that displays a single IAction's localized name and executes it on click.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class ContextMenuButton : MonoBehaviour
	{
		/// <summary>Label showing the action's localized I18nName.</summary>
		[SerializeField]
		private TMP_Text text;
	
		[SerializeField]
		private Button button;
	
		[SerializeField]
		private RectTransform rect;
	
		private IAction action;
	
		/// <summary>Owning context menu that is closed after the action executes.</summary>
		private ContextMenu menu;
	
		/// <summary>Preferred label width cached at setup; ContextMenu uses it to expand its horizontal size.</summary>
		public float Width { get; private set; }
	
		public RectTransform Rect => rect;
	
		/// <summary>Binds the button to an action and its owning menu, localizes the label, and caches its preferred width.</summary>
		public void Setup(IAction action, ContextMenu menu)
		{
			this.action = action;
			this.menu = menu;
			string i18nName = action.I18nName;
			string localizedName = I18n.S(i18nName);
			text.text = localizedName;
			Width = text.GetPreferredValues(localizedName).x;
		}
	
		/// <summary>Executes the bound action only when the navigation service allows it, then closes the context menu.</summary>
		private void OnClick()
		{
			if (Services.Navigation.ShouldExecute(action))
			{
				action.Execute();
				menu.CloseContextMenu();
			}
		}
	
		private void Awake()
		{
			button.onClick.AddListener(OnClick);
		}
	
		private void OnDestroy()
		{
			button.onClick.RemoveListener(OnClick);
		}
	}
	
}