using RimWorld;
using UnityEngine;

namespace RimTalk.Memory.Utils;

public static class GenDateExtension
{
	public static string GetInGameHour12HString(long absTicks, Vector2 longLat)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int num = GenDate.HourOfDay(absTicks, longLat.x);
		int num2 = num % 12;
		if (num2 == 0)
		{
			num2 = 12;
		}
		return string.Format("{0}{1}", num2, (num < 12) ? "am" : "pm");
	}
}
