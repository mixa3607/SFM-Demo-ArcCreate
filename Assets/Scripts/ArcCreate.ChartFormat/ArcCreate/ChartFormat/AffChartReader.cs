using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.Utility.Parser;
using UnityEngine;

namespace ArcCreate.ChartFormat
{
	/// <summary>ChartReader implementation that parses AFF-format chart lines into raw events, includes, and fragments, tracking timing groups.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class AffChartReader : ChartReader
	{
		public AffChartReader(IFileAccessWrapper fileAccess, string relativeDirectory, string fullPath, string filename)
			: base(fileAccess, relativeDirectory, fullPath, filename)
		{
			TotalTimingGroup = 1;
			Filename = filename;
			FileAccess = fileAccess;
			RelativeDirectory = relativeDirectory;
			FullPath = fullPath;
			TimingPointDensity = 1f;
			AudioOffset = 0;
		}
	
		public override Result<ChartError> ParseLine(string line, string path, int lineNumber)
		{
			if (line.StartsWith("("))
			{
				Result<RawTap, ChartError> result = ParseTap(line, lineNumber);
				if (!result.TryUnwrap(out RawTap tap, out ChartError error))
				{
					return error;
				}
				Events.Add(tap);
			}
			else if (line.StartsWith("timing("))
			{
				Result<RawTiming, ChartError> result = ParseTiming(line, lineNumber);
				if (!result.TryUnwrap(out RawTiming timing, out ChartError error))
				{
					return error;
				}
				Events.Add(timing);
			}
			else if (line.StartsWith("hold("))
			{
				Result<RawHold, ChartError> result = ParseHold(line, lineNumber);
				if (!result.TryUnwrap(out RawHold hold, out ChartError error))
				{
					return error;
				}
				Events.Add(hold);
			}
			else if (line.StartsWith("arc("))
			{
				Result<RawArc, ChartError> result = ParseArc(line, lineNumber);
				if (!result.TryUnwrap(out RawArc arc, out ChartError error))
				{
					return error;
				}
				Events.Add(arc);
			}
			else if (line.StartsWith("camera("))
			{
				Result<RawCamera, ChartError> result = ParseCamera(line, lineNumber);
				if (!result.TryUnwrap(out RawCamera camera, out ChartError error))
				{
					return error;
				}
				Events.Add(camera);
			}
			else if (line.StartsWith("scenecontrol("))
			{
				Result<RawSceneControl, ChartError> result = ParseSceneControl(line, lineNumber);
				if (!result.TryUnwrap(out RawSceneControl sceneControl, out ChartError error))
				{
					return error;
				}
				Events.Add(sceneControl);
			}
			else if (line.StartsWith("timinggroup("))
			{
				CurrentTimingGroup = TotalTimingGroup;
				TotalTimingGroup = TotalTimingGroup + 1;
				Result<RawTimingGroup, ChartError> result = ParseTimingGroup(line, lineNumber, Filename);
				if (!result.TryUnwrap(out RawTimingGroup timingGroup, out ChartError error))
				{
					return error;
				}
				TimingGroups.Add(timingGroup);
				return Result<ChartError>.Ok();
			}
			else if (line.StartsWith("include("))
			{
				Result<string, ChartError> result = ParseInclude(line, lineNumber);
				if (!result.TryUnwrap(out string file, out ChartError error))
				{
					return error;
				}
				string includePathKey = SwitchFileName(FullPath, file);
				if (AllIncludes.Contains(includePathKey))
				{
					return ChartError.Property(line, lineNumber, RawEventType.Include, Option<int>.Some(0), Option<int>.Some(line.Length), ChartError.Kind.IncludeReferencedMultipleTimes);
				}
				if (AllFragments.Contains(includePathKey))
				{
					return ChartError.Property(line, lineNumber, RawEventType.Fragment, Option<int>.Some(0), Option<int>.Some(line.Length), ChartError.Kind.IncludeAReferencedFragment);
				}
				Result<ChartFileErrors> addResult = AddInclude(file);
				if (addResult.IsError)
				{
					return ChartError.ReferencedFile(line, lineNumber, RawEventType.Include, addResult.Error);
				}
			}
			else if (line.StartsWith("fragment("))
			{
				Result<RawFragment, ChartError> result = ParseFragment(line, lineNumber);
				if (!result.TryUnwrap(out RawFragment fragment, out ChartError error))
				{
					return error;
				}
				string fragmentPathKey = SwitchFileName(FullPath, fragment.File);
				if (AllIncludes.Contains(fragmentPathKey))
				{
					return ChartError.Property(line, lineNumber, RawEventType.Fragment, Option<int>.Some(0), Option<int>.Some(line.Length), ChartError.Kind.IncludeReferencedMultipleTimes);
				}
				Result<ChartFileErrors> addResult = AddFragment(fragment.Timing, fragment.File);
				if (addResult.IsError)
				{
					return ChartError.ReferencedFile(line, lineNumber, RawEventType.Fragment, addResult.Error);
				}
			}
			else if (line.StartsWith("};"))
			{
				CurrentTimingGroup = 0;
				return Result<ChartError>.Ok();
			}
	
			return Result<ChartError>.Ok();
		}
	
		public override Result<ChartError> ParseHeaderLine(string line, int lineNumber, string path, out bool endOfHeader)
		{
			endOfHeader = line == "-";
			if (endOfHeader)
			{
				return Result<ChartError>.Ok();
			}
	
			StringParser stringParser = new StringParser(line);
			Result<TextSpan<string>, ParsingError> result = stringParser.ReadString(":");
			if (!result.TryUnwrap(out TextSpan<string> value, out ParsingError error))
			{
				return ChartError.Parsing(line, lineNumber, RawEventType.Header, error);
			}
	
			if ((string)value == "AudioOffset")
			{
				Result<TextSpan<int>, ParsingError> offsetResult = stringParser.ReadInt(null);
				if (!offsetResult.TryUnwrap(out TextSpan<int> offset, out error))
				{
					return ChartError.Parsing(line, lineNumber, RawEventType.Header, error);
				}
				AudioOffset = offset.Value;
				return Result<ChartError>.Ok();
			}
	
			if ((string)value == "TimingPointDensityFactor" || (string)value == "TimingPointsDensityFactor")
			{
				Result<TextSpan<float>, ParsingError> densityResult = stringParser.ReadFloat(null);
				if (!densityResult.TryUnwrap(out TextSpan<float> density, out error))
				{
					return ChartError.Parsing(line, lineNumber, RawEventType.Header, error);
				}
				TimingPointDensity = density.Value;
				return Result<ChartError>.Ok();
			}
	
			return ChartError.Property(line, lineNumber, RawEventType.Header, 0, line.Length, ChartError.Kind.InvalidHeader);
		}
	
		public override Result<ChartError> FinalValidity()
		{
			Result<ChartError> result = base.FinalValidity();
			if (result.IsError)
			{
				return result;
			}
			if (CurrentTimingGroup != 0)
			{
				return ChartError.Format(RawEventType.TimingGroup, ChartError.Kind.TimingGroupPairInvalid);
			}
			return Result<ChartError>.Ok();
		}
	
		private RawEventType DetermineType(string line)
		{
			if (line.StartsWith("("))
			{
				return RawEventType.Tap;
			}
			if (line.StartsWith("timing("))
			{
				return RawEventType.Timing;
			}
			if (line.StartsWith("hold("))
			{
				return RawEventType.Hold;
			}
			if (line.StartsWith("arc("))
			{
				return RawEventType.Arc;
			}
			if (line.StartsWith("camera("))
			{
				return RawEventType.Camera;
			}
			if (line.StartsWith("scenecontrol("))
			{
				return RawEventType.SceneControl;
			}
			if (line.StartsWith("timinggroup("))
			{
				return RawEventType.TimingGroup;
			}
			if (line.StartsWith("include("))
			{
				return RawEventType.Include;
			}
			if (line.StartsWith("fragment("))
			{
				return RawEventType.Fragment;
			}
			if (line.StartsWith("};"))
			{
				return RawEventType.TimingGroupEnd;
			}
			return RawEventType.Unknown;
		}
	
		private Result<ChartFileErrors> AddInclude(string file)
		{
			AllIncludes.Add(Path.Combine(Path.GetDirectoryName(FullPath), file));
			Events.Add(new RawInclude
			{
				Timing = 0,
				Type = RawEventType.Include,
				TimingGroup = CurrentTimingGroup,
				File = file,
			});
	
			ChartReader reader = ChartReaderFactory.GetReader(FileAccess, FullPath, file);
			reader.BlockReferences(AllIncludes, AllFragments);
			Result<ChartFileErrors> result = reader.Parse();
			if (result.IsError)
			{
				return result.Error;
			}
	
			foreach (RawTimingGroup timingGroup in reader.TimingGroups)
			{
				timingGroup.Editable = true;
				timingGroup.File = Path.Combine(RelativeDirectory, timingGroup.File);
			}
			References.Add(reader);
			return Result<ChartFileErrors>.Ok();
		}
	
		private Result<ChartFileErrors> AddFragment(int timing, string file)
		{
			AllFragments.Add(Path.Combine(Path.GetDirectoryName(FullPath), file));
			Events.Add(new RawFragment
			{
				Timing = timing,
				Type = RawEventType.Fragment,
				TimingGroup = CurrentTimingGroup,
				File = file,
			});
	
			ChartReader reader = ChartReaderFactory.GetReader(FileAccess, FullPath, file);
			reader.BlockReferences(AllIncludes, AllFragments);
			Result<ChartFileErrors> result = reader.Parse();
			if (result.IsError)
			{
				return result.Error;
			}
	
			foreach (RawTimingGroup timingGroup in reader.TimingGroups)
			{
				timingGroup.Editable = false;
				timingGroup.File = Path.Combine(RelativeDirectory, timingGroup.File);
			}
			foreach (RawEvent rawEvent in reader.Events)
			{
				if (!(rawEvent is RawTiming rawTiming && rawTiming.Timing == 0))
				{
					rawEvent.Timing += timing;
				}
				if (rawEvent is RawHold rawHold)
				{
					rawHold.EndTiming += timing;
				}
				if (rawEvent is RawArc rawArc)
				{
					rawArc.EndTiming += timing;
				}
			}
			References.Add(reader);
			return Result<ChartFileErrors>.Ok();
		}
	
		public Result<RawTiming, ChartError> ParseTiming(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("timing(".Length);
			Result<TextSpan<int>, ParsingError> result = stringParser.ReadInt(",");
			if (result.TryUnwrap(out TextSpan<int> timing, out ParsingError error))
			{
				Result<TextSpan<float>, ParsingError> bpmResult = stringParser.ReadFloat(",");
				if (bpmResult.TryUnwrap(out TextSpan<float> bpm, out error))
				{
					Result<TextSpan<float>, ParsingError> divisorResult = stringParser.ReadFloat(")");
					if (divisorResult.TryUnwrap(out TextSpan<float> divisor, out error))
					{
						if (divisor.Value < 0f)
						{
							return ChartError.Property(line, lineNumber, RawEventType.Timing, divisor.StartPos, divisor.Length, ChartError.Kind.DivisorNegative);
						}
						return new RawTiming
						{
							Timing = timing.Value,
							Bpm = bpm.Value,
							Divisor = divisor.Value,
							Type = RawEventType.Timing,
							TimingGroup = CurrentTimingGroup,
							Line = lineNumber,
						};
					}
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.Timing, error);
		}
	
		public Result<RawTap, ChartError> ParseTap(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip(1);
			Result<TextSpan<int>, ParsingError> result = stringParser.ReadInt(",");
			if (result.TryUnwrap(out TextSpan<int> timing, out ParsingError error))
			{
				Result<TextSpan<float>, ParsingError> laneResult = stringParser.ReadFloat(")");
				if (laneResult.TryUnwrap(out TextSpan<float> lane, out error))
				{
					return new RawTap
					{
						Timing = timing.Value,
						Lane = lane.Value,
						Type = RawEventType.Tap,
						TimingGroup = CurrentTimingGroup,
						Line = lineNumber,
					};
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.Tap, error);
		}
	
		public Result<RawHold, ChartError> ParseHold(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("hold(".Length);
			Result<TextSpan<int>, ParsingError> result = stringParser.ReadInt(",");
			if (result.TryUnwrap(out TextSpan<int> timing, out ParsingError error))
			{
				Result<TextSpan<int>, ParsingError> endTimingResult = stringParser.ReadInt(",");
				if (endTimingResult.TryUnwrap(out TextSpan<int> endTiming, out error))
				{
					Result<TextSpan<float>, ParsingError> laneResult = stringParser.ReadFloat(")");
					if (laneResult.TryUnwrap(out TextSpan<float> lane, out error))
					{
						if (endTiming.Value > timing.Value)
						{
							return new RawHold
							{
								Timing = timing.Value,
								EndTiming = endTiming.Value,
								Lane = lane.Value,
								Type = RawEventType.Hold,
								TimingGroup = CurrentTimingGroup,
								Line = lineNumber,
							};
						}
						Option<int> startPosition = timing.StartPos;
						Option<int> length = endTiming.StartPos + endTiming.Length - timing.StartPos;
						ChartError.Kind kind = (endTiming.Value == timing.Value) ? ChartError.Kind.DurationZero : ChartError.Kind.DurationNegative;
						return ChartError.Property(line, lineNumber, RawEventType.Hold, startPosition, length, kind);
					}
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.Hold, error);
		}
	
		public Result<RawArc, ChartError> ParseArc(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("arc(".Length);
			Result<TextSpan<string>, ParsingError> result = stringParser.ReadString(")");
			if (result.TryUnwrap(out TextSpan<string> value, out ParsingError error))
			{
				StringParser parser = new StringParser((string)value);
				Result<TextSpan<int>, ParsingError> startTimingResult = parser.ReadInt(",");
				if (startTimingResult.TryUnwrap(out TextSpan<int> startTiming, out error))
				{
					Result<TextSpan<int>, ParsingError> endTimingResult = parser.ReadInt(",");
					if (endTimingResult.TryUnwrap(out TextSpan<int> endTiming, out error))
					{
						Result<TextSpan<float>, ParsingError> xStartResult = parser.ReadFloat(",");
						if (xStartResult.TryUnwrap(out TextSpan<float> xStart, out error))
						{
							Result<TextSpan<float>, ParsingError> xEndResult = parser.ReadFloat(",");
							if (xEndResult.TryUnwrap(out TextSpan<float> xEnd, out error))
							{
								Result<TextSpan<string>, ParsingError> lineTypeResult = parser.ReadString(",");
								if (lineTypeResult.TryUnwrap(out TextSpan<string> lineType, out error))
								{
									Result<TextSpan<float>, ParsingError> yStartResult = parser.ReadFloat(",");
									if (yStartResult.TryUnwrap(out TextSpan<float> yStart, out error))
									{
										Result<TextSpan<float>, ParsingError> yEndResult = parser.ReadFloat(",");
										if (yEndResult.TryUnwrap(out TextSpan<float> yEnd, out error))
										{
											Result<TextSpan<int>, ParsingError> colorResult = parser.ReadInt(",");
											if (colorResult.TryUnwrap(out TextSpan<int> color, out error))
											{
												Result<TextSpan<string>, ParsingError> sfxResult = parser.ReadString(",");
												if (sfxResult.TryUnwrap(out TextSpan<string> sfx, out error))
												{
													TextSpan<float> arcResolutionMultiplier = new TextSpan<float>(1f, 0, 0);
													TextSpan<bool> isTrace;
													if (parser.PeekTerminator(","))
													{
														Result<TextSpan<bool>, ParsingError> traceResult = parser.ReadBool(",");
														if (!traceResult.TryUnwrap(out isTrace, out error))
														{
															return ChartError.Parsing(line, lineNumber, RawEventType.Arc, error);
														}
														Result<TextSpan<float>, ParsingError> multiplierResult = parser.ReadFloat(null);
														if (!multiplierResult.TryUnwrap(out arcResolutionMultiplier, out error))
														{
															return ChartError.Parsing(line, lineNumber, RawEventType.Arc, error);
														}
													}
													else
													{
														Result<TextSpan<bool>, ParsingError> traceResult = parser.ReadBool(null);
														if (!traceResult.TryUnwrap(out isTrace, out error))
														{
															return ChartError.Parsing(line, lineNumber, RawEventType.Arc, error);
														}
													}
	
													if (color.Value < 0)
													{
														return ChartError.Property(line, lineNumber, RawEventType.Arc, color.StartPos, color.Length, ChartError.Kind.ArcColorNegative);
													}
	
													List<RawArcTap> arcTaps = null;
													if (stringParser.Current != ';')
													{
														arcTaps = new List<RawArcTap>();
														while (true)
														{
															int pos = stringParser.Pos;
															stringParser.Skip("[arctap(".Length);
															Result<TextSpan<string>, ParsingError> tapResult = stringParser.ReadString(")");
															if (!tapResult.TryUnwrap(out TextSpan<string> tapValue, out ParsingError tapError))
															{
																return ChartError.Parsing(line, lineNumber, RawEventType.ArcTap, tapError);
															}
															string[] tapParts = ((string)tapValue).Split(',');
															float width = 1f;
															if (tapParts.Length == 2)
															{
																if (!Evaluator.TryFloat(tapParts[1], out width))
																{
																	int startCharPos = ((string)tapValue).IndexOf(',') + tapValue.StartPos;
																	ParsingError parsingError = new ParsingError(line, startCharPos, tapParts[2].Length, ParsingError.Kind.InvalidConversionToFloat);
																	return ChartError.Parsing(line, lineNumber, RawEventType.ArcTap, parsingError);
																}
															}
															if (!Evaluator.TryInt(tapParts[0], out int tapTiming))
															{
																ParsingError parsingError = new ParsingError(line, tapValue.StartPos, tapParts[0].Length, ParsingError.Kind.InvalidConversionToInt);
																return ChartError.Parsing(line, lineNumber, RawEventType.ArcTap, parsingError);
															}
															if (tapTiming < startTiming.Value || tapTiming > endTiming.Value)
															{
																return ChartError.Property(line, lineNumber, RawEventType.ArcTap, tapValue.StartPos, tapParts[0].Length, ChartError.Kind.ArcTapOutOfRange);
															}
															int tapEndPos = stringParser.Pos;
															RawArcTap rawArcTap = new RawArcTap
															{
																Type = RawEventType.ArcTap,
																Timing = tapTiming,
																TimingGroup = CurrentTimingGroup,
																Width = width,
																Line = lineNumber,
																CharacterStart = pos + 1,
																Length = tapEndPos - (pos + 1),
															};
															arcTaps.Add(rawArcTap);
															if (stringParser.Current != ',')
															{
																break;
															}
														}
													}
	
													if (endTiming.Value < startTiming.Value)
													{
														Option<int> startPosition = startTiming.StartPos;
														Option<int> length = endTiming.StartPos + endTiming.Length - startTiming.StartPos;
														return ChartError.Property(line, lineNumber, RawEventType.Arc, startPosition, length, ChartError.Kind.DurationNegative);
													}
	
													return new RawArc
													{
														Timing = startTiming.Value,
														EndTiming = endTiming.Value,
														XStart = xStart.Value,
														XEnd = xEnd.Value,
														LineType = (string)lineType,
														YStart = yStart.Value,
														YEnd = yEnd.Value,
														Color = color.Value,
														IsTrace = isTrace.Value,
														Type = RawEventType.Arc,
														ArcTaps = arcTaps,
														Sfx = (string)sfx,
														ArcResolutionMultiplier = arcResolutionMultiplier.Value,
														TimingGroup = CurrentTimingGroup,
														Line = lineNumber,
													};
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.Arc, error);
		}
	
		public Result<RawCamera, ChartError> ParseCamera(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("camera(".Length);
			Result<TextSpan<int>, ParsingError> result = stringParser.ReadInt(",");
			if (result.TryUnwrap(out TextSpan<int> timing, out ParsingError error))
			{
				Result<TextSpan<float>, ParsingError> moveXResult = stringParser.ReadFloat(",");
				if (moveXResult.TryUnwrap(out TextSpan<float> moveX, out error))
				{
					Result<TextSpan<float>, ParsingError> moveYResult = stringParser.ReadFloat(",");
					if (moveYResult.TryUnwrap(out TextSpan<float> moveY, out error))
					{
						Result<TextSpan<float>, ParsingError> moveZResult = stringParser.ReadFloat(",");
						if (moveZResult.TryUnwrap(out TextSpan<float> moveZ, out error))
						{
							Result<TextSpan<float>, ParsingError> rotateXResult = stringParser.ReadFloat(",");
							if (rotateXResult.TryUnwrap(out TextSpan<float> rotateX, out error))
							{
								Result<TextSpan<float>, ParsingError> rotateYResult = stringParser.ReadFloat(",");
								if (rotateYResult.TryUnwrap(out TextSpan<float> rotateY, out error))
								{
									Result<TextSpan<float>, ParsingError> rotateZResult = stringParser.ReadFloat(",");
									if (rotateZResult.TryUnwrap(out TextSpan<float> rotateZ, out error))
									{
										Result<TextSpan<string>, ParsingError> cameraTypeResult = stringParser.ReadString(",");
										if (cameraTypeResult.TryUnwrap(out TextSpan<string> cameraType, out error))
										{
											Result<TextSpan<int>, ParsingError> durationResult = stringParser.ReadInt(")");
											if (durationResult.TryUnwrap(out TextSpan<int> duration, out error))
											{
												if (duration.Value < 0)
												{
													return ChartError.Property(line, lineNumber, RawEventType.Camera, duration.StartPos, duration.Length, ChartError.Kind.DurationNegative);
												}
												return new RawCamera
												{
													TimingGroup = CurrentTimingGroup,
													Timing = timing.Value,
													Duration = duration.Value,
													Move = new Vector3(moveX.Value, moveY.Value, moveZ.Value),
													Rotate = new Vector3(rotateX.Value, rotateY.Value, rotateZ.Value),
													CameraType = (string)cameraType,
													Type = RawEventType.Camera,
													Line = lineNumber,
												};
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.Camera, error);
		}
	
		public Result<RawSceneControl, ChartError> ParseSceneControl(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("scenecontrol(".Length);
			Result<TextSpan<int>, ParsingError> result = stringParser.ReadInt(",");
			if (result.TryUnwrap(out TextSpan<int> timing, out ParsingError error))
			{
				Result<TextSpan<string>, ParsingError> sceneResult = stringParser.ReadString(")");
				if (sceneResult.TryUnwrap(out TextSpan<string> scene, out error))
				{
					StringParser parser = new StringParser((string)scene + ",");
					List<object> arguments = new List<object>();
					Result<TextSpan<string>, ParsingError> typeResult = parser.ReadString(",");
					if (typeResult.TryUnwrap(out TextSpan<string> sceneControlType, out error))
					{
						string pendingQuotedArgument = "";
						while (!parser.HasEnded)
						{
							Result<TextSpan<string>, ParsingError> argumentResult = parser.ReadString(",");
							if (!argumentResult.TryUnwrap(out TextSpan<string> argument, out ParsingError argumentError))
							{
								return ChartError.Parsing(line, lineNumber, RawEventType.SceneControl, argumentError);
							}
							string argumentString = (string)argument;
							char firstChar = argumentString[0];
							bool isQuoted = argumentString.Length >= 2
								&& argumentString[argumentString.Length - 1] == '"'
								&& argumentString[argumentString.Length - 2] != '\\';
							if (firstChar == '"')
							{
								pendingQuotedArgument = argumentString;
							}
							else if (pendingQuotedArgument.Length > 0)
							{
								pendingQuotedArgument = pendingQuotedArgument + "," + argumentString;
							}
							if (pendingQuotedArgument.Length == 0)
							{
								if (!Evaluator.TryFloat(argumentString, out float floatValue))
								{
									int startCharPos = scene.StartPos + argument.StartPos;
									ParsingError parsingError = new ParsingError(argumentString, startCharPos, argument.Length, ParsingError.Kind.InvalidConversionToFloat);
									return ChartError.Parsing(line, lineNumber, RawEventType.SceneControl, parsingError);
								}
								arguments.Add(floatValue);
							}
							else if (isQuoted)
							{
								string quotedArgument = pendingQuotedArgument.Substring(1, pendingQuotedArgument.Length - 2).Replace("\\\"", "\"");
								arguments.Add(quotedArgument);
								pendingQuotedArgument = "";
							}
						}
						return new RawSceneControl
						{
							Timing = timing.Value,
							Type = RawEventType.SceneControl,
							Arguments = arguments,
							SceneControlTypeName = (string)sceneControlType,
							TimingGroup = CurrentTimingGroup,
							Line = lineNumber,
						};
					}
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.SceneControl, error);
		}
	
		public Result<RawTimingGroup, ChartError> ParseTimingGroup(string line, int lineNumber, string path = "")
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("timinggroup(".Length);
			Result<TextSpan<string>, ParsingError> result = stringParser.ReadString(")");
			if (!result.TryUnwrap(out TextSpan<string> value, out ParsingError error))
			{
				return ChartError.Parsing(line, lineNumber, RawEventType.TimingGroup, error);
			}
	
			Result<RawTimingGroup, ChartError> parseResult = RawTimingGroup.Parse((string)value);
			if (!parseResult.TryUnwrap(out RawTimingGroup timingGroup, out ChartError timingGroupError))
			{
				Option<int> startPosition = timingGroupError.StartPosition.Or(0) + value.StartPos;
				return ChartError.Property(line, lineNumber, RawEventType.TimingGroup, startPosition, timingGroupError.Length, timingGroupError.ErrorKind);
			}
	
			timingGroup.File = path;
			return timingGroup;
		}
	
		public Result<string, ChartError> ParseInclude(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("include(".Length);
			Result<TextSpan<string>, ParsingError> result = stringParser.ReadString(")");
			if (!result.TryUnwrap(out TextSpan<string> value, out ParsingError error))
			{
				return ChartError.Parsing(line, lineNumber, RawEventType.Include, error);
			}
			return ((string)value).Trim();
		}
	
		public Result<RawFragment, ChartError> ParseFragment(string line, int lineNumber)
		{
			StringParser stringParser = new StringParser(line);
			stringParser.Skip("fragment(".Length);
			Result<TextSpan<int>, ParsingError> result = stringParser.ReadInt(",");
			if (result.TryUnwrap(out TextSpan<int> timing, out ParsingError error))
			{
				Result<TextSpan<string>, ParsingError> fileResult = stringParser.ReadString(")");
				if (fileResult.TryUnwrap(out TextSpan<string> file, out error))
				{
					return new RawFragment
					{
						Timing = timing.Value,
						File = ((string)file).Trim(),
					};
				}
			}
			return ChartError.Parsing(line, lineNumber, RawEventType.Fragment, error);
		}
	
		/// <summary>Resolves a referenced include/fragment path relative to the directory of the current chart file.</summary>
		private string SwitchFileName(string currentPath, string target)
		{
			return Path.Combine(Path.GetDirectoryName(currentPath), target);
		}
	}
	
}