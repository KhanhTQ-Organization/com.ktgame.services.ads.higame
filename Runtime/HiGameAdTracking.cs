using System;
using com.ktgame.ads.core;
using com.ktgame.services.ads.publisher;

namespace com.ktgame.services.ads.higame
{
	public static class HiGameAdTracking
	{
		public static void OfferRewarded(AdPlacement placement) =>
			PublisherAdTracking.Current?.OfferRewarded(placement);

		public static void Interstitial(Func<RevenueInterstitialData, string> name, AdPlacement placement = null, AdError error = null) =>
			PublisherAdTracking.Current?.Interstitial(name, placement, error);

		public static void Rewarded(Func<RevenueRewardVideoData, string> name, AdPlacement placement = null, AdError error = null) =>
			PublisherAdTracking.Current?.Rewarded(name, placement, error);
	}
}
