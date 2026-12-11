using System;
using System.Collections.Generic;
using System.Threading;
using ArcCreate.ChartFormat;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Project
{
	/// <summary>Parses a chart on a background thread and queues the detected format faults for the RawEditor UI to drain each frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class ChartAnalyzer
	{
		/// <summary>Faults produced by the analysis thread; drained on the main thread through CheckQueue.</summary>
		private readonly Queue<ChartFault> faultQueue;
	
		private Thread analysisThread;
	
		public bool IsComplete { get; set; }
	
		public bool HasError { get; set; }
	
		/// <summary>Dequeues the next pending fault, returning false when the queue is empty.</summary>
		public bool CheckQueue(out ChartFault fault)
		{
			if (faultQueue.Count > 0)
			{
				fault = faultQueue.Dequeue();
				return true;
			}
			fault = default(ChartFault);
			return false;
		}
	
		/// <summary>Aborts the in-flight analysis thread without waiting for it to finish.</summary>
		public void Stop()
		{
			if (analysisThread != null)
			{
				analysisThread.Abort();
			}
			analysisThread = null;
		}
	
		public void Start(string chart, string path)
		{
			IsComplete = false;
			HasError = false;
			analysisThread = new Thread(() => Analyze(chart, path));
			analysisThread.Start();
		}
	
		/// <summary>Parses the chart and enqueues warnings for holds shorter than one frame and for notes overlapping in world position at the same timing.</summary>
		private void Analyze(string chart, string path)
		{
			try
			{
				RawEditorFileAccess fileAccess = new RawEditorFileAccess(chart, path);
				ChartReader reader = ChartReaderFactory.GetReader(fileAccess, path);
				Result<ChartFileErrors> result = reader.Parse();
				if (result.IsError)
				{
					foreach (ChartError error in result.Error.Errors)
					{
						faultQueue.Enqueue(new ChartFault
						{
							Severity = Severity.Error,
							LineNumber = error.LineNumber,
							StartCharPos = error.StartPosition,
							Description = error.Reason
						});
					}
				}
				Dictionary<int, List<Vector2>> pointsAtTiming = new Dictionary<int, List<Vector2>>();
				List<RawTimingGroup> timingGroups = reader.TimingGroups;
				foreach (RawEvent chartEvent in reader.Events)
				{
					if (chartEvent == null)
					{
						continue;
					}
					if (chartEvent is RawHold hold)
					{
						if (timingGroups[hold.TimingGroup].NoInput)
						{
							continue;
						}
						if (hold.EndTiming - hold.Timing <= 16.666666f && !timingGroups[hold.TimingGroup].NoInput)
						{
							faultQueue.Enqueue(new ChartFault
							{
								Severity = Severity.Warning,
								LineNumber = Option<int>.Some(hold.Line),
								StartCharPos = Option<int>.Some(hold.CharacterStart),
								Length = Option<int>.None(),
								Description = I18n.S("Format.Warning.HoldTooShort")
							});
						}
						Vector2 holdPosition = new Vector2(ArcFormula.LaneToWorldX(hold.Lane), 0f);
						if (pointsAtTiming.ContainsKey(hold.Timing))
						{
							foreach (Vector2 point in pointsAtTiming[hold.Timing])
							{
								if ((point - holdPosition).sqrMagnitude <= 2f)
								{
									faultQueue.Enqueue(new ChartFault
									{
										Severity = Severity.Warning,
										LineNumber = Option<int>.Some(hold.Line),
										StartCharPos = Option<int>.Some(hold.CharacterStart),
										Length = Option<int>.None(),
										Description = I18n.S("Format.Warning.TapJudgementOverlap")
									});
									break;
								}
							}
							pointsAtTiming[hold.Timing].Add(holdPosition);
						}
						else
						{
							pointsAtTiming.Add(hold.Timing, new List<Vector2> { holdPosition });
						}
					}
					if (chartEvent is RawTap tap)
					{
						if (timingGroups[tap.TimingGroup].NoInput)
						{
							continue;
						}
						Vector2 tapPosition = new Vector2(ArcFormula.LaneToWorldX(tap.Lane), 0f);
						if (pointsAtTiming.ContainsKey(tap.Timing))
						{
							foreach (Vector2 point2 in pointsAtTiming[tap.Timing])
							{
								if ((point2 - tapPosition).sqrMagnitude <= 2f)
								{
									faultQueue.Enqueue(new ChartFault
									{
										Severity = Severity.Warning,
										LineNumber = Option<int>.Some(tap.Line),
										StartCharPos = Option<int>.Some(tap.CharacterStart),
										Length = Option<int>.None(),
										Description = I18n.S("Format.Warning.TapJudgementOverlap")
									});
									break;
								}
							}
							pointsAtTiming[tap.Timing].Add(tapPosition);
						}
						else
						{
							pointsAtTiming.Add(tap.Timing, new List<Vector2> { tapPosition });
						}
					}
					if (chartEvent is RawArc arc)
					{
						if (arc.ArcTaps == null)
						{
							continue;
						}
						foreach (RawArcTap arcTap in arc.ArcTaps)
						{
							if (timingGroups[arcTap.TimingGroup].NoInput)
							{
								continue;
							}
							float t = Mathf.Clamp01((float)(arcTap.Timing - arc.Timing) / (float)(arc.EndTiming - arc.Timing));
							float worldX;
							float worldY;
							if (arc.EndTiming == arc.Timing)
							{
								worldX = ArcFormula.ArcXToWorld((arcTap.Timing > arc.Timing) ? arc.XEnd : arc.XStart);
								worldY = ArcFormula.ArcYToWorld((arcTap.Timing > arc.Timing) ? arc.YEnd : arc.YStart);
							}
							else
							{
								worldX = ArcFormula.ArcXToWorld(ArcFormula.X(arc.XStart, arc.XEnd, t, ArcLineTypeConvert.ToArcLineType(arc.LineType)));
								worldY = ArcFormula.ArcYToWorld(ArcFormula.Y(arc.YStart, arc.YEnd, t, ArcLineTypeConvert.ToArcLineType(arc.LineType)));
							}
							Vector2 arcTapPosition = new Vector2(worldX, worldY);
							if (pointsAtTiming.ContainsKey(arcTap.Timing))
							{
								foreach (Vector2 point3 in pointsAtTiming[arcTap.Timing])
								{
									if ((point3 - arcTapPosition).sqrMagnitude <= 2f)
									{
										faultQueue.Enqueue(new ChartFault
										{
											Severity = Severity.Warning,
											LineNumber = Option<int>.Some(arcTap.Line),
											StartCharPos = Option<int>.Some(arcTap.CharacterStart),
											Length = Option<int>.Some(arcTap.Length),
											Description = I18n.S("Format.Warning.TapJudgementOverlap")
										});
										break;
									}
								}
								pointsAtTiming[arcTap.Timing].Add(arcTapPosition);
							}
							else
							{
								pointsAtTiming.Add(arcTap.Timing, new List<Vector2> { arcTapPosition });
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogError(exception);
			}
			finally
			{
				IsComplete = true;
			}
		}
	
		public ChartAnalyzer()
		{
			faultQueue = new Queue<ChartFault>();
			IsComplete = true;
		}
	}
	
}