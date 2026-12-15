using Presentation.UIToolkit;
using Simulation.Abilities;
using Simulation.Models;
using Simulation.Models.Enums;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation
{
    public class UnitPresentation : MonoBehaviour
    {
        [SerializeField] private PanelRenderer _healthBarPanelRenderer;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private VisualElement _healthBarFill;
        private CooldownRadial _cooldownRadial;
        private VisualElement _icon;

        public Unit Unit { get; set; }
        public Sprite WeaponIcon { get; set; }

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
        }

        private void OnHealthBarReloaded(PanelRenderer renderer, VisualElement root, int version)
        {
            _healthBarFill = root.Q<VisualElement>("Green");
            _cooldownRadial = root.Q<CooldownRadial>("Cooldown");
            _icon = root.Q<VisualElement>("Ability");
            _icon.style.backgroundImage = new StyleBackground(WeaponIcon);
        }

        private void Update()
        {
            transform.position = Unit.Position;
            if (Unit.Health.IsDead) gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            _healthBarFill.style.width = Length.Percent(Unit.Health.Ratio * 100f);

            if (Unit.Ability is ICooldownAbility cooldownAbility)
            {
                _cooldownRadial.Progress = cooldownAbility.Cooldown.Ratio;
            }
        }
    }
}