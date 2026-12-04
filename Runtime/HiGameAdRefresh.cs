using System;
using com.ktgame.ads.core;

namespace com.ktgame.services.ads.higame
{
    internal sealed class HiGameAdRefresh : IDisposable
    {
        private readonly HiGameRefreshClock clock;
        private readonly IAdRefreshControl adapter;
        private readonly Func<bool> isPaused;
        private readonly Func<int> intervalSeconds;
        private readonly bool manual;
        private bool visible, paused;
        private float elapsed, nextIntervalRead;
        private int interval;

        public HiGameAdRefresh(HiGameRefreshClock clock, IAdRefreshControl adapter, bool manual,
            Func<bool> isPaused, Func<int> intervalSeconds)
        {
            this.clock = clock;
            this.adapter = adapter;
            this.manual = manual;
            this.isPaused = isPaused;
            this.intervalSeconds = intervalSeconds;
            adapter.SetAutoRefresh(!manual);
            if (clock != null) clock.Tick += Tick;
        }

        public void Show()
        {
            visible = true;
            paused = isPaused();
            adapter.SetAutoRefresh(!manual && !paused);
        }

        public void Hide() => visible = false;

        internal void Tick(float delta)
        {
            if (!visible) return;
            var shouldPause = isPaused();
            if (paused != shouldPause)
            {
                paused = shouldPause;
                if (!manual) adapter.SetAutoRefresh(!paused);
            }
            if (paused || !manual) return;
            nextIntervalRead -= delta;
            if (nextIntervalRead <= 0)
            {
                interval = intervalSeconds();
                nextIntervalRead = 1;
            }
            if (interval <= 0)
            {
                elapsed = 0;
                return;
            }
            elapsed += delta;
            if (elapsed < interval) return;
            elapsed = 0;
            adapter.Refresh();
        }

        public void Dispose()
        {
            if (clock != null) clock.Tick -= Tick;
        }
    }
}
