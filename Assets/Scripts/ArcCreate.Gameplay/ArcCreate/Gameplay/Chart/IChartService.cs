using System.Collections.Generic;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Chart-loading and gameplay-tick service that fans out to every TimingGroup and signals chart edits, extending IChartControl with lifecycle and query operations.</summary>
	public interface IChartService : IChartControl
	{
		/// <summary>True once LoadChart has built the timing groups and reset audio timing to zero.</summary>
		bool IsLoaded { get; }
	
		void ReloadSkin();
	
		void ResetJudge();
	
		void ReloadBeatline();
	
		IEnumerable<T> FindByTiming<T>(int from, int to) where T : ArcEvent;
	
		IEnumerable<T> FindByEndTiming<T>(int from, int to) where T : LongNote;
	
		void LoadChart(ChartReader chart);
	
		void UpdateChartJudgement(int currentTiming);
	
		void UpdateChartRender(int currentTiming);
	
		void NotifyEdit();
	}
	
}