namespace ArcCreate.Remote.Common
{
	/// <summary>Opcodes exchanged over the remote-control channel; MessagePackager packs each value into a 16-bit header field.</summary>
	public enum RemoteControl
	{
		/// <summary>Sentinel returned by MessagePackager.HasQueuedMessage when the queue is empty.</summary>
		Invalid = -32768,
		ShowDebug = -3,
		ShowLog = -2,
		/// <summary>Negative control code signalling the remote side to stop the current operation.</summary>
		Abort = -1,
		/// <summary>Handshake opcode whose payload is the ASCII pairing code validated in MessageChannel.ListenForData.</summary>
		StartConnection = 0,
		/// <summary>Reports the current chart timing position to the remote peer.</summary>
		CurrentTiming = 1,
		Play = 2,
		Pause = 3,
		/// <summary>Requests that the receiver reload all asset types (chart, audio, jacket art, background).</summary>
		ReloadAllFiles = 16,
		Chart = 17,
		Audio = 18,
		JacketArt = 19,
		Background = 20,
		Metadata = 21,
		/// <summary>Scene-control command relayed to the receiver's scene controller.</summary>
		Scenecontrol = 22
	}
	
}