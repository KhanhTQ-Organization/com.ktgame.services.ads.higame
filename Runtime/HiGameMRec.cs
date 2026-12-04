using com.ktgame.ads.core;

namespace com.ktgame.services.ads.higame
{
    internal sealed class HiGameMRec : MRecDecorator
    {
        private readonly HiGameAdRules rules;
        private readonly HiGameAdRefresh refresh;

        internal HiGameMRec(IMRecAdapter adapter, HiGameAdRules rules, HiGameRefreshClock clock, bool manual) : base(adapter)
        {
            this.rules = rules;
            refresh = new HiGameAdRefresh(clock, this, manual, () => rules.PauseMRecRefresh, () => rules.MRecInterval);
        }

        public override void Show()
        {
            if (!rules.MRecEnabled) return;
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
