using System;
using Newtonsoft.Json.Linq;

namespace com.ktgame.services.ads.higame
{
    public enum BannerMRecMode { Off, On, OffMax }

    public sealed class HiGameAdRules : IPublisherAdRules
    {
        private readonly Func<string, string> read;
        private readonly Func<bool> organicSource;

        internal HiGameAdRules(Func<string, string> read, Func<bool> organicSource = null)
        {
            this.read = read;
            this.organicSource = organicSource;
        }

        public bool InterstitialEnabled => Flag("inter_ad_on_off", true);
        public bool AppOpenEnabled => Flag("open_ad_on_off", false);
        public bool MRecEnabled => Flag("mrec_ad_on_off", true);
        public int BannerInterval => Interval("refresh_time_banner");
        public int MRecInterval => Interval("refresh_time_mrec");
        public bool BannerEnabled => string.Equals(GroupValue("banner_ad_on_off", "ON"), "ON", StringComparison.OrdinalIgnoreCase);
        public BannerMRecMode BannerMode => GroupValue("banner_mrec_on_off", Organic ? "OFF" : "ON").ToUpperInvariant() switch
        {
            "ON" => BannerMRecMode.On, "OFF" => BannerMRecMode.Off, _ => BannerMRecMode.OffMax
        };

        private static bool missingSessionLogged;
        
        private static com.ktgame.services.ads.publisher.AdCappingSession Session()
        {
            var session = HiGameAdSession.Current;
            if (session == null && !missingSessionLogged)
            {
                missingSessionLogged = true;
                UnityEngine.Debug.LogWarning("[HiGameAds] AdCappingSession is not initialized; fullscreen ads are blocked until AdService initializes the HiGame extension.");
            }
            return session;
        }

        public bool CanShowInterstitial(bool organic, bool ready, bool removedAds, com.ktgame.ads.core.AdPlacement placement)
        {
            var session = Session();
            if (removedAds || !InterstitialEnabled || session == null || session.FullscreenBusy) return false;
            HiGameAdTracking.Interstitial(e => e.EventCallShow, placement);
            if (!session.CanShowInterstitial(organic)) return false;
            HiGameAdTracking.Interstitial(e => e.EventPassedCapping, placement);
            if (!ready) return false;
            HiGameAdTracking.Interstitial(e => e.EventAvailable, placement);
            return true;
        }

        public bool CanShowAppOpen(bool organic, bool ready, bool removedAds) =>
            !removedAds && AppOpenEnabled && ready && Session()?.CanShowAppOpen(organic) == true;

        public bool CanShowRewarded(bool ready, com.ktgame.ads.core.AdPlacement placement)
        {
            if (Session()?.FullscreenBusy != false) return false;
            HiGameAdTracking.Rewarded(e => e.EventCallShow, placement);
            if (!ready) return false;
            HiGameAdTracking.Rewarded(e => e.EventAvailable, placement);
            return true;
        }

        public bool AppOpenAllowedAt(bool resume) => Flag(resume ? "hg_open_ad_resume" : "hg_open_ad_splash", true);

        public bool PauseBannerRefresh { get; set; }
        public bool PauseMRecRefresh { get; set; }
        private bool Organic => organicSource == null || organicSource();

        private string GroupValue(string key, string fallback)
        {
            var json = read(key);
            if (string.IsNullOrWhiteSpace(json)) return fallback;
            try { return JObject.Parse(json)[Organic ? "organic" : "others"]?.ToString().Trim() ?? fallback; }
            catch (Newtonsoft.Json.JsonException) { return fallback; }
        }

        private bool Flag(string key, bool fallback) =>
            bool.TryParse(read(key), out var value) ? value : fallback;
        private int Interval(string key) =>
            int.TryParse(read(key), out var value) && value >= 0 ? value : 10;
    }
}
