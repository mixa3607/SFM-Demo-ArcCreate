using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay.GameplayCamera
{
	/// <summary>Camera service contract for loading, querying, and mutating camera events and for driving the gameplay and overlay cameras each frame.</summary>
	public interface ICameraService : ICameraControl
	{
		List<CameraEvent> Events { get; }
	
		void Load(List<CameraEvent> cameras);
	
		void UpdateCamera(int currentTiming);
	
		void AddTiltToCamera(float arcWorldX);
	
		IEnumerable<CameraEvent> FindByTiming(int from, int to);
	
		/// <summary>Enumerates camera events overlapping the timing interval, either fully contained or merely intersecting depending on overlapCompletely.</summary>
		IEnumerable<CameraEvent> FindWithinRange(int from, int to, bool overlapCompletely = true);
	
		void Add(IEnumerable<CameraEvent> events);
	
		void Remove(IEnumerable<CameraEvent> events);
	
		void Change(IEnumerable<CameraEvent> events);
	
		void RemoveTimingGroup(TimingGroup group);
	
		void InsertTimingGroup(TimingGroup group);
	
		void Clear();
	
		void SetPropertiesExternal(float fieldOfView, float tiltFactor);
	
		void SetTransformExternal(Vector3 translation, Quaternion rotation);
	
		/// <summary>Returns the squared distance between the gameplay camera's local position and the given point, used to pick the nearest camera event.</summary>
		float CalculateDepthSquared(Vector3 fromPos);
	}
	
}