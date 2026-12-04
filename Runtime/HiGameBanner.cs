using com.ktgame.ads.core;

namespace com.ktgame.services.ads.higame
{
    internal sealed class HiGameBanner : BannerDecorator
    {
        private readonly HiGameAdRules rules;
        private readonly HiGameAdRefresh refresh;

        internal HiGameBanner(IBannerAdapter adapter, HiGameAdRules rules, HiGameRefreshClock clock, bool manual) : base(adapter)
        {
            this.rules = rules;
            refresh = new HiGameAdRefresh(clock, this, manual, () => rules.PauseBannerRefresh, () => rules.BannerInterval);
        }

        public override void Show()
        {
            if (!rules.BannerEnabled) return;
            base.Show();
            refresh.Show();
        }

        public override void Hide()
        {
            refresh.Hide();
            base.Hide();
        }

        public override void Dispose()
        {
            refresh.Dispose();
            base.Dispose();
        }
    }
}
