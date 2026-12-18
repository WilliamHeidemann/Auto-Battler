using Domain.Combat.Abilities;
using Domain.Models;
using Domain.Models.Enums;
using Presentation.UIToolkit;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation
{
    public class UnitPresentation : MonoBehaviour
    {
        [SerializeField] private PanelRenderer _healthBarPanelRenderer;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private VisualElement _healthBarFill;
        private VisualElement _castingBar;
        private VisualElement _castingBarFill;
        private CooldownRadial _cooldownRadial;
        private VisualElement _icon;

        public Unit Unit { get; set; }
        public Sprite WeaponIcon { get; set; }

        public void SetSprite(Sprite sprite, Alignment alignment)
        {
            _spriteRenderer.sprite = sprite;
            _spriteRenderer.flipX = alignment == Alignment.Evil;
            Bounds bounds = _spriteRenderer.bounds;
            Transform panel = _healthBarPanelRenderer.transform;
            panel.position = new Vector3(bounds.center.x, bounds.max.y + 0.3f, panel.position.z);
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
            _castingBar = root.Q<VisualElement>("CastingBar");
            _castingBarFill = root.Q<VisualElement>("CastingBarFill");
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

            bool isCasting = false;
            float castRatio = 0f;
            if (Unit.Ability1 is ICastAbility castAbility && castAbility.Cast.IsCasting)
            {
                isCasting = true;
                castRatio = Mathf.Clamp01(castAbility.Cast.Ratio);
            }

            _castingBar.EnableInClassList("battle-bar--hidden", !isCasting);
            _castingBarFill.style.width = Length.Percent(castRatio * 100f);

            if (Unit.Ability1 is ICooldownAbility cooldownAbility)
            {
                _cooldownRadial.Progress = cooldownAbility.Cooldown.Ratio;
            }
            else if (Unit.Inventory.HasWeapon(out Weapon weapon) && weapon.WeaponType != WeaponType.Staff)
            {
                _cooldownRadial.Progress = weapon.Cooldown.Ratio;
            }
        }
    }
}