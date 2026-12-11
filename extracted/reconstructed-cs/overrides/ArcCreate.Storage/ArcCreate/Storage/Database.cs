using System.IO;
using System.Runtime.CompilerServices;
using UltraLiteDB;
using UnityEngine;

namespace ArcCreate.Storage;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
public class Database
{
	public static UltraLiteDatabase Current
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		private set;
	}

	public static void Initialize(string path = null)
	{
		BsonMapper.Global.RegisterType<Color>((Color color) => ColorUtility.ToHtmlStringRGBA(color), (BsonValue value) =>
		{
			ColorUtility.TryParseHtmlString(value, out Color color);
			return color;
		});
		string text = ((path != null) ? path : FileStatics.DatabasePath);
		if (Current == null)
		{
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				string directoryName2 = Path.GetDirectoryName(text);
				Directory.CreateDirectory(directoryName2);
			}
			Current = new UltraLiteDatabase(text);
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
