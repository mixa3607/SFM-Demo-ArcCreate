using System.Collections.Generic;
using ArcCreate.Utility.Parser;

namespace ArcCreate.ChartFormat
{
	/// <summary>A single chart-loading error that records the offending line, its content, and a localized reason, and is accumulated into ChartFileErrors.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 1)]
	public class ChartError : Error
	{
		public enum Kind
		{
			Parsing,
			ReferencedFileError,
			DivisorNegative,
			BaseBpmZero,
			DurationNegative,
			ArcColorNegative,
			ArcTapOutOfRange,
			DurationZero,
			InvalidHeader,
			TimingGroupPairInvalid,
			IncludeReferencedMultipleTimes,
			IncludeAReferencedFragment,
			TimingGroupPropertiesInvalid,
			BaseTimingInvalid,
			FileDoesNotExist
		}
	
		private string reason;
	
		public Option<string> LineContent { get; private set; }
	
		public Option<int> LineNumber { get; private set; }
	
		public RawEventType EventType { get; private set; }
	
		/// <summary>Character offset of the offending token within the line, when the error was located.</summary>
		public Option<int> StartPosition { get; private set; }
	
		/// <summary>Character length of the offending token within the line, when the error was located.</summary>
		public Option<int> Length { get; private set; }
	
		/// <summary>Error category that also selects the i18n key Format.Exception.{Kind} used to build the reason text.</summary>
		public Kind ErrorKind { get; private set; }
	
		public override string Message
		{
			get
			{
				if (LineNumber.HasValue && LineContent.HasValue)
				{
					return MessageFull;
				}
				Dictionary<string, object> args = new Dictionary<string, object>();
				args.Add("EventType", EventType);
				args.Add("Reason", reason);
				return I18n.S("Format.Exception.SingleErrorShortFormat", args);
			}
		}
	
		public string MessageShort
		{
			get
			{
				Dictionary<string, object> args = new Dictionary<string, object>();
				args.Add("EventType", EventType);
				args.Add("Reason", reason);
				return I18n.S("Format.Exception.SingleErrorShortFormat", args);
			}
		}
	
		public string MessageFull
		{
			get
			{
				Dictionary<string, object> args = new Dictionary<string, object>();
				Option<string> lineNumber = LineNumber.Map((int x) => x.ToString());
				args.Add("LineNumber", lineNumber.Or("Unknown"));
				args.Add("EventType", EventType);
				args.Add("Content", LineContent.Or("Unknown"));
				args.Add("Reason", reason);
				return I18n.S("Format.Exception.SingleErrorFormat", args);
			}
		}
	
		public string Reason => reason;
	
		public static ChartError Property(string lineContent, int lineNumber, RawEventType eventType, Option<int> startPosition, Option<int> length, Kind kind)
		{
			ChartError chartError = new ChartError();
			chartError.LineContent = Option<string>.Some(lineContent);
			chartError.LineNumber = Option<int>.Some(lineNumber);
			chartError.Length = length;
			chartError.ErrorKind = kind;
			chartError.EventType = eventType;
			chartError.StartPosition = startPosition;
			chartError.reason = I18n.S(string.Format("Format.Exception.{0}", kind));
			return chartError;
		}
	
		public static ChartError Format(RawEventType eventType, Kind kind)
		{
			ChartError chartError = new ChartError();
			chartError.LineContent = Option<string>.None();
			chartError.LineNumber = Option<int>.None();
			chartError.EventType = eventType;
			chartError.StartPosition = Option<int>.None();
			chartError.Length = Option<int>.None();
			chartError.ErrorKind = kind;
			// Option<int>.None() is folded onto the same native implementation as Result<object>.Ok().
			_ = Result<object>.Ok();
			chartError.reason = I18n.S(string.Format("Format.Exception.{0}", kind));
			return chartError;
		}
	
		/// <summary>Builds a Kind.Parsing error whose reason and token span come from the underlying parsing error.</summary>
		public static ChartError Parsing(string lineContent, int lineNumber, RawEventType eventType, ParsingError parsingError)
		{
			ChartError chartError = new ChartError();
			chartError.LineContent = Option<string>.Some(lineContent);
			chartError.LineNumber = Option<int>.Some(lineNumber);
			chartError.EventType = eventType;
			chartError.StartPosition = Option<int>.Some(parsingError.StartCharPos);
			chartError.Length = Option<int>.Some(parsingError.Length);
			chartError.ErrorKind = Kind.Parsing;
			chartError.reason = parsingError.Message;
			return chartError;
		}
	
		/// <summary>Builds a Kind.ReferencedFileError that spans the whole line and wraps the nested file errors' message.</summary>
		public static ChartError ReferencedFile(string lineContent, int lineNumber, RawEventType eventType, ChartFileErrors errors)
		{
			ChartError chartError = new ChartError();
			chartError.LineContent = Option<string>.Some(lineContent);
			chartError.LineNumber = Option<int>.Some(lineNumber);
			chartError.EventType = eventType;
			chartError.StartPosition = Option<int>.Some(0);
			chartError.Length = Option<int>.Some(lineContent.Length);
			chartError.ErrorKind = Kind.ReferencedFileError;
			object[] args = new object[1] { errors.Message };
			chartError.reason = I18n.S("Format.Exception.ReferencedFileError", args);
			return chartError;
		}
	}
	
}