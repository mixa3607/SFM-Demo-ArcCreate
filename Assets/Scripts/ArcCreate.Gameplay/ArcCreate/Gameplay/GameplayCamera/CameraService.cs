using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Gameplay.GameplayCamera
{
	/// <summary>Owns the gameplay and overlay cameras and applies camera events up to the current timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class CameraService : MonoBehaviour, ICameraService, ICameraControl
	{
		[SerializeField]
		private Camera backgroundCamera;
	
		[SerializeField]
		private Camera overlayCamera;
	
		[SerializeField]
		private RectTransform backgroundRect;
	
		/// <summary>Smoothed camera tilt in the range produced by UpdateCameraTilt, scaled by the external tilt factor.</summary>
		private float currentTilt;
	
		/// <summary>Accumulated arc world X since the last tilt update, consumed once per UpdateCameraTilt call.</summary>
		private float currentArcPos;
	
		/// <summary>Whether the camera is in the default (non-chart) pose, gating tilt smoothing and resetting the accumulated arc position.</summary>
		private bool isReset;
	
		private List<CameraEvent> events = new List<CameraEvent>();
	
		private float fieldOfViewExternal;
	
		private float tiltFactorExternal;
	
		private Vector3 translationExternal;
	
		private Quaternion rotationExternal;
	
		public Camera GameplayCamera => backgroundCamera;
	
		public Camera UICamera => overlayCamera;
	
		public List<CameraEvent> Events => events;
	
		public bool IsEditorCamera { get; set; }
	
		public Vector3 EditorCameraPosition { get; set; }
	
		public Vector3 EditorCameraRotation { get; set; }
	
		public bool IsOrthographic
		{
			get
			{
				return backgroundCamera.orthographic;
			}
			set
			{
				backgroundCamera.orthographic = value;
				overlayCamera.orthographic = value;
			}
		}
	
		public float OrthographicSize
		{
			get
			{
				return backgroundCamera.orthographicSize;
			}
			set
			{
				backgroundCamera.orthographicSize = value;
				overlayCamera.orthographicSize = value;
			}
		}
	
		public Camera[] RenderingCameras { get; private set; }
	
		private float AspectAdjustment
		{
			get
			{
				float pixelHeight = backgroundCamera.pixelHeight;
				float pixelWidth = backgroundCamera.pixelWidth;
				return (pixelHeight / (pixelWidth * 0.0625f) - 9f) / 3f;
			}
		}
	
		private Vector3 ResetPosition
		{
			get
			{
				float aspect = Mathf.Clamp01(AspectAdjustment);
				return new Vector3(0f, 9f, aspect * -1f + 9f);
			}
		}
	
		private Vector3 ResetRotation
		{
			get
			{
				float aspect = Mathf.Clamp01(AspectAdjustment);
				return new Vector3(aspect * 0.8129997f + 26.565f, 180f, 0f);
			}
		}
	
		private float ResetFOV
		{
			get
			{
				float aspect = Mathf.Clamp01(AspectAdjustment);
				return aspect * 15f + 50f;
			}
		}
	
		public void Load(List<CameraEvent> cameras)
		{
			events = cameras;
			RebuildList();
		}
	
		public void Clear()
		{
			events.Clear();
			isReset = true;
		}
	
		public void Add(IEnumerable<CameraEvent> events)
		{
			this.events.AddRange(events);
			RebuildList();
		}
	
		public void Change(IEnumerable<CameraEvent> events)
		{
			RebuildList();
		}
	
		public void Remove(IEnumerable<CameraEvent> events)
		{
			foreach (CameraEvent cameraEvent in events)
			{
				this.events.Remove(cameraEvent);
			}
	
			isReset = true;
			RebuildList();
		}
	
		public void RemoveTimingGroup(TimingGroup group)
		{
			events.RemoveAll(cameraEvent => cameraEvent.TimingGroup == group.GroupNumber);
			foreach (CameraEvent cameraEvent in events)
			{
				if (cameraEvent.TimingGroup > group.GroupNumber)
				{
					cameraEvent.TimingGroup = cameraEvent.TimingGroup - 1;
					cameraEvent.ResetTimingGroupChangedFrom();
				}
			}
	
			RebuildList();
		}
	
		public void InsertTimingGroup(TimingGroup group)
		{
			foreach (CameraEvent cameraEvent in events)
			{
				if (cameraEvent.TimingGroup >= group.GroupNumber)
				{
					cameraEvent.TimingGroup = cameraEvent.TimingGroup + 1;
					cameraEvent.ResetTimingGroupChangedFrom();
				}
			}
	
			RebuildList();
		}
	
		public IEnumerable<CameraEvent> FindByTiming(int from, int to)
		{
			for (int i = 0; i < events.Count; i++)
			{
				CameraEvent cameraEvent = events[i];
				if (cameraEvent.Timing >= from && cameraEvent.Timing <= to)
				{
					yield return cameraEvent;
				}
			}
		}
	
		public IEnumerable<CameraEvent> FindWithinRange(int from, int to, bool overlapCompletely)
		{
			for (int i = 0; i < events.Count; i++)
			{
				CameraEvent cameraEvent = events[i];
				int endTiming = cameraEvent.Timing + cameraEvent.Duration;
				if (overlapCompletely)
				{
					if (cameraEvent.Timing >= from && endTiming <= to)
					{
						yield return cameraEvent;
					}
				}
				else if (cameraEvent.Timing >= from || endTiming <= to)
				{
					yield return cameraEvent;
				}
			}
		}
	
		public void AddTiltToCamera(float arcWorldX)
		{
			currentArcPos += arcWorldX;
		}
	
		public void SetPropertiesExternal(float fieldOfView, float tiltFactor)
		{
			fieldOfViewExternal = fieldOfView;
			tiltFactorExternal = tiltFactor;
		}
	
		public void SetTransformExternal(Vector3 translation, Quaternion rotation)
		{
			translationExternal = translation;
			rotationExternal = rotation;
		}
	
		public void UpdateCamera(int currentTiming)
		{
			UpdateBackgroundCanvas();
			if (IsEditorCamera)
			{
				backgroundCamera.transform.localPosition = EditorCameraPosition;
				backgroundCamera.transform.localRotation = Quaternion.Euler(EditorCameraRotation);
				return;
			}
	
			Vector3 localPosition = backgroundCamera.transform.localPosition;
			Vector3 resetPosition = ResetPosition;
			Vector3 position = new Vector3(
				resetPosition.x + translationExternal.x,
				resetPosition.y + translationExternal.y,
				resetPosition.z + translationExternal.z);
	
			Vector3 resetPosition2 = ResetPosition;
			Vector3 forward = new Vector3(
				0f - resetPosition2.x,
				-5.5f - resetPosition2.y,
				-20f - resetPosition2.z);
			Vector3 upwards = new Vector3(currentTilt, 1f - currentTilt, 0f);
			Quaternion lookRotation = Quaternion.LookRotation(forward, upwards);
			Quaternion rotation = lookRotation * Quaternion.Inverse(Quaternion.Euler(ResetRotation));
	
			float fieldOfView = ResetFOV + fieldOfViewExternal;
			Vector3 resetRotation = ResetRotation;
			float rotX = resetRotation.x;
			float rotY = resetRotation.y;
			float rotZ = resetRotation.z;
	
			backgroundCamera.fieldOfView = fieldOfView;
			overlayCamera.fieldOfView = fieldOfView;
	
			isReset = true;
			for (int i = 0; i < events.Count; i++)
			{
				CameraEvent cameraEvent = events[i];
				if (cameraEvent.Timing > currentTiming)
				{
					break;
				}
	
				isReset = cameraEvent.IsReset;
				if (isReset)
				{
					Vector3 eventResetPosition = ResetPosition;
					position.x = eventResetPosition.x + translationExternal.x;
					position.y = eventResetPosition.y + translationExternal.y;
					position.z = eventResetPosition.z + translationExternal.z;
	
					Vector3 eventResetRotation = ResetRotation;
					rotX = eventResetRotation.x;
					rotY = eventResetRotation.y;
					rotZ = eventResetRotation.z;
				}
	
				float percent = cameraEvent.PercentAt(currentTiming);
				position.x += -cameraEvent.Move.x * percent / 100f;
				position.y += percent * cameraEvent.Move.y / 100f;
				position.z += percent * cameraEvent.Move.z / 100f;
				rotX += -cameraEvent.Rotate.y * percent;
				rotY += -cameraEvent.Rotate.x * percent;
				rotZ += percent * cameraEvent.Rotate.z;
			}
	
			if (!position.IsNaN() && !new Vector3(rotX, rotY, rotZ).IsNaN())
			{
				backgroundCamera.transform.localPosition = position;
	
				Quaternion finalRotation = rotation * rotationExternal;
				finalRotation *= Quaternion.Euler(0f, 0f, rotZ);
				finalRotation *= Quaternion.Euler(rotX, rotY, 0f);
				backgroundCamera.transform.localRotation = finalRotation;
			}
			else
			{
				backgroundCamera.transform.localPosition = localPosition;
			}
	
			UpdateCameraTilt();
		}
	
		public float CalculateDepthSquared(Vector3 fromPos)
		{
			Vector3 localPosition = backgroundCamera.transform.localPosition;
			float dx = localPosition.x - fromPos.x;
			float dy = localPosition.y - fromPos.y;
			float dz = localPosition.z - fromPos.z;
			return dy * dy + dx * dx + dz * dz;
		}
	
		private void UpdateBackgroundCanvas()
		{
			backgroundRect.pivot = new Vector2(0.5f, Mathf.Clamp01(AspectAdjustment) * -0.37f + 0.87f);
			backgroundRect.anchorMin = new Vector2(0.5f, Mathf.Clamp01(AspectAdjustment) * -0.5f + 1f);
			backgroundRect.anchorMax = new Vector2(0.5f, Mathf.Clamp01(AspectAdjustment) * -0.5f + 1f);
		}
	
		private void UpdateCameraTilt()
		{
			if (isReset)
			{
				float clamped = Mathf.Clamp(currentArcPos / 4.25f, -1f, 1f);
				float target = -clamped * 0.05f;
				float diff = target - currentTilt;
				if (Mathf.Abs(diff) >= 0.001f)
				{
					currentTilt += diff * 6f * Mathf.Min(Time.deltaTime, 0.1f);
				}
				else
				{
					currentTilt = target;
				}
	
				currentTilt = tiltFactorExternal * currentTilt;
				currentArcPos = 0f;
			}
			else
			{
				currentTilt = 0f;
			}
		}
	
		private void RebuildList()
		{
			events.Sort((left, right) => left.CompareTo(right));
		}
	
		private void Awake()
		{
			currentArcPos = 0f;
			isReset = true;
			RenderingCameras = new Camera[2] { backgroundCamera, overlayCamera };
		}
	}
	
}