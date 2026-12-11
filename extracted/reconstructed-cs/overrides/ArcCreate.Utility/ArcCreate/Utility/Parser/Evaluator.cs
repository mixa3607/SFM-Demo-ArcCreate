using System;
using System.Collections.Generic;
using System.Globalization;
using Jace;
using Jace.Execution;

namespace ArcCreate.Utility.Parser;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class Evaluator
{
	private static readonly CalculationEngine Engine;

	public static bool TryCalculate(string str, IDictionary<string, double> variables, out float value)
	{
		try
		{
			value = (float)Engine.Calculate(str, variables);
			return true;
		}
		catch
		{
			value = 0f;
			return false;
		}
	}

	public static float Calculate(string str, IDictionary<string, double> variables)
	{
		double num = Engine.Calculate(str, variables);
		return (float)num;
	}

	public static bool TryDouble(string str, out double value)
	{
		try
		{
			value = Engine.Calculate(str);
			return true;
		}
		catch
		{
			return double.TryParse(str, out value);
		}
	}

	public static bool TryFloat(string str, out float value)
	{
		try
		{
			value = (float)Engine.Calculate(str);
			return true;
		}
		catch
		{
			return float.TryParse(str, out value);
		}
	}

	public static bool TryInt(string str, out int value)
	{
		try
		{
			value = (int)Math.Round(Engine.Calculate(str));
			return true;
		}
		catch
		{
			return int.TryParse(str, out value);
		}
	}

	private static float Float(string str)
	{
		double num = Engine.Calculate(str);
		return (float)num;
	}

	private static double Double(string str)
	{
		return Engine.Calculate(str);
	}

	private static int Int(string str)
	{
		double num = Engine.Calculate(str);
		return (int)Math.Round(num);
	}

	static Evaluator()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		CalculationEngine engine = new CalculationEngine(currentCulture, ExecutionMode.Interpreted);
		Engine = engine;
	}
}
