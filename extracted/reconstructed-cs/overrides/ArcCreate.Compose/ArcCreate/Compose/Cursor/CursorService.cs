using System;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Utility.Extension;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Compose.Cursor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
[EditorScope("Cursor")]
public class CursorService : MonoBehaviour, ICursorService
{
	[SerializeField]
	private Transform verticalPlane;

	[SerializeField]
	private LineRenderer cursorLaneTiming;

	[SerializeField]
	private LineRenderer cursorLaneX;

	[SerializeField]
	private LineRenderer cursorVerticalX;

	[SerializeField]
	private LineRenderer cursorVerticalY;

	[SerializeField]
	private Camera editorCamera;

	[SerializeField]
	private RectTransform gameplayViewport;

	private bool isCursorAboveViewport;

	private bool isLaneCursorEnabled;

	private bool isHittingLane;

	private bool isHittingVertical;

	private int selectingTiming;

	private int selectingLane;

	private Vector2 selectingVerticalPoint;

	private Vector3 cursorWorldPosition;

	private int showVerticalAtTiming;

	public bool EnableLaneCursor
	{
		get
		{
			return isLaneCursorEnabled;
		}
		set
		{
			isLaneCursorEnabled = value;
		}
	}

	public int CursorTiming => selectingTiming;

	public int CursorLane => selectingLane;

	public bool IsHittingLane => isHittingLane;

	public bool IsCursorAboveViewport => isCursorAboveViewport;

	public Vector3 CursorWorldPosition => cursorWorldPosition;

	public async UniTask<(bool, int)> RequestTimingSelection(SubAction confirm, SubAction cancel, Action<int> update = null, Func<int, bool> constraint = null)
	{
		isLaneCursorEnabled = true;
		(bool, int) result = await RequestValue(confirm, cancel, () => selectingTiming, update, constraint);
		isLaneCursorEnabled = false;
		return result;
	}

	public async UniTask<(bool, int)> RequestLaneSelection(SubAction confirm, SubAction cancel, Action<int> update = null, Func<int, bool> constraint = null)
	{
		isLaneCursorEnabled = true;
		(bool, int) result = await RequestValue(confirm, cancel, () => selectingLane, update, (int lane) =>
		{
			if (constraint != null && !constraint(lane))
			{
				return false;
			}

			return (float)lane >= ArcCreate.Gameplay.Values.LaneFrom
				&& (float)lane <= ArcCreate.Gameplay.Values.LaneTo;
		});
		isLaneCursorEnabled = false;
		return result;
	}

	public async UniTask<(bool, Vector2)> RequestVerticalSelection(SubAction confirm, SubAction cancel, int showVerticalAtTiming, Action<Vector2> update = null, Func<Vector2, bool> constraint = null)
	{
		this.showVerticalAtTiming = showVerticalAtTiming;
		verticalPlane.gameObject.SetActive(value: true);
		(bool wasSuccessful, Vector2 point) result = await RequestValue(confirm, cancel, () => selectingVerticalPoint, update, constraint);
		verticalPlane.gameObject.SetActive(value: false);
		return result;
	}

	public void ForceUpdateLaneCursor()
	{
		Camera gameplayCamera = Services.Gameplay.Camera.GameplayCamera;
		Vector3 mousePosition = Input.mousePosition;
		Ray ray = gameplayCamera.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0f));
		bool flag = RaycastToLanePlane(ray, out Vector3 hit);
		isHittingLane = flag && isLaneCursorEnabled;
		if (flag)
		{
			AlignLaneCursor(hit);
		}
	}

	private void Update()
	{
		if (Services.Gameplay == null || !Services.Gameplay.IsLoaded)
		{
			return;
		}

		Camera gameplayCamera = Services.Gameplay.Camera.GameplayCamera;
		Vector3 mousePosition = Input.mousePosition;
		isCursorAboveViewport = !Dialog.IsAnyOpen
			&& RectTransformUtility.RectangleContainsScreenPoint(gameplayViewport, mousePosition, editorCamera);
		if (!isCursorAboveViewport)
		{
			return;
		}

		Ray ray = gameplayCamera.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0f));
		bool verticalPlaneActive = verticalPlane.gameObject.activeInHierarchy;
		bool laneHit = RaycastToLanePlane(ray, out Vector3 lanePoint);
		bool verticalHit = RaycastToVerticalPlane(ray, out Vector3 verticalPoint);
		isHittingVertical = verticalHit;
		isHittingLane = laneHit && isLaneCursorEnabled;

		if (isCursorAboveViewport)
		{
			CheckScroll();
		}

		if (!verticalPlaneActive && isHittingLane)
		{
			AlignLaneCursor(lanePoint);
		}
		else
		{
			DisableLaneCursor();
			if (verticalPlaneActive && isHittingVertical)
			{
				AlignVerticalCursor(verticalPoint);
				UpdateVerticalZPosition();
				return;
			}
		}

		DisableVerticalCursor();
		if (!verticalPlaneActive)
		{
			return;
		}

		UpdateVerticalZPosition();
	}

	private void CheckScroll()
	{
		Vector2 mouseScrollDelta = Input.mouseScrollDelta;
		if (mouseScrollDelta.y == 0f)
		{
			return;
		}

		if (Mathf.Abs(mouseScrollDelta.y) < Settings.TrackScrollThreshold.Value)
		{
			return;
		}

		IAudioControl audio = Services.Gameplay.Audio;
		int chartTiming = audio.ChartTiming;
		int newTiming = ((Settings.ScrollSensitivityVertical.Value * mouseScrollDelta.y > 0f)
			? Services.Grid.MoveTimingForward(chartTiming)
			: Services.Grid.MoveTimingBackward(chartTiming));

		int maxMovement = Settings.TrackScrollMaxMovement.Value;
		newTiming = Mathf.Clamp(newTiming, chartTiming - maxMovement, chartTiming + maxMovement);
		audio.ChartTiming = newTiming;
	}

	private void AlignLaneCursor(Vector3 hit)
	{
		cursorLaneTiming.gameObject.SetActive(value: true);
		cursorLaneX.gameObject.SetActive(value: true);

		TimingGroup timingGroup = Services.Gameplay.Chart.GetTimingGroup(Values.EditingTimingGroup.Value);
		int timing = timingGroup.GetTimingFromZPosition(hit.z);
		selectingTiming = Services.Grid.SnapTimingToGridIfGridIsEnabled(timing);
		double floorPosition = timingGroup.GetFloorPositionFromCurrent(selectingTiming);
		float z = ArcFormula.FloorPositionToZ(floorPosition, timingGroup.GroupProperties);

		cursorLaneTiming.DrawLine(new Vector3(Values.LaneFromX, 0f, z), new Vector3(Values.LaneToX, 0f, z));
		cursorLaneX.DrawLine(new Vector3(hit.x, 0f, 53.5f), new Vector3(hit.x, 0f, -100f));

		selectingLane = ArcFormula.WorldXToLane(hit.x);
		cursorWorldPosition.z = z;
		cursorWorldPosition.x = hit.x;
	}

	private void DisableLaneCursor()
	{
		cursorLaneTiming.gameObject.SetActive(value: false);
		cursorLaneX.gameObject.SetActive(value: false);
	}

	private void AlignVerticalCursor(Vector3 hit)
	{
		cursorVerticalX.gameObject.SetActive(value: true);
		cursorVerticalY.gameObject.SetActive(value: true);

		Vector2 snapped = Services.Grid.SnapPointToGridIfEnabled(new Vector2(hit.x, hit.y));
		float scaleY = verticalPlane.localScale.y;

		selectingVerticalPoint.x = ArcFormula.WorldXToArc(snapped.x);
		selectingVerticalPoint.y = ArcFormula.WorldYToArc(snapped.y);
		selectingVerticalPoint.x = Mathf.Round(selectingVerticalPoint.x * 1000f) / 1000f;
		selectingVerticalPoint.y = Mathf.Round(selectingVerticalPoint.y * 1000f) / 1000f;

		float y = snapped.y;
		if (scaleY > Mathf.Epsilon)
		{
			y = snapped.y / scaleY;
		}

		(float xMin, float yMin, float xMax, float yMax) = Services.Grid.GetVerticalGridBound();
		cursorVerticalX.DrawLine(new Vector3(snapped.x, yMin, 0f), new Vector3(snapped.x, yMax, 0f));
		cursorVerticalY.DrawLine(new Vector3(xMin, y, 0f), new Vector3(xMax, y, 0f));

		cursorWorldPosition.x = snapped.x;
		cursorWorldPosition.y = y;
		cursorWorldPosition.z = hit.z;
	}

	private void DisableVerticalCursor()
	{
		cursorVerticalX.gameObject.SetActive(value: false);
		cursorVerticalY.gameObject.SetActive(value: false);
	}

	private void UpdateVerticalZPosition()
	{
		TimingGroup timingGroup = Services.Gameplay.Chart.GetTimingGroup(Values.EditingTimingGroup.Value);
		double floorPosition = timingGroup.GetFloorPositionFromCurrent(showVerticalAtTiming);
		float z = ArcFormula.FloorPositionToZ(floorPosition, timingGroup.GroupProperties);

		Vector3 localPosition = verticalPlane.localPosition;
		localPosition.z = z;
		verticalPlane.localPosition = localPosition;
	}

	private async UniTask<(bool, T)> RequestValue<T>(SubAction confirm, SubAction cancel, Func<T> selector, Action<T> update = null, Func<T, bool> constraint = null)
	{
		T result = default;
		bool resultSet = false;
		while (true)
		{
			T selected = selector();
			if (constraint == null || constraint(selected))
			{
				result = selected;
				resultSet = true;
				update?.Invoke(selected);
			}

			if (confirm.WasExecuted && isCursorAboveViewport)
			{
				return (resultSet, result);
			}

			if (cancel.WasExecuted)
			{
				return (false, result);
			}

			await UniTask.NextFrame();
		}
	}

	private bool RaycastToLanePlane(Ray ray, out Vector3 hit)
	{
		float t = -ray.origin.y / ray.direction.y;
		hit = new Vector3(
			ray.origin.x + ray.direction.x * t,
			ray.origin.y + ray.direction.y * t,
			ray.origin.z + ray.direction.z * t);

		(float xMin, float zMin, float xMax, float zMax) = Services.Grid.GetTimingGridBound();
		return hit.x >= xMin && hit.x <= xMax && hit.z >= zMin && hit.z <= zMax;
	}

	private bool RaycastToVerticalPlane(Ray ray, out Vector3 hit)
	{
		float t = (verticalPlane.transform.position.z - ray.origin.z) / ray.direction.z;
		hit = new Vector3(
			ray.origin.x + ray.direction.x * t,
			ray.origin.y + ray.direction.y * t,
			ray.origin.z + ray.direction.z * t);

		(float xMin, float yMin, float xMax, float yMax) = Services.Grid.GetVerticalGridBound();
		return hit.x >= xMin && hit.x <= xMax && hit.y >= yMin && hit.y <= yMax;
	}
}
