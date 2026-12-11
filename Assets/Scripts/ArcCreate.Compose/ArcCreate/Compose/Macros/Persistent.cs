using ArcCreate.Storage;
using EmmySharp;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Serialization;
using UltraLiteDB;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-exposed (`Persistent` global) key/value store backed by the editor's UltraLiteDB database, where string keys are kept separate from serialized Lua DynValues.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[EmmySingleton]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class Persistent
	{
		/// <summary>Single UltraLiteDB record mapping a hashed key id to its stored value.</summary>
		private class MacroPersistenceStorage
		{
			[BsonId]
			public int Id { get; set; }
	
			public string Value { get; set; }
		}
	
		/// <summary>Offset added to string-key hashes so GetString/SetString records never collide with DynValue Get/Set records.</summary>
		private static int StringType = 254865;
	
		private static bool initialized = false;
	
		private static UltraLiteDatabase database;
	
		private static UltraLiteCollection<MacroPersistenceStorage> storage;
	
		private static void Initialize()
		{
			if (!initialized)
			{
				database = new UltraLiteDatabase(FileStatics.EditorDatabasePath);
				storage = database.GetCollection<MacroPersistenceStorage>();
				initialized = true;
			}
		}
	
		[EmmyDoc("Get the string data for a given key. Returns defaultValue if valid data can not be found.")]
		public string GetString(string key, string defaultValue = null)
		{
			if (!initialized)
			{
				Initialize();
			}
			int id = key.GetHashCode() + StringType;
			MacroPersistenceStorage entry = storage.FindOne(Query.EQ("_id", id));
			if (entry != null)
			{
				return entry.Value;
			}
			return defaultValue;
		}
	
		[EmmyDoc("Set the string data for a given key.")]
		public void SetString(string key, string value)
		{
			if (!initialized)
			{
				Initialize();
			}
			int id = StringType + key.GetHashCode();
			MacroPersistenceStorage entry = storage.FindOne(Query.EQ("_id", id));
			if (entry == null)
			{
				entry = new MacroPersistenceStorage
				{
					Id = id
				};
			}
			entry.Value = value;
			storage.Upsert(entry);
		}
	
		[EmmyDoc("Set the string data for a given key, the value can be any primitive lua types.\\ne.g,. boolean, number, string and table created with lua.")]
		public void Set(string key, DynValue value)
		{
			if (!initialized)
			{
				Initialize();
			}
			int id = key.GetHashCode();
			MacroPersistenceStorage entry = storage.FindOne(Query.EQ("_id", id));
			if (entry == null)
			{
				entry = new MacroPersistenceStorage
				{
					Id = id
				};
			}
			entry.Value = value.SerializeValue();
			storage.Upsert(entry);
		}
	
		[EmmyDoc("Get data for a given key, the value will be deserialized and returned.\\nError when value can't be deserialized, catch it with pcall or xpcall.")]
		public DynValue Get(Script script, string key, DynValue defaultValue)
		{
			if (!initialized)
			{
				Initialize();
			}
			int id = key.GetHashCode();
			MacroPersistenceStorage entry = storage.FindOne(Query.EQ("_id", id));
			if (entry != null)
			{
				string code = "return " + entry.Value;
				return script.DoString(code);
			}
			if (defaultValue != null)
			{
				return defaultValue;
			}
			return DynValue.Nil;
		}
	
		[EmmyDeprecated("Persistence data no longer saves to json")]
		public void Save()
		{
		}
	
		[MoonSharpHidden]
		public void Dispose()
		{
			if (initialized)
			{
				database.Dispose();
				database = null;
				initialized = false;
			}
		}
	
		public Persistent()
		{
			Save();
		}
	}
	
}