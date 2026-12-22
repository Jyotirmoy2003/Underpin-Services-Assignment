using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Presentation
{
    /// <summary>Throws a fountain of winning symbols out of the machine.</summary>
    /// <remarks>
    /// Particle systems do not draw on an overlay canvas, so this moves a fixed pool of UI images.
    /// Nothing is instantiated after start-up.
    /// </remarks>
    public sealed class SymbolBurst : MonoBehaviour
    {
        private struct Particle
        {
            public Image Image;
            public Vector2 Velocity;
            public float AngularVelocity;
            public float Delay;
            public float Age;
        }

        [SerializeField] private Image _particlePrefab;
        [SerializeField, Min(1)] private int _capacity = 60;
        [SerializeField, Min(0.1f)] private float _lifetime = 1.8f;
        [SerializeField] private float _gravity = 2400f;
        [SerializeField] private Vector2 _launchSpeed = new Vector2(900f, 1700f);
        [SerializeField, Range(0f, 90f)] private float _spreadAngle = 38f;
        [Tooltip("The burst is released over this time instead of all at once.")]
        [SerializeField, Min(0f)] private float _emissionTime = 0.6f;

        private readonly List<Particle> _particles = new List<Particle>();
        private int _activeCount;

        private void Awake()
        {
            for (int i = 0; i < _capacity; i++)
            {
                Image image = Instantiate(_particlePrefab, transform);
                image.enabled = false;
                _particles.Add(new Particle { Image = image });
            }
        }

        public void Play(Sprite sprite, int count)
        {
            _activeCount = Mathf.Min(count, _capacity);
            for (int i = 0; i < _capacity; i++)
            {
                Particle particle = _particles[i];
                particle.Image.enabled = false;
                if (i < _activeCount)
                {
                    particle.Image.sprite = sprite;
                    Launch(ref particle);
                }

                _particles[i] = particle;
            }
        }

        // UnityEngine.Random is fine here because this is decoration and never affects an outcome.
        private void Launch(ref Particle particle)
        {
            float angle = Random.Range(-_spreadAngle, _spreadAngle) * Mathf.Deg2Rad;
            float speed = Random.Range(_launchSpeed.x, _launchSpeed.y);
            particle.Velocity = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * speed;
            particle.AngularVelocity = Random.Range(-360f, 360f);
            particle.Delay = Random.Range(0f, _emissionTime);
            particle.Age = 0f;
            particle.Image.rectTransform.anchoredPosition = Vector2.zero;
            particle.Image.rectTransform.localScale = Vector3.one * Random.Range(0.6f, 1.1f);
        }

        private void Update()
        {
            for (int i = 0; i < _activeCount; i++)
            {
                Particle particle = _particles[i];
                Advance(ref particle, Time.deltaTime);
                _particles[i] = particle;
            }
        }

        private void Advance(ref Particle particle, float deltaTime)
        {
            particle.Age += deltaTime;
            float time = particle.Age - particle.Delay;
            bool isVisible = time >= 0f && time < _lifetime;
            particle.Image.enabled = isVisible;
            if (!isVisible)
            {
                return;
            }

            particle.Velocity += Vector2.down * (_gravity * deltaTime);
            RectTransform rect = particle.Image.rectTransform;
            rect.anchoredPosition += particle.Velocity * deltaTime;
            rect.Rotate(0f, 0f, particle.AngularVelocity * deltaTime);
            particle.Image.color = new Color(1f, 1f, 1f, Mathf.Clamp01((_lifetime - time) / 0.4f));
        }
    }
}
