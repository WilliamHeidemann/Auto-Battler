using Simulation;
using Simulation.Models;
using Simulation.Models.Enums;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Presentation
{
    public class UnitPresentation : MonoBehaviour
    {
        [SerializeField] private PanelRenderer _healthBarPanelRenderer;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        
        private Unit _unit;
        private int _startingHealth;
        private VisualElement _healthBarFill;

        public Unit Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                _startingHealth = value.Health;
            }
        }

        public void SetSprite(Sprite sprite, Alignment alignment)
        {
            _spriteRenderer.sprite = sprite;
            _spriteRenderer.flipX = alignment == Alignment.Evil;
        }

        private void OnEnable()
        {
            _healthBarPanelRenderer.RegisterUIReloadCallback(OnHealthBarReloaded);
        }

        private void OnDisable()
        {
            _healthBarPanelRenderer.UnregisterUIReloadCallback(OnHealthBarReloaded);
            _healthBarFill = null;
        }

        private void OnHealthBarReloaded(PanelRenderer renderer, VisualElement root, int version)
        {
            if (root == null)
            {
                _healthBarFill = null;
                return;
            }

            _healthBarFill = root.Q<VisualElement>("Green");
            if (_healthBarFill == null)
                Debug.LogError("Health bar is missing its Green element.", this);
        }

        private void Update()
        {
            transform.position = Unit.Position;
            
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Unit.ChangeHealth(-75);
                Debug.Log(Unit.Health);
            }

            if (Unit.Health <= 0) gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_healthBarFill != null)
            {
                float fraction = _startingHealth > 0 ? Mathf.Clamp01((float)Unit.Health / _startingHealth) : 0f;
                _healthBarFill.style.width = Length.Percent(fraction * 100f);
            }
        }
    }
}