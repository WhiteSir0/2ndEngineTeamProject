using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Key._00.Scripts {
    public class Dissolve : MonoBehaviour {
        [SerializeField] private ParticleSystem _particle;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [SerializeField] private float duration = 2f;
        private float _progress;
        private MaterialPropertyBlock _block;

        private void Awake() {
            _block = new MaterialPropertyBlock();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            _spriteRenderer.GetPropertyBlock(_block);
            _block.SetFloat("Dissolve", 0f);
            _spriteRenderer.SetPropertyBlock(_block);

            _particle.Stop();
            _progress = 0f;
        }

        private void StartDissolve() {
            StartCoroutine(DissolveCoroutine());
            _particle.Play();
        }

        private IEnumerator DissolveCoroutine() {
            _block.SetFloat("_Dissolve", 0f);
            float currentTime = 0f;
            while (currentTime <= duration) {
                currentTime += Time.deltaTime;
                _progress = Mathf.Clamp01(currentTime / duration);

                UpdateResolve(_progress);
                UpdateParticles(_progress);

                yield return null;
            }
            
            UpdateResolve(1f);
            _particle.Stop();
        }

        private void Update() {
            if (Keyboard.current.spaceKey.wasPressedThisFrame) {
                StartDissolve();
            }
        }


        private void UpdateResolve(float progress) {
            _spriteRenderer.GetPropertyBlock(_block);
            _block.SetFloat("_Dissolve", progress);
            _spriteRenderer.SetPropertyBlock(_block);
        }

        private void UpdateParticles(float progress) {
            Bounds bounds = _spriteRenderer.bounds;
            float y = Mathf.Lerp(bounds.max.y, bounds.min.y, progress);

            Vector3 pos = _particle.transform.position;
            pos.x = bounds.center.x;
            pos.y = y;

            _particle.transform.position = pos;
        }
    }
}