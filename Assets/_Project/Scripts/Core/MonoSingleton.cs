using UnityEngine;

namespace BlastGame.Core
{
    /// <summary>
    /// Sahne içi tekil MonoBehaviour tabanı.
    /// Persistent == true ise nesne kök seviyeye taşınır ve sahneler arası korunur.
    /// </summary>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        public static T Instance { get; private set; }

        /// <summary>Sahne değişiminde hayatta kalsın mı?</summary>
        protected virtual bool Persistent => false;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"[BlastGame] Duplicate {typeof(T).Name} destroyed on '{name}'.", this);
                Destroy(gameObject);
                return;
            }

            Instance = (T)this;

            if (Persistent)
            {
                transform.SetParent(null, true);
                DontDestroyOnLoad(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
