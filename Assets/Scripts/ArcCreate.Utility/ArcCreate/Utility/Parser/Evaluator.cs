using System;
using System.Collections.Generic;
using System.Globalization;
using Jace;
using Jace.Execution;

namespace ArcCreate.Utility.Parser
{
	/// <summary>Static facade over a shared Jace calculation engine that evaluates math expressions with optional variables and falls back to plain numeric parsing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class Evaluator
	{
		/// <summary>Shared Jace engine built from the current culture in interpreted execution mode for expression evaluation.</summary>
		private static readonly CalculationEngine Engine;
	
		/// <summary>Evaluates an expression against named variables, returning false and zero on any parse or evaluation failure.</summary>
		public static bool TryCalculate(string expression, IDictionary<string, double> variables, out float value)
		{
			try
			{
				value = (float)Engine.Calculate(expression, variables);
				return true;
			}
			catch
			{
				value = 0f;
				return false;
			}
		}
	
		public static float Calculate(string expression, IDictionary<string, double> variables)
		{
			double result = Engine.Calculate(expression, variables);
			return (float)result;
		}
	
		public static bool TryDouble(string expression, out double value)
		{
			try
			{
				value = Engine.Calculate(expression);
				return true;
			}
			catch
			{
				return double.TryParse(expression, out value);
			}
		}
	
		public static bool TryFloat(string expression, out float value)
		{
			try
			{
				value = (float)Engine.Calculate(expression);
				return true;
			}
			catch
			{
				return float.TryParse(expression, out value);
			}
		}
	
		/// <summary>Evaluates an expression and rounds it to the nearest integer, falling back to direct integer parsing.</summary>
		public static bool TryInt(string expression, out int value)
		{
			try
			{
				value = (int)Math.Round(Engine.Calculate(expression));
				return true;
			}
			catch
			{
				return int.TryParse(expression, out value);
			}
		}
	
		private static float Float(string expression)
		{
			double result = Engine.Calculate(expression);
			return (float)result;
		}
	
		private static double Double(string expression)
		{
			return Engine.Calculate(expression);
		}
	
		private static int Int(string expression)
		{
			double result = Engine.Calculate(expression);
			return (int)Math.Round(result);
		}
	
		static Evaluator()
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			CalculationEngine engine = new CalculationEngine(currentCulture, ExecutionMode.Interpreted);
			Engine = engine;
		}
	}
	
}