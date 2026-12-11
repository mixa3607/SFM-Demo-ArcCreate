using System.IO;
using System.Runtime.CompilerServices;
using UltraLiteDB;
using UnityEngine;

namespace ArcCreate.Storage
{
	/// <summary>Static accessor for the single UltraLiteDatabase backing ArcCreate persistent storage.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
	public class Database
	{
		/// <summary>The open database instance, created lazily by Initialize and cleared by Dispose.</summary>
		public static UltraLiteDatabase Current
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}
	
		/// <summary>Registers the Color/HTML BSON serializer and opens the database at the supplied path, or FileStatics.DatabasePath when null.</summary>
		public static void Initialize(string path = null)
		{
			BsonMapper.Global.RegisterType<Color>((Color color) => ColorUtility.ToHtmlStringRGBA(color), (BsonValue value) =>
			{
				ColorUtility.TryParseHtmlString(value, out Color color);
				return color;
			});
			string databasePath = ((path != null) ? path : FileStatics.DatabasePath);
			if (Current == null)
			{
				string directoryName = Path.GetDirectoryName(databasePath);
				if (!Directory.Exists(directoryName))
				{
					string directoryName2 = Path.GetDirectoryName(databasePath);
					Directory.CreateDirectory(directoryName2);
				}
				Current = new UltraLiteDatabase(databasePath);
			}
		}
	
		public static void Dispose()
		{
			Current?.Dispose();
			Current = null;
		}
	
		public static void Clear()
		{
			foreach (string collectionName in Current.GetCollectionNames())
			{
				Current.DropCollection(collectionName);
			}
		}
	}
	
}