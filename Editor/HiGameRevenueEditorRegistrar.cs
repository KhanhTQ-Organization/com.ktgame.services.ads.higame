using com.ktgame.services.ads.editor;
using UnityEditor;
using UnityEngine;

namespace com.ktgame.services.ads.higame.editor
{
	[InitializeOnLoad]
	internal static class HiGameRevenueEditorRegistrar
	{
		static HiGameRevenueEditorRegistrar()
		{
			AdPublisherRevenueRegistry.Register("HIGAME", () => RevenueAdSetting.LoadPublisherProfile("HiGameRevenueAdSetting"));
		}
	}
}
