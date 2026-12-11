using System;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Fluent, Lua-exposed constraint builder used by DialogField and TextMacroField to validate text input.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[EmmyDoc("Constraint for checking text input.")]
	[MoonSharpUserData]
	public class FieldConstraint
	{
		public enum InputType
		{
			Any,
			Integer,
			Float
		}
	
		private float? lowerBound;
	
		private float? upperBound;
	
		private bool includeLowerBound = true;
	
		private bool includeUpperBound = true;
	
		private InputType inputType;
	
		private DynValue customCheck;
	
		private string customMessage = "";
	
		private FieldConstraint unionWith;
	
		[MoonSharpHidden]
		public InputType Type => inputType;
	
		[EmmyDoc("Create a new constraint.")]
		public static FieldConstraint Create()
		{
			return new FieldConstraint();
		}
	
		[EmmyDoc("Filter for all texts.")]
		public FieldConstraint Any()
		{
			inputType = InputType.Any;
			return this;
		}
	
		[EmmyDoc("Filter for integers.")]
		public FieldConstraint Integer()
		{
			inputType = InputType.Integer;
			return this;
		}
	
		[EmmyDoc("Filter for float numbers (i.e decimal numbers).")]
		public FieldConstraint Float()
		{
			inputType = InputType.Float;
			return this;
		}
	
		[EmmyDoc("Filter for number greater or equal than the provided value.")]
		public FieldConstraint GEqual(float value)
		{
			includeLowerBound = true;
			lowerBound = value;
			return this;
		}
	
		[EmmyDoc("Filter for number less or equal than the provided value.")]
		public FieldConstraint LEqual(float value)
		{
			includeUpperBound = true;
			upperBound = value;
			return this;
		}
	
		[EmmyDoc("Filter for number greater than the provided value.")]
		public FieldConstraint Greater(float value)
		{
			includeLowerBound = false;
			lowerBound = value;
			return this;
		}
	
		[EmmyDoc("Filter for number less than the provided value.")]
		public FieldConstraint Less(float value)
		{
			includeUpperBound = false;
			upperBound = value;
			return this;
		}
	
		[EmmyDoc("Set a custom filter.")]
		public FieldConstraint Custom(DynValue function, string message = "Invalid")
		{
			customCheck = function;
			customMessage = message;
			return this;
		}
	
		[EmmyDoc("Also include texts that passes the provided constraint.")]
		public FieldConstraint Union(FieldConstraint constraint)
		{
			unionWith = constraint;
			return this;
		}
	
		[EmmyDoc("Get the constraint description.")]
		public string GetConstraintDescription()
		{
			string description;
			switch (inputType)
			{
				case InputType.Any:
					description = "Must input any string";
					break;
				case InputType.Integer:
					description = "Must input an integer";
					break;
				case InputType.Float:
					description = "Must input an number";
					break;
				default:
					description = "";
					break;
			}
	
			if (lowerBound.HasValue)
			{
				string format = includeLowerBound
					? " greater than or equal to {0}"
					: " greater than {0}";
				description += string.Format(format, lowerBound);
			}
	
			if (upperBound.HasValue)
			{
				if (lowerBound.HasValue)
				{
					description += " and";
				}
	
				string format = includeUpperBound
					? " less than or equal to {0}"
					: " less than {0}";
				description += string.Format(format, upperBound);
			}
	
			return description;
		}
	
		[MoonSharpHidden]
		public (bool, string) CheckValue(DynValue value)
		{
			if (value.IsNil())
			{
				return (false, "Input something");
			}
	
			if (customCheck != null)
			{
				DynValue result = customCheck.Function.Call(new DynValue[] { value });
				return (result.Boolean, customMessage);
			}
	
			string constraintDescription = GetConstraintDescription();
	
			double? number = value.CastToNumber();
			float numericValue = (float)number.GetValueOrDefault();
	
			bool isLowerBoundValid = !lowerBound.HasValue
				|| (includeLowerBound ? lowerBound.Value <= numericValue : lowerBound.Value < numericValue);
			bool isUpperBoundValid = !upperBound.HasValue
				|| (includeUpperBound ? numericValue <= upperBound.Value : numericValue < upperBound.Value);
			bool isNumericValueValid = number.HasValue
				&& (inputType != InputType.Integer || (float)(int)numericValue == numericValue)
				&& isLowerBoundValid
				&& isUpperBoundValid;
	
			if (inputType == InputType.Any
				|| (unionWith != null && unionWith.CheckValue(value).Item1)
				|| isNumericValueValid)
			{
				return (true, "");
			}
	
			return (false, constraintDescription);
		}
	
		public FieldConstraint()
		{
		}
	}
	
}