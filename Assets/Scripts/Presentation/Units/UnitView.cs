using UnityEngine;
using ClashTico.Domain.Entities;

namespace ClashTico.Presentation.Units
{
    public class UnitView : MonoBehaviour
    {
        public Unit Model { get; private set; }

        public void Bind(Unit unit)
        {
            Model = unit;
            var p = unit.Position;
            transform.position = new Vector3(p.X, 0f, p.Y);
            GetComponentInChildren<HealthBarView>()?.Bind(unit);
        }

        private void LateUpdate()
        {
            if (Model == null || Model.IsDead) return;
            var p = Model.Position;
            transform.position = new Vector3(p.X, 0f, p.Y);
        }
    }
}