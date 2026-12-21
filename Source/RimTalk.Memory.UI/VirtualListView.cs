using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class VirtualListView<T> where T : class
{
	private List<T> items = new List<T>();

	private Func<T, float> getItemHeight;

	private Action<Rect, T, int> drawItem;

	private Vector2 scrollPosition;

	private readonly List<float> itemOffsets = new List<float>();

	private readonly List<float> itemHeights = new List<float>();

	private float totalHeight;

	public float ItemSpacing { get; set; } = 5f;

	public Vector2 ScrollPosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return scrollPosition;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			scrollPosition = value;
		}
	}

	public string EmptyLabel { get; set; } = "No items to display";

	public VirtualListView(Func<T, float> getItemHeight, Action<Rect, T, int> drawItem)
	{
		this.getItemHeight = getItemHeight ?? throw new ArgumentNullException("getItemHeight");
		this.drawItem = drawItem ?? throw new ArgumentNullException("drawItem");
	}

	public void SetItems(List<T> newItems)
	{
		items = newItems ?? new List<T>();
		RebuildLayout();
	}

	private void RebuildLayout()
	{
		itemOffsets.Clear();
		itemHeights.Clear();
		totalHeight = 0f;
		for (int i = 0; i < items.Count; i++)
		{
			itemOffsets.Add(totalHeight);
			float num = getItemHeight(items[i]);
			itemHeights.Add(num);
			totalHeight += num + ItemSpacing;
		}
	}

	public void Draw(Rect rect)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (items.Count == 0)
		{
			Text.Anchor = (TextAnchor)4;
			GUI.color = new Color(0.6f, 0.6f, 0.6f);
			Widgets.Label(rect, EmptyLabel);
			GUI.color = Color.white;
			Text.Anchor = (TextAnchor)0;
			return;
		}
		Rect val = new Rect(0f, 0f, rect.width - 16f, totalHeight);
		Widgets.BeginScrollView(rect, ref scrollPosition, val, true);
		float y = scrollPosition.y;
		float visibleBottom = y + rect.height;
		GetVisibleIndexRange(y, visibleBottom, out var startIndex, out var endIndex);
		for (int i = startIndex; i <= endIndex; i++)
		{
			float num = itemOffsets[i];
			float num2 = itemHeights[i];
			Rect arg = new Rect(0f, num, val.width, num2);
			drawItem(arg, items[i], i);
		}
		Widgets.EndScrollView();
	}

	public List<int> FindItemsInRange(float minY, float maxY)
	{
		List<int> list = new List<int>();
		if (items.Count == 0)
		{
			return list;
		}
		int num = FindFirstIndexAtOrBefore(minY);
		if (num < 0)
		{
			num = 0;
		}
		for (int i = num; i < items.Count; i++)
		{
			float num2 = itemOffsets[i];
			float num3 = num2 + itemHeights[i];
			if (num2 > maxY)
			{
				break;
			}
			if (num3 >= minY)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public string GetRenderStats(float viewportHeight)
	{
		if (items.Count == 0)
		{
			return "0/0 rendered";
		}
		float y = scrollPosition.y;
		float visibleBottom = y + viewportHeight;
		GetVisibleIndexRange(y, visibleBottom, out var startIndex, out var endIndex);
		int num = 0;
		if (endIndex >= startIndex)
		{
			num = endIndex - startIndex + 1;
		}
		return $"{num}/{items.Count} rendered";
	}

	private void GetVisibleIndexRange(float visibleTop, float visibleBottom, out int startIndex, out int endIndex)
	{
		startIndex = FindFirstIndexAtOrBefore(visibleTop);
		if (startIndex < 0)
		{
			startIndex = 0;
		}
		endIndex = FindLastIndexAtOrAfter(visibleBottom);
		if (endIndex < 0)
		{
			endIndex = items.Count - 1;
		}
		if (startIndex < 0)
		{
			startIndex = 0;
		}
		if (endIndex >= items.Count)
		{
			endIndex = items.Count - 1;
		}
		if (endIndex < startIndex)
		{
			endIndex = startIndex;
		}
	}

	private int FindFirstIndexAtOrBefore(float y)
	{
		int num = 0;
		int num2 = items.Count - 1;
		int num3 = items.Count;
		while (num <= num2)
		{
			int num4 = (num + num2) / 2;
			if (itemOffsets[num4] + itemHeights[num4] >= y)
			{
				num3 = num4;
				num2 = num4 - 1;
			}
			else
			{
				num = num4 + 1;
			}
		}
		if (num3 == items.Count)
		{
			return items.Count - 1;
		}
		return num3;
	}

	private int FindLastIndexAtOrAfter(float y)
	{
		int num = 0;
		int num2 = items.Count - 1;
		int num3 = -1;
		while (num <= num2)
		{
			int num4 = (num + num2) / 2;
			if (itemOffsets[num4] <= y)
			{
				num3 = num4;
				num = num4 + 1;
			}
			else
			{
				num2 = num4 - 1;
			}
		}
		if (num3 < 0)
		{
			return 0;
		}
		return num3;
	}
}
