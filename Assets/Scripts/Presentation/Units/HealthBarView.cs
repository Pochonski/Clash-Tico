using UnityEngine;
using ClashTico.Domain.Entities;

namespace ClashTico.Presentation.Units
{
    public class HealthBarView : MonoBehaviour
    {
        private IDamageable _target;
        private Transform _fill;

        public void Bind(IDamageable target)
        {
            _target = target;
            _fill = transform.Find("BarFill");
        }

        private void LateUpdate()
        {
            if (_target == null || _fill == null) return;
            float ratio = _target.MaxHp > 0 ? Mathf.Clamp01((float)_target.CurrentHp / _target.MaxHp) : 0f;
            _fill.localScale = new Vector3(ratio, 1f, 1f);
            var sr = _fill.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = ratio > 0.5f ? Color.green : (ratio > 0.25f ? Color.yellow : Color.red);
            }
        }
    }
}