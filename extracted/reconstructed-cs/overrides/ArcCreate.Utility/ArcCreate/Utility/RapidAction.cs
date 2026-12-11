namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public class RapidAction
{
	private readonly int decreaseRate;

	private int currentCount;

	private int i;

	public RapidAction(int startingCount, int decreaseRate)
	{
		this.decreaseRate = decreaseRate;
		currentCount = startingCount;
		i = 0;
	}

	public bool ShouldExecute()
	{
		if (--i > 0)
		{
			return false;
		}

		int nextCount = currentCount - decreaseRate;
		currentCount = ((nextCount >= 1) ? nextCount : 1);
		i = currentCount;
		return true;
	}
}
