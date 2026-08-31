using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>Tween motoru seçimi tek noktada yapılır.
    /// BLASTGAME_DOTWEEN tanımlıysa DOTween, değilse saf coroutine motoru döner.</summary>
    public static class TweenRunnerFactory
    {
        public static ITweenRunner Create(GameObject host)
        {
            if (host == null) throw new System.ArgumentNullException(nameof(host));
#if BLASTGAME_DOTWEEN
            return host.AddComponent<DotweenRunner>();
#else
            return host.AddComponent<CoroutineTweenRunner>();
#endif
        }
    }
}
