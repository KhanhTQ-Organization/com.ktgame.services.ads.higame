using com.ktgame.ads.core;
using com.ktgame.services.ads.publisher;

[assembly: com.ktgame.services.ads.AdPublisher(typeof(com.ktgame.services.ads.higame.HiGameAdPublisherExtension))]

namespace com.ktgame.services.ads.higame
{
	[UnityEngine.Scripting.Preserve]
	public sealed class HiGameAdPublisherExtension : PublisherAdExtensionBase, IPublisherAdRulesProvider
	{
		public const string InterKey = "inter_ad_capping_time";
		public const string OpenKey = "open_ad_capping_time";

		internal const string DefaultInter = @"{""organic"":[120,200],""others"":[120,60]}";
		internal const string DefaultOpen = @"{""between_aoa_show"":{""organic"":[120,200],""others"":[120,60]},""after_other_ad"":{""organic"":[30],""others"":[30]}}";

		protected override string LegacyCappingKey(string key) => "hg_" + key;

		private HiGameAdRules rules;
		private HiGameRefreshClock clock;
		public HiGameAdRules Rules => rules;
		IPublisherAdRules IPublisherAdRulesProvider.Rules => rules;

		public override void OnInitializing(AdsContext context)
		{
			base.OnInitializing(context);
			rules = new HiGameAdRules(key => context?.Read(key), () => context == null || context.IsOrganic);
			var host = context?.Host;
			if (host != null)
			{
				var existing = host.GetComponent<HiGameRefreshClock>();
				clock = existing != null ? existing : host.gameObject.AddComponent<HiGameRefreshClock>();
			}
			else if ((TrackingPolicy?.manualBannerRefresh ?? true) || (TrackingPolicy?.manualMRecRefresh ?? true))
				UnityEngine.Debug.LogWarning("[HiGameAds] No host component; manual Banner/MREC refresh is disabled.");
		}

		public override IBannerAdapter DecorateBanner(IBannerAdapter adapter) =>
			adapter == null ? null : new HiGameBanner(base.DecorateBanner(adapter), rules, clock, TrackingPolicy?.manualBannerRefresh ?? true);

		public override IMRecAdapter DecorateMRec(IMRecAdapter adapter) =>
			adapter == null ? null : new HiGameMRec(base.DecorateMRec(adapter), rules, clock, TrackingPolicy?.manualMRecRefresh ?? true);

		public override string ProfileId => "HiGame";
		protected override string RevenueResourceName => "HiGameRevenueAdSetting";
		protected override string CappingProfileResourceName => "HiGameAdProfile";
		protected override string InterCappingKey => InterKey;
		protected override string OpenCappingKey => OpenKey;
		protected override string ParamPrefix => "hg_";
		protected override string DefaultInterCapping => DefaultInter;
		protected override string DefaultOpenCapping => DefaultOpen;
	}
}
