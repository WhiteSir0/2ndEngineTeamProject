using UnityEngine;
using UnityEngine.InputSystem;

namespace Key.VFX {
    public class SlashHitEffect : MonoBehaviour {
        [SerializeField] private Transform _swingRoot;
        [SerializeField] private MeshRenderer _slash;
        [SerializeField] private MeshRenderer _echo;
        [SerializeField] private MeshRenderer _flash;
        [SerializeField] private MeshRenderer _ring;
        [SerializeField] private ParticleSystem _sparks;

        [SerializeField] private Vector3 _hitOffset = new Vector3(1.55f, 0.05f, 0f);
        [SerializeField, ColorUsage(true, true)] private Color _slashColor = new Color(0.2f, 2.4f, 3.6f, 1f);
        [SerializeField, ColorUsage(true, true)] private Color _impactColor = new Color(4f, 1.6f, 0.3f, 1f);
        [SerializeField, Min(0.05f)] private float _slashDuration = 0.26f;
        [SerializeField, Min(0f)] private float _hitDelay = 0.115f;
        [SerializeField, Min(0.4f)] private float _repeatInterval = 1.25f;
        [SerializeField] private bool _autoPlay = true;
        [SerializeField] private bool _alternateDirection = true;

        private static readonly int _colorId = Shader.PropertyToID("_Color");
        private static readonly int _progressId = Shader.PropertyToID("_Progress");
        private static readonly int _opacityId = Shader.PropertyToID("_Opacity");
        private MaterialPropertyBlock _block;

        private float _elapsed = 10f;
        private float _nextPlayTime;
        private bool _hitPlayed;
        private int _sequence;

        private void Awake() {
            Stop();
        }

        private void OnEnable() {
            _nextPlayTime = Time.unscaledTime + 0.25f;
        }

        private void OnDisable() {
            Stop();
        }

        private void Update() {
            bool replay = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            replay |= Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            if (replay || (_autoPlay && Time.unscaledTime >= _nextPlayTime)) {
                Play();
            } else {
                _elapsed += Time.unscaledDeltaTime;
            }

            UpdateVisuals(_elapsed);
            if (!_hitPlayed && _elapsed >= _hitDelay) {
                EmitHit();
                _hitPlayed = true;
            }
        }

        [ContextMenu("Play Effect")]
        public void Play() {
            _sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _elapsed = 0f;
            _hitPlayed = false;
            _sequence++;
            _swingRoot.localScale = new Vector3(1f, _alternateDirection && _sequence % 2 == 0 ? -1f : 1f, 1f);
            _nextPlayTime = Time.unscaledTime + _repeatInterval;
            UpdateVisuals(0f);
        }

        public void PlayAt(Vector3 position, float angle) {
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
            Play();
        }

        public void Stop() {
            _elapsed = 10f;
            _hitPlayed = true;
            _slash.enabled = false;
            _echo.enabled = false;
            _flash.enabled = false;
            _ring.enabled = false;
            _sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void UpdateVisuals(float elapsed) {
            _block ??= new MaterialPropertyBlock();
            float progress = elapsed / _slashDuration;
            SetSurface(_slash, progress, 1f, _slashColor, progress > 0f && progress < 1f);
            float echoProgress = (elapsed - 0.025f) / (_slashDuration * 1.1f);
            SetSurface(_echo, echoProgress, 0.32f, _slashColor, echoProgress > 0f && echoProgress < 1f);

            float hitTime = elapsed - _hitDelay;
            float flashProgress = Mathf.Clamp01(hitTime / 0.16f);
            _flash.transform.localPosition = _hitOffset;
            _flash.transform.localScale = Vector3.one * Mathf.Lerp(1.7f, 0.35f, flashProgress);
            SetSurface(_flash, flashProgress, Mathf.Pow(1f - flashProgress, 1.7f),
                _impactColor, hitTime >= 0f && flashProgress < 1f);

            float ringProgress = Mathf.Clamp01(hitTime / 0.32f);
            _ring.transform.localPosition = _hitOffset;
            _ring.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 2.6f, ringProgress);
            SetSurface(_ring, ringProgress, Mathf.Pow(1f - ringProgress, 2f) * 0.65f,
                _impactColor, hitTime >= 0f && ringProgress < 1f);
        }

        private void SetSurface(MeshRenderer target, float progress, float opacity, Color color, bool visible) {
            target.enabled = visible;
            if (!visible) return;
            _block.Clear();
            _block.SetFloat(_progressId, progress);
            _block.SetFloat(_opacityId, opacity);
            _block.SetColor(_colorId, color);
            target.SetPropertyBlock(_block);
        }

        private void EmitHit() {
            _sparks.transform.position = _swingRoot.TransformPoint(_hitOffset);
            _sparks.Play();
        }
    }
}
