using System;
using Verse;

namespace RimTalk.Memory.AI;

public class ApiConfig : IExposable
{
	public bool IsEnabled = true;

	public AIProvider Provider = AIProvider.Player2;

	public string ApiKey;

	public string CustomUrl;

	public string CustomModelName;

	public string URL
	{
		get
		{
			if (string.IsNullOrWhiteSpace(CustomUrl))
			{
				return Provider.GetEndpointUrl();
			}
			return CustomUrl;
		}
	}

	public bool IsValid
	{
		get
		{
			if (Provider != AIProvider.Player2)
			{
				if (!string.IsNullOrWhiteSpace(CustomModelName))
				{
					return Uri.IsWellFormedUriString(URL, UriKind.Absolute);
				}
				return false;
			}
			return true;
		}
	}

	public void ExposeData()
	{
		Scribe_Values.Look<bool>(ref IsEnabled, "IsEnabled", true, false);
		Scribe_Values.Look<AIProvider>(ref Provider, "Provider", AIProvider.Google, false);
		Scribe_Values.Look<string>(ref ApiKey, "ApiKey", (string)null, false);
		Scribe_Values.Look<string>(ref CustomUrl, "CustomUrl", (string)null, false);
		Scribe_Values.Look<string>(ref CustomModelName, "CustomModelName", (string)null, false);
	}
}
