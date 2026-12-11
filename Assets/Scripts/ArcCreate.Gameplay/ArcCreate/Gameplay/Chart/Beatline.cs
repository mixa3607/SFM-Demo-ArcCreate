using UnityEngine;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Playfield beatline marker at a fixed timing/floor position within a TimingGroup, rendered through a pooled BeatlineBehaviour managed by BeatlineDisplay.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class Beatline
	{
		/// <summary>Pooled view behaviour currently bound to this beatline, or null while it is unrendered.</summary>
		private BeatlineBehaviour instance;
	
		/// <summary>Chart time in milliseconds at which this beatline occurs.</summary>
		private readonly int timing;
	
		/// <summary>Timing group supplying BPM/floor-position data for Z conversion of this beatline.</summary>
		private readonly TimingGroup timingGroup;
	
		/// <summary>Precomputed floor position along the chart, used to cull and scroll beatlines relative to the current view.</summary>
		private readonly double floorPosition;
	
		/// <summary>Base sprite thickness scaled by ArcFormula.CalculateBeatlineSizeScalar when positioning the instance.</summary>
		private readonly float thickness;
	
		/// <summary>Color forwarded to the bound behaviour's sprite renderer on every update.</summary>
		private readonly Color color;
	
		public int Timing => timing;
	
		/// <summary>True while a BeatlineBehaviour from the pool is currently bound to this beatline.</summary>
		public bool IsAssignedInstance => instance != null;
	
		public double FloorPosition => floorPosition;
	
		public Color Color => color;
	
		public Beatline(int timing, TimingGroup timingGroup, double floorPosition, float thickness, Color color)
		{
			this.floorPosition = floorPosition;
			this.timing = timing;
			this.color = color;
			this.timingGroup = timingGroup;
			this.thickness = thickness;
		}
	
		/// <summary>Binds a behaviour obtained from the shared beatline pool to this beatline.</summary>
		public void AssignInstance(BeatlineBehaviour behaviour)
		{
			instance = behaviour;
		}
	
		/// <summary>Unbinds and returns the current behaviour so BeatlineDisplay can return it to the pool.</summary>
		public BeatlineBehaviour RevokeInstance()
		{
			BeatlineBehaviour result = instance;
			instance = null;
			return result;
		}
	
		/// <summary>Repositions the bound behaviour along Z relative to the given camera floor position and rescales its height from chart thickness.</summary>
		public void UpdateInstance(double floorPosition)
		{
			if (instance != null)
			{
				float z = ArcFormula.FloorPositionToZ(this.floorPosition - floorPosition, timingGroup);
				instance.transform.localPosition = new Vector3(0f, 0f, z);
				float x = instance.transform.localScale.x;
				float y = ArcFormula.CalculateBeatlineSizeScalar(thickness, z);
				instance.transform.localScale = new Vector3(x, y, 1f);
			}
			instance.SetColor(color);
		}
	}
	
}