using UnityEngine;
using ClashTico.Domain.Entities;

namespace ClashTico.Presentation.Towers
{
    public class TowerView : MonoBehaviour
    {
        public Tower Model { get; private set; }

        public void Bind(Tower tower)
        {
            Model = tower;
            var p = tower.Position;
            transform.position = new Vector3(p.X, p.Y, 0f);
        }

        private void LateUpdate()
        {
            if (Model == null || Model.IsDestroyed) return;
            var p = Model.Position;
            transform.position = new Vector3(p.X, p.Y, transform.position.z);
        }
    }
}