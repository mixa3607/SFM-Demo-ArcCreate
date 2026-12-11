using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Judgement.Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>On-screen debug overlay that renders touch, input-lock, grace and arc-existence indicators driven by JudgementService.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 1)]
	public class JudgementDebug : MonoBehaviour, IJudgementDebug
	{
		private struct GUILine
		{
			public Vector2 From;
	
			public Vector2 To;
	
			public Color Color;
	
			public string Content;
	
			/// <summary>Lifespan deadline in Time.realtimeSinceStartup seconds after which the line is no longer drawn.</summary>
			public double Until;
		}
	
		private const string Assigned = "Assigned";
	
		private const string Miss = "Miss";
	
		private const string Hit = "Hit";
	
		[SerializeField]
		private GameObject graceObject;
	
		[SerializeField]
		private Slider graceIndicator;
	
		[SerializeField]
		private GameObject[] lockedObject;
	
		[SerializeField]
		private Slider[] lockIndicator;
	
		[SerializeField]
		private GameObject[] arcExistsIndicator;
	
		[SerializeField]
		private RectTransform[] lineOrigins;
	
		[SerializeField]
		private TMP_Text[] assignedIndicator;
	
		[SerializeField]
		private Camera uiCamera;
	
		[Header("Color")]
		[SerializeField]
		private Color assignedFingerColor;
	
		[SerializeField]
		private Color missColor;
	
		[SerializeField]
		private Color hitColor;
	
		private List<TouchInput> touches;
	
		/// <summary>Active debug lines keyed by color lane offset, with assigned, miss and hit states occupying separate key bands.</summary>
		private readonly Dictionary<int, GUILine> lineBuffer = new Dictionary<int, GUILine>();
	
		private Texture2D lineTex;
	
		public void SetTouchState(List<TouchInput> touches)
		{
			this.touches = touches;
		}
	
		/// <summary>Updates the per-lane input-lock slider and shows the locked indicator whenever the amount exceeds Mathf.Epsilon.</summary>
		public void ShowInputLock(int color, float lockAmount)
		{
			if (color >= 0 && color < lockIndicator.Length)
			{
				lockedObject[color].SetActive(lockAmount > Mathf.Epsilon);
				lockIndicator[color].value = lockAmount;
			}
		}
	
		public void ShowGrace(float graceAmount)
		{
			graceIndicator.value = graceAmount;
			graceObject.SetActive(graceAmount > Mathf.Epsilon);
		}
	
		public void ShowAssignedFinger(int color, int fingerId)
		{
			if (color >= 0)
			{
				if (color < lineOrigins.Length && TryGetFingerPosition(fingerId, out var fingerPos))
				{
					Vector2 screenPos = GetScreenPos(lineOrigins[color]);
					AddLine(color, screenPos, fingerPos, assignedFingerColor, Assigned);
				}
	
				if (color < assignedIndicator.Length)
				{
					assignedIndicator[color].gameObject.SetActive(fingerId != int.MinValue);
					assignedIndicator[color].text = fingerId.ToString();
				}
			}
		}
	
		public void ShowFingerMiss(int color, int fingerId)
		{
			if (color >= 0 && color < lineOrigins.Length && TryGetFingerPosition(fingerId, out var fingerPos))
			{
				Vector2 screenPos = GetScreenPos(lineOrigins[color]);
				AddLine(color + lineOrigins.Length, screenPos, fingerPos, missColor, Miss);
			}
		}
	
		public void ShowExistsArc(int color, bool exists)
		{
			if (color >= 0 && color < arcExistsIndicator.Length)
			{
				arcExistsIndicator[color].SetActive(exists);
			}
		}
	
		public void ShowFingerHit(int color, int fingerId)
		{
			if (color >= 0 && color < lineOrigins.Length && TryGetFingerPosition(fingerId, out var fingerPos))
			{
				Vector2 screenPos = GetScreenPos(lineOrigins[color]);
				AddLine(color + lineOrigins.Length * 2, screenPos, fingerPos, hitColor, Hit);
			}
		}
	
		private bool TryGetFingerPosition(int fingerId, out Vector2 result)
		{
			result = default;
			if (touches != null)
			{
				foreach (TouchInput touch in touches)
				{
					if (touch.Id == fingerId)
					{
						result = touch.ScreenPos;
						return true;
					}
				}
			}
	
			return false;
		}
	
		private Vector2 GetScreenPos(RectTransform rect)
		{
			Vector3 worldPoint = rect.position;
			return RectTransformUtility.WorldToScreenPoint(uiCamera, worldPoint);
		}
	
		private void DrawLine(Vector2 from, Vector2 to, Color color, string label)
		{
			float fromY = Screen.height - from.y;
			float toY = Screen.height - to.y;
	
			GUIStyle style = new GUIStyle
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 22,
				normal = new GUIStyleState
				{
					textColor = color,
				},
			};
	
			GUIContent content = new GUIContent(label);
			Vector2 size = style.CalcSize(content);
			GUI.Label(
				new Rect(
					(to.x + from.x) * 0.5f - size.x * 0.5f,
					(toY + fromY) * 0.5f - size.y * 0.5f,
					size.x,
					size.y),
				label,
				style);
	
			Matrix4x4 matrix = GUI.matrix;
			GUI.color = color;
	
			float angle = Mathf.Atan2(toY - fromY, to.x - from.x) * 180f / 3.1415927f;
			float length = (float)Math.Sqrt(
				(fromY - toY) * (fromY - toY) + (from.x - to.x) * (from.x - to.x));
			float halfLength = (length - Mathf.Min(
				Mathf.Abs(size.y * length / (toY - fromY)),
				Mathf.Abs(size.x * length / (to.x - from.x)))) * 0.5f;
	
			GUIUtility.RotateAroundPivot(angle, new Vector2(from.x, fromY));
			GUI.DrawTexture(new Rect(from.x, fromY, halfLength, 2f), lineTex);
			GUI.DrawTexture(new Rect(from.x + (length - halfLength), fromY, halfLength, 2f), lineTex);
			GUI.matrix = matrix;
		}
	
		private void AddLine(int id, Vector2 from, Vector2 to, Color color, string content)
		{
			GUILine line = new GUILine
			{
				From = from,
				To = to,
				Color = color,
				Content = content,
				Until = Time.realtimeSinceStartup + 0.1,
			};
	
			if (lineBuffer.ContainsKey(id))
			{
				lineBuffer[id] = line;
			}
			else
			{
				lineBuffer.Add(id, line);
			}
		}
	
		private void Awake()
		{
			lineTex = new Texture2D(1, 1);
		}
	
		private void OnDestroy()
		{
			UnityEngine.Object.Destroy(lineTex);
		}
	
		private void OnGUI()
		{
			foreach (KeyValuePair<int, GUILine> pair in lineBuffer)
			{
				GUILine line = pair.Value;
				if (Time.realtimeSinceStartup <= line.Until)
				{
					DrawLine(line.From, line.To, line.Color, line.Content);
				}
			}
	
			GUIStyle style = new GUIStyle
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 30,
				normal = new GUIStyleState
				{
					textColor = Color.white,
				},
			};
	
			if (touches != null)
			{
				foreach (TouchInput touch in touches)
				{
					GUIContent content = new GUIContent(touch.Id.ToString());
					Vector2 size = style.CalcSize(content);
					GUI.Label(
						new Rect(
							touch.ScreenPos.x,
							Screen.height - touch.ScreenPos.y - 50f,
							size.x,
							size.y),
						content,
						style);
				}
			}
		}
	}
	
}