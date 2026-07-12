using UnityEngine;
using ClashTico.Domain.Entities;

namespace ClashTico.Presentation.Units
{
    public class HealthBarView : MonoBehaviour
    {
        private Unit _unit;
        private Transform _fill;

        public void Bind(Unit unit)
        {
            _unit = unit;
            _fill = transform.Find("BarFill");
        }

        private void LateUpdate()
        {
            if (_unit == null || _fill == null) return;
            float ratio = _unit.MaxHp > 0 ? Mathf.Clamp01((float)_unit.CurrentHp / _unit.MaxHp) : 0f;
            _fill.localScale = new Vector3(ratio, 1f, 1f);
            var sr = _fill.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = ratio > 0.5f ? Color.green : (ratio > 0.25f ? Color.yellow : Color.red);
            }
        }
    }
}