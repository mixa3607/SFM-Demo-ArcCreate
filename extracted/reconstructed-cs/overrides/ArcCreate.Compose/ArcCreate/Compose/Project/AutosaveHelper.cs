using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class AutosaveHelper : IDisposable
{
	private readonly ProjectService projectService;

	private readonly int interval;

	private readonly CancellationTokenSource cts = new CancellationTokenSource();

	public AutosaveHelper(ProjectService projectService, int interval)
	{
		this.projectService = projectService;
		this.interval = interval;
		StartSession().Forget();
	}

	public void Dispose()
	{
		cts.Cancel();
		cts.Dispose();
	}

	private async UniTask StartSession()
	{
		CancellationToken token = cts.Token;
		while (true)
		{
			bool canceled = await UniTask.Delay(interval * 1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			if (canceled)
			{
				break;
			}
			projectService.SaveProject();
		}
	}
}
