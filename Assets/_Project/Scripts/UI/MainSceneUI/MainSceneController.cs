using UnityEngine;
using BlastGame.Core;

namespace BlastGame.UI.MainSceneUI
{
    /// <summary>MainScene'in kompozisyon kökü. Bağımlılıkları burada elle enjekte edilir.</summary>
    public sealed class MainSceneController : MonoBehaviour
    {
        [SerializeField] private LevelButtonView _levelButton;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            _levelButton.Initialize(game.Progress, game.Tween, game.StartCurrentLevel);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            // Editor menüsünden seviye değiştirildiğinde metin anında güncellensin.
            if (hasFocus) _levelButton.Refresh();
        }
    }
}
