namespace ArcCreate.Remote.Common
{
	/// <summary>Handler for incoming remote messages that MessageChannel dispatches to Process after unpacking each RemoteControl command.</summary>
	public interface IProtocol
	{
		/// <summary>Applies the unpacked command payload received over the message channel, where message is the raw command body.</summary>
		void Process(RemoteControl control, byte[] message);
	}
	
}