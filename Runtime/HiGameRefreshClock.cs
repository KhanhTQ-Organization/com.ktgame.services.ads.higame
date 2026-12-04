using System;
using UnityEngine;

namespace com.ktgame.services.ads.higame
{
    internal sealed class HiGameRefreshClock : MonoBehaviour
    {
        internal event Action<float> Tick;
        private void Update() => Tick?.Invoke(Time.unscaledDeltaTime);
    }
}
