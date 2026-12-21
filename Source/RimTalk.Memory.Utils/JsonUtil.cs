using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace RimTalk.Memory.Utils;

public static class JsonUtil
{
	public static string SerializeToJson<T>(T obj)
	{
		using MemoryStream memoryStream = new MemoryStream();
		new DataContractJsonSerializer(typeof(T)).WriteObject((Stream)memoryStream, (object)obj);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static T DeserializeFromJson<T>(string json)
	{
		if (!TryDeserializeFromJson<T>(json, out var result, out var exception))
		{
			throw exception;
		}
		return result;
	}

	public static bool TryDeserializeFromJson<T>(string json, out T result, out Exception exception)
	{
		result = default;
		exception = null;
		if (string.IsNullOrWhiteSpace(json))
		{
			return false;
		}
		try
		{
			using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
			result = (T)dataContractJsonSerializer.ReadObject((Stream)stream);
			return true;
		}
		catch (Exception ex)
		{
			exception = ex;
			return false;
		}
	}
}
