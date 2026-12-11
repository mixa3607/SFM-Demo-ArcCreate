using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ArcCreate.ChartFormat
{
	/// <summary>Serializes chart timing groups and their events into Arcaea .aff text format for export.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class AffChartFileWriter : IChartFileWriter
	{
		private StreamWriter stream;
	
		public void Write(StreamWriter stream, int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
		{
			this.stream = stream;
			StartWritingToStream(audioOffset, density, groups);
			this.stream.Close();
		}
	
		public string WriteToString(int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
		{
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			stream = streamWriter;
			StartWritingToStream(audioOffset, density, groups);
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream);
			string result = streamReader.ReadToEnd();
			memoryStream.Close();
			return result;
		}
	
		private void StartWritingToStream(int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
		{
			bool isFirstGroup = true;
			foreach ((RawTimingGroup properties, IEnumerable<RawEvent> events) group in groups)
			{
				if (isFirstGroup)
				{
					WriteChartSettings(audioOffset, density);
				}
				else
				{
					WriteTimingGroupStart(group.properties);
				}
				foreach (RawEvent affEvent in group.events)
				{
					WriteEvent(affEvent, !isFirstGroup);
				}
				if (!isFirstGroup)
				{
					WriteTimingGroupEnd();
				}
				isFirstGroup = false;
			}
			stream.Flush();
		}
	
		private void WriteChartSettings(int audioOffset, float density)
		{
			stream.WriteLine(string.Format("AudioOffset:{0}", audioOffset));
			if (!Mathf.Approximately(density, 1f))
			{
				stream.WriteLine(string.Format("TimingPointDensityFactor:{0:f1}", density));
			}
			stream.WriteLine("-");
			stream.Flush();
		}
	
		/// <summary>Writes a single AFF event line, dispatching on RawEvent.Type and indenting events inside timing groups.</summary>
		private void WriteEvent(RawEvent affEvent, bool doesIndent = false)
		{
			string indent = (doesIndent ? "  " : "");
			switch (affEvent.Type)
			{
			case RawEventType.Timing:
			{
				RawTiming rawTiming = (RawTiming)affEvent;
				stream.WriteLine(string.Format("{0}timing({1},{2:f2},{3:f2});", indent, rawTiming.Timing, rawTiming.Bpm, rawTiming.Divisor));
				break;
			}
			case RawEventType.Tap:
			{
				RawTap rawTap = (RawTap)affEvent;
				if (HasDecimal(rawTap.Lane))
				{
					stream.WriteLine(string.Format("{0}({1},{2:f3});", indent, rawTap.Timing, rawTap.Lane));
				}
				else
				{
					stream.WriteLine(string.Format("{0}({1},{2:N0});", indent, rawTap.Timing, rawTap.Lane));
				}
				break;
			}
			case RawEventType.Hold:
			{
				RawHold rawHold = (RawHold)affEvent;
				if (HasDecimal(rawHold.Lane))
				{
					stream.WriteLine(string.Format("{0}hold({1},{2},{3:f3});", indent, rawHold.Timing, rawHold.EndTiming, rawHold.Lane));
				}
				else
				{
					stream.WriteLine(string.Format("{0}hold({1},{2},{3:N0});", indent, rawHold.Timing, rawHold.EndTiming, rawHold.Lane));
				}
				break;
			}
			case RawEventType.Arc:
			{
				RawArc rawArc = (RawArc)affEvent;
				string arcText = string.Format("{0}arc({1},{2},{3:f2},{4:f2},", indent, rawArc.Timing, rawArc.EndTiming, rawArc.XStart, rawArc.XEnd);
				arcText += string.Format("{0},{1:f2},{2:f2},", rawArc.LineType, rawArc.YStart, rawArc.YEnd);
				arcText += string.Format("{0},{1},{2}", rawArc.Color, rawArc.Sfx ?? "none", rawArc.IsTrace ? "true" : "false");
				if (Mathf.Approximately(rawArc.ArcResolutionMultiplier, 1f))
				{
					arcText += ")";
				}
				else
				{
					arcText += string.Format(",{0:f2})", rawArc.ArcResolutionMultiplier);
				}
				if (rawArc.ArcTaps != null && rawArc.ArcTaps.Count != 0)
				{
					arcText += "[";
					for (int i = 0; i < rawArc.ArcTaps.Count; i++)
					{
						RawArcTap rawArcTap = rawArc.ArcTaps[i];
						if (rawArcTap.Width == 1f)
						{
							arcText += string.Format("arctap({0})", rawArcTap.Timing);
						}
						else
						{
							arcText += string.Format("arctap({0},{1:f2})", rawArcTap.Timing, rawArcTap.Width);
						}
						if (i != rawArc.ArcTaps.Count - 1)
						{
							arcText += ",";
						}
					}
					arcText += "]";
				}
				arcText += ";";
				stream.WriteLine(arcText);
				break;
			}
			case RawEventType.Camera:
			{
				RawCamera rawCamera = (RawCamera)affEvent;
				string cameraText = string.Format("{0}camera({1},{2:f2},{3:f2},{4:f2},", indent, rawCamera.Timing, rawCamera.Move.x, rawCamera.Move.y, rawCamera.Move.z);
				cameraText += string.Format("{0:f2},{1:f2},{2:f2},", rawCamera.Rotate.x, rawCamera.Rotate.y, rawCamera.Rotate.z);
				cameraText += string.Format("{0},{1});", rawCamera.CameraType, rawCamera.Duration);
				stream.WriteLine(cameraText);
				break;
			}
			case RawEventType.SceneControl:
			{
				RawSceneControl rawSceneControl = (RawSceneControl)affEvent;
				List<object> arguments = rawSceneControl.Arguments;
				if (arguments.Count != 0)
				{
					string argumentsText = ",";
					foreach (object argument in arguments)
					{
						if (argument == null)
						{
							continue;
						}
						if (argument is string stringArgument)
						{
							argumentsText = string.Concat(argumentsText, "\"", stringArgument.Replace("\"", "\\\""), "\",");
						}
						else if (argument is float floatArgument)
						{
							argumentsText = string.Concat(argumentsText, floatArgument.ToString("G"), ",");
						}
					}
					argumentsText = argumentsText.Remove(argumentsText.Length - 1);
					stream.WriteLine(string.Format("{0}scenecontrol({1},{2}{3});", indent, rawSceneControl.Timing, rawSceneControl.SceneControlTypeName, argumentsText));
				}
				else
				{
					stream.WriteLine(string.Format("{0}scenecontrol({1},{2});", indent, rawSceneControl.Timing, rawSceneControl.SceneControlTypeName));
				}
				break;
			}
			case RawEventType.Include:
			{
				RawInclude rawInclude = (RawInclude)affEvent;
				stream.WriteLine(string.Concat(indent, "include(", rawInclude.File, ");"));
				break;
			}
			case RawEventType.Fragment:
			{
				RawFragment rawFragment = (RawFragment)affEvent;
				stream.WriteLine(string.Format("{0}fragment({1},{2});", indent, rawFragment.Timing, rawFragment.File));
				break;
			}
			}
			stream.Flush();
		}
	
		private void WriteTimingGroupStart(RawTimingGroup properties)
		{
			stream.WriteLine("timinggroup(" + properties.ToString() + "){");
			stream.Flush();
		}
	
		private void WriteTimingGroupEnd()
		{
			stream.WriteLine("};");
			stream.Flush();
		}
	
		/// <summary>Determines whether a lane or timing value has a fractional part, choosing between fixed-decimal and integer AFF formatting.</summary>
		private bool HasDecimal(float value, float epsilon = 0.001f)
		{
			return Mathf.Abs(value % 1f) > epsilon;
		}
	}
	
}