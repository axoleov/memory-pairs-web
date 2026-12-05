using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace MemoryPairs.Models;

[JsonSourceGenerationOptions(UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 16, AllowDuplicateProperties = false, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(Meadow))]
[JsonSerializable(typeof(Backup))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
public class MeadowJson : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<bool[]>? _BooleanArray;

	private JsonTypeInfo<Accent>? _Accent;

	private JsonTypeInfo<Backup>? _Backup;

	private JsonTypeInfo<CardBack>? _CardBack;

	private JsonTypeInfo<CardTheme>? _CardTheme;

	private JsonTypeInfo<GameSettings>? _GameSettings;

	private JsonTypeInfo<Meadow>? _Meadow;

	private JsonTypeInfo<Palette>? _Palette;

	private JsonTypeInfo<Player>? _Player;

	private JsonTypeInfo<Result>? _Result;

	private JsonTypeInfo<Round>? _Round;

	private JsonTypeInfo<Dictionary<int, int>>? _DictionaryInt32Int32;

	private JsonTypeInfo<List<Player>>? _ListPlayer;

	private JsonTypeInfo<List<Result>>? _ListResult;

	private JsonTypeInfo<DateTimeOffset>? _DateTimeOffset;

	private JsonTypeInfo<Guid>? _Guid;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<long>? _Int64;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<string[]>? _StringArray;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		AllowDuplicateProperties = false,
		RespectRequiredConstructorParameters = true,
		MaxDepth = 16,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
	};

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_Version = JsonEncodedText.Encode("Version");

	private static readonly JsonEncodedText PropName_Salt = JsonEncodedText.Encode("Salt");

	private static readonly JsonEncodedText PropName_Nonce = JsonEncodedText.Encode("Nonce");

	private static readonly JsonEncodedText PropName_Tag = JsonEncodedText.Encode("Tag");

	private static readonly JsonEncodedText PropName_Data = JsonEncodedText.Encode("Data");

	private static readonly JsonEncodedText PropName_GuideSeen = JsonEncodedText.Encode("GuideSeen");

	private static readonly JsonEncodedText PropName_Theme = JsonEncodedText.Encode("Theme");

	private static readonly JsonEncodedText PropName_ReduceMotion = JsonEncodedText.Encode("ReduceMotion");

	private static readonly JsonEncodedText PropName_Symbols = JsonEncodedText.Encode("Symbols");

	private static readonly JsonEncodedText PropName_Muted = JsonEncodedText.Encode("Muted");

	private static readonly JsonEncodedText PropName_Haptics = JsonEncodedText.Encode("Haptics");

	private static readonly JsonEncodedText PropName_Timer = JsonEncodedText.Encode("Timer");

	private static readonly JsonEncodedText PropName_Effects = JsonEncodedText.Encode("Effects");

	private static readonly JsonEncodedText PropName_Music = JsonEncodedText.Encode("Music");

	private static readonly JsonEncodedText PropName_TextSize = JsonEncodedText.Encode("TextSize");

	private static readonly JsonEncodedText PropName_Language = JsonEncodedText.Encode("Language");

	private static readonly JsonEncodedText PropName_Settings = JsonEncodedText.Encode("Settings");

	private static readonly JsonEncodedText PropName_Players = JsonEncodedText.Encode("Players");

	private static readonly JsonEncodedText PropName_Active = JsonEncodedText.Encode("Active");

	private static readonly JsonEncodedText PropName_Id = JsonEncodedText.Encode("Id");

	private static readonly JsonEncodedText PropName_Nickname = JsonEncodedText.Encode("Nickname");

	private static readonly JsonEncodedText PropName_Avatar = JsonEncodedText.Encode("Avatar");

	private static readonly JsonEncodedText PropName_Accent = JsonEncodedText.Encode("Accent");

	private static readonly JsonEncodedText PropName_Back = JsonEncodedText.Encode("Back");

	private static readonly JsonEncodedText PropName_Unlocked = JsonEncodedText.Encode("Unlocked");

	private static readonly JsonEncodedText PropName_Stars = JsonEncodedText.Encode("Stars");

	private static readonly JsonEncodedText PropName_History = JsonEncodedText.Encode("History");

	private static readonly JsonEncodedText PropName_Game = JsonEncodedText.Encode("Game");

	private static readonly JsonEncodedText PropName_Hints = JsonEncodedText.Encode("Hints");

	private static readonly JsonEncodedText PropName_Shuffles = JsonEncodedText.Encode("Shuffles");

	private static readonly JsonEncodedText PropName_Peeks = JsonEncodedText.Encode("Peeks");

	private static readonly JsonEncodedText PropName_Date = JsonEncodedText.Encode("Date");

	private static readonly JsonEncodedText PropName_Stage = JsonEncodedText.Encode("Stage");

	private static readonly JsonEncodedText PropName_Points = JsonEncodedText.Encode("Points");

	private static readonly JsonEncodedText PropName_Moves = JsonEncodedText.Encode("Moves");

	private static readonly JsonEncodedText PropName_Milliseconds = JsonEncodedText.Encode("Milliseconds");

	private static readonly JsonEncodedText PropName_Deck = JsonEncodedText.Encode("Deck");

	private static readonly JsonEncodedText PropName_Matched = JsonEncodedText.Encode("Matched");

	private static readonly JsonEncodedText PropName_First = JsonEncodedText.Encode("First");

	private static readonly JsonEncodedText PropName_Second = JsonEncodedText.Encode("Second");

	private static readonly JsonEncodedText PropName_Hint = JsonEncodedText.Encode("Hint");

	private static readonly JsonEncodedText PropName_RevealMs = JsonEncodedText.Encode("RevealMs");

	private static readonly JsonEncodedText PropName_Peek = JsonEncodedText.Encode("Peek");

	private static readonly JsonEncodedText PropName_ElapsedMs = JsonEncodedText.Encode("ElapsedMs");

	private static readonly JsonEncodedText PropName_Combo = JsonEncodedText.Encode("Combo");

	private static readonly JsonEncodedText PropName_Paused = JsonEncodedText.Encode("Paused");

	private static readonly JsonEncodedText PropName_Finish = JsonEncodedText.Encode("Finish");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<bool[]> BooleanArray => _BooleanArray ?? (_BooleanArray = (JsonTypeInfo<bool[]>)Options.GetTypeInfo(typeof(bool[])));

	public JsonTypeInfo<Accent> Accent => _Accent ?? (_Accent = (JsonTypeInfo<Accent>)Options.GetTypeInfo(typeof(Accent)));

	public JsonTypeInfo<Backup> Backup => _Backup ?? (_Backup = (JsonTypeInfo<Backup>)Options.GetTypeInfo(typeof(Backup)));

	public JsonTypeInfo<CardBack> CardBack => _CardBack ?? (_CardBack = (JsonTypeInfo<CardBack>)Options.GetTypeInfo(typeof(CardBack)));

	public JsonTypeInfo<CardTheme> CardTheme => _CardTheme ?? (_CardTheme = (JsonTypeInfo<CardTheme>)Options.GetTypeInfo(typeof(CardTheme)));

	public JsonTypeInfo<GameSettings> GameSettings => _GameSettings ?? (_GameSettings = (JsonTypeInfo<GameSettings>)Options.GetTypeInfo(typeof(GameSettings)));

	public JsonTypeInfo<Meadow> Meadow => _Meadow ?? (_Meadow = (JsonTypeInfo<Meadow>)Options.GetTypeInfo(typeof(Meadow)));

	public JsonTypeInfo<Palette> Palette => _Palette ?? (_Palette = (JsonTypeInfo<Palette>)Options.GetTypeInfo(typeof(Palette)));

	public JsonTypeInfo<Player> Player => _Player ?? (_Player = (JsonTypeInfo<Player>)Options.GetTypeInfo(typeof(Player)));

	public JsonTypeInfo<Result> Result => _Result ?? (_Result = (JsonTypeInfo<Result>)Options.GetTypeInfo(typeof(Result)));

	public JsonTypeInfo<Round> Round => _Round ?? (_Round = (JsonTypeInfo<Round>)Options.GetTypeInfo(typeof(Round)));

	public JsonTypeInfo<Dictionary<int, int>> DictionaryInt32Int32 => _DictionaryInt32Int32 ?? (_DictionaryInt32Int32 = (JsonTypeInfo<Dictionary<int, int>>)Options.GetTypeInfo(typeof(Dictionary<int, int>)));

	public JsonTypeInfo<List<Player>> ListPlayer => _ListPlayer ?? (_ListPlayer = (JsonTypeInfo<List<Player>>)Options.GetTypeInfo(typeof(List<Player>)));

	public JsonTypeInfo<List<Result>> ListResult => _ListResult ?? (_ListResult = (JsonTypeInfo<List<Result>>)Options.GetTypeInfo(typeof(List<Result>)));

	public JsonTypeInfo<DateTimeOffset> DateTimeOffset => _DateTimeOffset ?? (_DateTimeOffset = (JsonTypeInfo<DateTimeOffset>)Options.GetTypeInfo(typeof(DateTimeOffset)));

	public JsonTypeInfo<Guid> Guid => _Guid ?? (_Guid = (JsonTypeInfo<Guid>)Options.GetTypeInfo(typeof(Guid)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<long> Int64 => _Int64 ?? (_Int64 = (JsonTypeInfo<long>)Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<string[]> StringArray => _StringArray ?? (_StringArray = (JsonTypeInfo<string[]>)Options.GetTypeInfo(typeof(string[])));

	public static MeadowJson Default { get; } = new MeadowJson(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<bool[]> Create_BooleanArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<bool[]> collectionInfo = new JsonCollectionInfoValues<bool[]>
			{
				ObjectCreator = null,
				SerializeHandler = BooleanArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void BooleanArraySerializeHandler(Utf8JsonWriter writer, bool[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteBooleanValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<Accent> Create_Accent(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Accent> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Accent>(options, JsonMetadataServices.GetEnumConverter<Accent>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Backup> Create_Backup(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Backup> jsonTypeInfo))
		{
			JsonObjectInfoValues<Backup> objectInfo = new JsonObjectInfoValues<Backup>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new Backup((int)args[0], (string)args[1], (string)args[2], (string)args[3], (string)args[4]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => BackupPropInit(options),
				ConstructorParameterMetadataInitializer = BackupCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(Backup).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[5]
				{
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = BackupSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BackupPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Backup),
			Converter = null,
			Getter = (object obj) => ((Backup)obj).Version,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Backup).GetProperty("Version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Backup),
			Converter = null,
			Getter = (object obj) => ((Backup)obj).Salt,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Salt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Backup).GetProperty("Salt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Backup),
			Converter = null,
			Getter = (object obj) => ((Backup)obj).Nonce,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Nonce",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Backup).GetProperty("Nonce", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Backup),
			Converter = null,
			Getter = (object obj) => ((Backup)obj).Tag,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tag",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Backup).GetProperty("Tag", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Backup),
			Converter = null,
			Getter = (object obj) => ((Backup)obj).Data,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Backup).GetProperty("Data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		return array;
	}

	private void BackupSerializeHandler(Utf8JsonWriter writer, Backup? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_Version, value.Version);
		writer.WriteString(PropName_Salt, value.Salt);
		writer.WriteString(PropName_Nonce, value.Nonce);
		writer.WriteString(PropName_Tag, value.Tag);
		writer.WriteString(PropName_Data, value.Data);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] BackupCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "Version",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Salt",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Nonce",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Tag",
				ParameterType = typeof(string),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Data",
				ParameterType = typeof(string),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<CardBack> Create_CardBack(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CardBack> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<CardBack>(options, JsonMetadataServices.GetEnumConverter<CardBack>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<CardTheme> Create_CardTheme(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CardTheme> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<CardTheme>(options, JsonMetadataServices.GetEnumConverter<CardTheme>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<GameSettings> Create_GameSettings(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GameSettings> jsonTypeInfo))
		{
			JsonObjectInfoValues<GameSettings> objectInfo = new JsonObjectInfoValues<GameSettings>
			{
				ObjectCreator = () => new GameSettings(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GameSettingsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(GameSettings).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = GameSettingsSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GameSettingsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).GuideSeen,
			Setter = (object obj, bool value) =>
			{
				((GameSettings)obj).GuideSeen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GuideSeen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("GuideSeen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		JsonPropertyInfoValues<Palette> propertyInfo2 = new JsonPropertyInfoValues<Palette>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Theme,
			Setter = (object obj, Palette value) =>
			{
				((GameSettings)obj).Theme = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Theme",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Theme", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Palette), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).ReduceMotion,
			Setter = (object obj, bool value) =>
			{
				((GameSettings)obj).ReduceMotion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ReduceMotion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("ReduceMotion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Symbols,
			Setter = (object obj, bool value) =>
			{
				((GameSettings)obj).Symbols = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Symbols",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Symbols", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Muted,
			Setter = (object obj, bool value) =>
			{
				((GameSettings)obj).Muted = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Muted",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Muted", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Haptics,
			Setter = (object obj, bool value) =>
			{
				((GameSettings)obj).Haptics = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Haptics",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Haptics", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Timer,
			Setter = (object obj, bool value) =>
			{
				((GameSettings)obj).Timer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Timer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Timer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Effects,
			Setter = (object obj, int value) =>
			{
				((GameSettings)obj).Effects = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Effects",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Effects", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Music,
			Setter = (object obj, int value) =>
			{
				((GameSettings)obj).Music = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Music",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Music", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).TextSize,
			Setter = (object obj, int value) =>
			{
				((GameSettings)obj).TextSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TextSize",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("TextSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsRequired = true;
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameSettings),
			Converter = null,
			Getter = (object obj) => ((GameSettings)obj).Language,
			Setter = (object obj, string? value) =>
			{
				((GameSettings)obj).Language = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Language",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameSettings).GetProperty("Language", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsRequired = true;
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		return array;
	}

	private void GameSettingsSerializeHandler(Utf8JsonWriter writer, GameSettings? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteBoolean(PropName_GuideSeen, value.GuideSeen);
		writer.WritePropertyName(PropName_Theme);
		JsonSerializer.Serialize(writer, value.Theme, Palette);
		writer.WriteBoolean(PropName_ReduceMotion, value.ReduceMotion);
		writer.WriteBoolean(PropName_Symbols, value.Symbols);
		writer.WriteBoolean(PropName_Muted, value.Muted);
		writer.WriteBoolean(PropName_Haptics, value.Haptics);
		writer.WriteBoolean(PropName_Timer, value.Timer);
		writer.WriteNumber(PropName_Effects, value.Effects);
		writer.WriteNumber(PropName_Music, value.Music);
		writer.WriteNumber(PropName_TextSize, value.TextSize);
		writer.WriteString(PropName_Language, value.Language);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Meadow> Create_Meadow(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Meadow> jsonTypeInfo))
		{
			JsonObjectInfoValues<Meadow> objectInfo = new JsonObjectInfoValues<Meadow>
			{
				ObjectCreator = () => new Meadow(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MeadowPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Meadow).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = MeadowSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MeadowPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Meadow),
			Converter = null,
			Getter = (object obj) => ((Meadow)obj).Version,
			Setter = (object obj, int value) =>
			{
				((Meadow)obj).Version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Meadow).GetProperty("Version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		JsonPropertyInfoValues<GameSettings> propertyInfo2 = new JsonPropertyInfoValues<GameSettings>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Meadow),
			Converter = null,
			Getter = (object obj) => ((Meadow)obj).Settings,
			Setter = (object obj, GameSettings? value) =>
			{
				((Meadow)obj).Settings = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Settings",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Meadow).GetProperty("Settings", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(GameSettings), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<List<Player>> propertyInfo3 = new JsonPropertyInfoValues<List<Player>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Meadow),
			Converter = null,
			Getter = (object obj) => ((Meadow)obj).Players,
			Setter = (object obj, List<Player>? value) =>
			{
				((Meadow)obj).Players = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Players",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Meadow).GetProperty("Players", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Player>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<Guid> propertyInfo4 = new JsonPropertyInfoValues<Guid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Meadow),
			Converter = null,
			Getter = (object obj) => ((Meadow)obj).Active,
			Setter = (object obj, Guid value) =>
			{
				((Meadow)obj).Active = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Active",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Meadow).GetProperty("Active", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Guid), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsRequired = true;
		JsonPropertyInfoValues<Player> propertyInfo5 = new JsonPropertyInfoValues<Player>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Meadow),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Current",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Meadow).GetProperty("Current", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Player), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		return array;
	}

	private void MeadowSerializeHandler(Utf8JsonWriter writer, Meadow? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_Version, value.Version);
		writer.WritePropertyName(PropName_Settings);
		GameSettingsSerializeHandler(writer, value.Settings);
		writer.WritePropertyName(PropName_Players);
		ListPlayerSerializeHandler(writer, value.Players);
		writer.WriteString(PropName_Active, value.Active);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Palette> Create_Palette(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Palette> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Palette>(options, JsonMetadataServices.GetEnumConverter<Palette>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Player> Create_Player(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Player> jsonTypeInfo))
		{
			JsonObjectInfoValues<Player> objectInfo = new JsonObjectInfoValues<Player>
			{
				ObjectCreator = () => new Player(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PlayerPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Player).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = PlayerSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PlayerPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<Guid> propertyInfo = new JsonPropertyInfoValues<Guid>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Id,
			Setter = (object obj, Guid value) =>
			{
				((Player)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Guid), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Nickname,
			Setter = (object obj, string? value) =>
			{
				((Player)obj).Nickname = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Nickname",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Nickname", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Avatar,
			Setter = (object obj, string? value) =>
			{
				((Player)obj).Avatar = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Avatar",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Avatar", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<Accent> propertyInfo4 = new JsonPropertyInfoValues<Accent>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Accent,
			Setter = (object obj, Accent value) =>
			{
				((Player)obj).Accent = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Accent",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Accent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Accent), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsRequired = true;
		JsonPropertyInfoValues<CardBack> propertyInfo5 = new JsonPropertyInfoValues<CardBack>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Back,
			Setter = (object obj, CardBack value) =>
			{
				((Player)obj).Back = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Back",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Back", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(CardBack), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsRequired = true;
		JsonPropertyInfoValues<CardTheme> propertyInfo6 = new JsonPropertyInfoValues<CardTheme>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Theme,
			Setter = (object obj, CardTheme value) =>
			{
				((Player)obj).Theme = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Theme",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Theme", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(CardTheme), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Unlocked,
			Setter = (object obj, int value) =>
			{
				((Player)obj).Unlocked = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Unlocked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Unlocked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsRequired = true;
		JsonPropertyInfoValues<Dictionary<int, int>> propertyInfo8 = new JsonPropertyInfoValues<Dictionary<int, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Stars,
			Setter = (object obj, Dictionary<int, int>? value) =>
			{
				((Player)obj).Stars = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stars",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Stars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<int, int>), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsRequired = true;
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<List<Result>> propertyInfo9 = new JsonPropertyInfoValues<List<Result>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).History,
			Setter = (object obj, List<Result>? value) =>
			{
				((Player)obj).History = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "History",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("History", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Result>), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsRequired = true;
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<Round> propertyInfo10 = new JsonPropertyInfoValues<Round>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Game,
			Setter = (object obj, Round? value) =>
			{
				((Player)obj).Game = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Game",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Game", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Round), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Hints,
			Setter = (object obj, int value) =>
			{
				((Player)obj).Hints = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hints",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Hints", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Shuffles,
			Setter = (object obj, int value) =>
			{
				((Player)obj).Shuffles = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shuffles",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Shuffles", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Player),
			Converter = null,
			Getter = (object obj) => ((Player)obj).Peeks,
			Setter = (object obj, int value) =>
			{
				((Player)obj).Peeks = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Peeks",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Player).GetProperty("Peeks", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsRequired = true;
		return array;
	}

	private void PlayerSerializeHandler(Utf8JsonWriter writer, Player? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_Id, value.Id);
		writer.WriteString(PropName_Nickname, value.Nickname);
		writer.WriteString(PropName_Avatar, value.Avatar);
		writer.WritePropertyName(PropName_Accent);
		JsonSerializer.Serialize(writer, value.Accent, Accent);
		writer.WritePropertyName(PropName_Back);
		JsonSerializer.Serialize(writer, value.Back, CardBack);
		writer.WritePropertyName(PropName_Theme);
		JsonSerializer.Serialize(writer, value.Theme, CardTheme);
		writer.WriteNumber(PropName_Unlocked, value.Unlocked);
		writer.WritePropertyName(PropName_Stars);
		JsonSerializer.Serialize(writer, value.Stars, DictionaryInt32Int32);
		writer.WritePropertyName(PropName_History);
		ListResultSerializeHandler(writer, value.History);
		writer.WritePropertyName(PropName_Game);
		RoundSerializeHandler(writer, value.Game);
		writer.WriteNumber(PropName_Hints, value.Hints);
		writer.WriteNumber(PropName_Shuffles, value.Shuffles);
		writer.WriteNumber(PropName_Peeks, value.Peeks);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Result> Create_Result(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Result> jsonTypeInfo))
		{
			JsonObjectInfoValues<Result> objectInfo = new JsonObjectInfoValues<Result>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new Result((DateTimeOffset)args[0], (int)args[1], (int)args[2], (int)args[3], (int)args[4], (long)args[5]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => ResultPropInit(options),
				ConstructorParameterMetadataInitializer = ResultCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(Result).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[6]
				{
					typeof(DateTimeOffset),
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(long)
				}, null),
				SerializeHandler = ResultSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ResultPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<DateTimeOffset> propertyInfo = new JsonPropertyInfoValues<DateTimeOffset>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Date,
			Setter = (object obj, DateTimeOffset value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Date",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetProperty("Date", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DateTimeOffset), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Stage,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetProperty("Stage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Points,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Points",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetProperty("Points", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Stars,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stars",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetProperty("Stars", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Moves,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Moves",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetProperty("Moves", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Milliseconds,
			Setter = (object obj, long value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Milliseconds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetProperty("Milliseconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void ResultSerializeHandler(Utf8JsonWriter writer, Result? value)
	{
		if ((object)value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_Date, value.Date);
		writer.WriteNumber(PropName_Stage, value.Stage);
		writer.WriteNumber(PropName_Points, value.Points);
		writer.WriteNumber(PropName_Stars, value.Stars);
		writer.WriteNumber(PropName_Moves, value.Moves);
		writer.WriteNumber(PropName_Milliseconds, value.Milliseconds);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ResultCtorParamInit()
	{
		return new JsonParameterInfoValues[6]
		{
			new JsonParameterInfoValues
			{
				Name = "Date",
				ParameterType = typeof(DateTimeOffset),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Stage",
				ParameterType = typeof(int),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Points",
				ParameterType = typeof(int),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Stars",
				ParameterType = typeof(int),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Moves",
				ParameterType = typeof(int),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "Milliseconds",
				ParameterType = typeof(long),
				Position = 5,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<Round> Create_Round(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Round> jsonTypeInfo))
		{
			JsonObjectInfoValues<Round> objectInfo = new JsonObjectInfoValues<Round>
			{
				ObjectCreator = () => new Round(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RoundPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Round).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = RoundSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RoundPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Stage,
			Setter = (object obj, int value) =>
			{
				((Round)obj).Stage = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Stage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsRequired = true;
		JsonPropertyInfoValues<CardTheme> propertyInfo2 = new JsonPropertyInfoValues<CardTheme>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Theme,
			Setter = (object obj, CardTheme value) =>
			{
				((Round)obj).Theme = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Theme",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Theme", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(CardTheme), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsRequired = true;
		JsonPropertyInfoValues<string[]> propertyInfo3 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Deck,
			Setter = (object obj, string[]? value) =>
			{
				((Round)obj).Deck = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Deck",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Deck", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string[]), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsRequired = true;
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<bool[]> propertyInfo4 = new JsonPropertyInfoValues<bool[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Matched,
			Setter = (object obj, bool[]? value) =>
			{
				((Round)obj).Matched = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Matched",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Matched", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool[]), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsRequired = true;
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).First,
			Setter = (object obj, int value) =>
			{
				((Round)obj).First = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "First",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("First", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Second,
			Setter = (object obj, int value) =>
			{
				((Round)obj).Second = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Second",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Second", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsRequired = true;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Hint,
			Setter = (object obj, string? value) =>
			{
				((Round)obj).Hint = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hint",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Hint", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).RevealMs,
			Setter = (object obj, int value) =>
			{
				((Round)obj).RevealMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RevealMs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("RevealMs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Peek,
			Setter = (object obj, bool value) =>
			{
				((Round)obj).Peek = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Peek",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Peek", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsRequired = true;
		JsonPropertyInfoValues<long> propertyInfo10 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).ElapsedMs,
			Setter = (object obj, long value) =>
			{
				((Round)obj).ElapsedMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ElapsedMs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("ElapsedMs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Moves,
			Setter = (object obj, int value) =>
			{
				((Round)obj).Moves = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Moves",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Moves", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Combo,
			Setter = (object obj, int value) =>
			{
				((Round)obj).Combo = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Combo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Combo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsRequired = true;
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Points,
			Setter = (object obj, int value) =>
			{
				((Round)obj).Points = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Points",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Points", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsRequired = true;
		JsonPropertyInfoValues<bool> propertyInfo14 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Paused,
			Setter = (object obj, bool value) =>
			{
				((Round)obj).Paused = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Paused",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Paused", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsRequired = true;
		JsonPropertyInfoValues<Result> propertyInfo15 = new JsonPropertyInfoValues<Result>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Round),
			Converter = null,
			Getter = (object obj) => ((Round)obj).Finish,
			Setter = (object obj, Result? value) =>
			{
				((Round)obj).Finish = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Finish",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Round).GetProperty("Finish", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Result), Array.Empty<Type>(), null)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsRequired = true;
		return array;
	}

	private void RoundSerializeHandler(Utf8JsonWriter writer, Round? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_Stage, value.Stage);
		writer.WritePropertyName(PropName_Theme);
		JsonSerializer.Serialize(writer, value.Theme, CardTheme);
		writer.WritePropertyName(PropName_Deck);
		StringArraySerializeHandler(writer, value.Deck);
		writer.WritePropertyName(PropName_Matched);
		BooleanArraySerializeHandler(writer, value.Matched);
		writer.WriteNumber(PropName_First, value.First);
		writer.WriteNumber(PropName_Second, value.Second);
		writer.WriteString(PropName_Hint, value.Hint);
		writer.WriteNumber(PropName_RevealMs, value.RevealMs);
		writer.WriteBoolean(PropName_Peek, value.Peek);
		writer.WriteNumber(PropName_ElapsedMs, value.ElapsedMs);
		writer.WriteNumber(PropName_Moves, value.Moves);
		writer.WriteNumber(PropName_Combo, value.Combo);
		writer.WriteNumber(PropName_Points, value.Points);
		writer.WriteBoolean(PropName_Paused, value.Paused);
		writer.WritePropertyName(PropName_Finish);
		ResultSerializeHandler(writer, value.Finish);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<int, int>> Create_DictionaryInt32Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, int>>
			{
				ObjectCreator = () => new Dictionary<int, int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, int>, int, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<Player>> Create_ListPlayer(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<Player>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Player>> collectionInfo = new JsonCollectionInfoValues<List<Player>>
			{
				ObjectCreator = () => new List<Player>(),
				SerializeHandler = ListPlayerSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Player>, Player>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListPlayerSerializeHandler(Utf8JsonWriter writer, List<Player>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			PlayerSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<Result>> Create_ListResult(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<Result>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Result>> collectionInfo = new JsonCollectionInfoValues<List<Result>>
			{
				ObjectCreator = () => new List<Result>(),
				SerializeHandler = ListResultSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Result>, Result>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListResultSerializeHandler(Utf8JsonWriter writer, List<Result>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			ResultSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<DateTimeOffset> Create_DateTimeOffset(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DateTimeOffset> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTimeOffset>(options, JsonMetadataServices.DateTimeOffsetConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Guid> Create_Guid(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Guid> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Guid>(options, JsonMetadataServices.GuidConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string[]> Create_StringArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<string[]> collectionInfo = new JsonCollectionInfoValues<string[]>
			{
				ObjectCreator = null,
				SerializeHandler = StringArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void StringArraySerializeHandler(Utf8JsonWriter writer, string[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
	}

	public MeadowJson()
		: base(null)
	{
	}

	public MeadowJson(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(bool[]))
		{
			return Create_BooleanArray(options);
		}
		if (type == typeof(Accent))
		{
			return Create_Accent(options);
		}
		if (type == typeof(Backup))
		{
			return Create_Backup(options);
		}
		if (type == typeof(CardBack))
		{
			return Create_CardBack(options);
		}
		if (type == typeof(CardTheme))
		{
			return Create_CardTheme(options);
		}
		if (type == typeof(GameSettings))
		{
			return Create_GameSettings(options);
		}
		if (type == typeof(Meadow))
		{
			return Create_Meadow(options);
		}
		if (type == typeof(Palette))
		{
			return Create_Palette(options);
		}
		if (type == typeof(Player))
		{
			return Create_Player(options);
		}
		if (type == typeof(Result))
		{
			return Create_Result(options);
		}
		if (type == typeof(Round))
		{
			return Create_Round(options);
		}
		if (type == typeof(Dictionary<int, int>))
		{
			return Create_DictionaryInt32Int32(options);
		}
		if (type == typeof(List<Player>))
		{
			return Create_ListPlayer(options);
		}
		if (type == typeof(List<Result>))
		{
			return Create_ListResult(options);
		}
		if (type == typeof(DateTimeOffset))
		{
			return Create_DateTimeOffset(options);
		}
		if (type == typeof(Guid))
		{
			return Create_Guid(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(string[]))
		{
			return Create_StringArray(options);
		}
		return null;
	}
}
