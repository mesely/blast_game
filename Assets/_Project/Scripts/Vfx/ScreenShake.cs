// Assets/_Project/Scripts/Vfx/ScreenShake.cs
using System.Collections;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Kamerayı sönümlü sinüsle sarsar. Physics YOK, Animator YOK — tamamen kod
    /// (`[SPEC]` "should be implemented by coding, not Physics or Unity animations").
    /// </summary>
    public sealed class ScreenShake : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTransform;

        private Coroutine _running;
        private Vector3 _restPosition;

        private void Awake() => _restPosition = _cameraTransform.localPosition;

        public void Play(float amplitude, float duration)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(ShakeRoutine(amplitude, duration));
        }

        private IEnumerator ShakeRoutine(float amplitude, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float k = 1f - Mathf.Clamp01(elapsed / duration);   // sönüm
                float a = amplitude * k * k;
                _cameraTransform.localPosition = _restPosition + new Vector3(
                    Mathf.Sin(elapsed * 62f) * a,
                    Mathf.Sin(elapsed * 51f) * a,
                    0f);
                yield return null;
            }
            _cameraTransform.localPosition = _restPosition;
            _running = null;
        }
    }
}
