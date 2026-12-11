namespace ArcCreate.Remote.Common
{
	/// <summary>Well-known network ports shared by the remote compose and gameplay networking components.</summary>
	public static class Ports
	{
		/// <summary>Port used for the remote compose control channel.</summary>
		public const int Compose = 61616;
	
		/// <summary>Port the HTTP file host uses to serve compose assets.</summary>
		public const int HttpCompose = 34743;
	
		/// <summary>Port used for the gameplay session control channel.</summary>
		public const int Gameplay = 16161;
	}
	
}