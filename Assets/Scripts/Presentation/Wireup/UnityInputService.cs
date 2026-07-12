using UnityEngine;
using ClashTico.Application.Services;

namespace ClashTico.Presentation.Wireup
{
    public class UnityInputService : IInputService
    {
        public bool IsClicked() => Input.GetMouseButtonDown(0);
        public bool IsRightClicked() => Input.GetMouseButtonDown(1);
        public bool IsDragging() => Input.GetMouseButton(1);
        public float PanDeltaX => Input.GetAxisRaw("Mouse X");
        public float PanDeltaY => Input.GetAxisRaw("Mouse Y");
        public float ZoomDelta => Input.GetAxis("Mouse ScrollWheel");
        public (float worldX, float worldY) GetMouseWorldPosition()
        {
            var pos = Camera.main?.ScreenToWorldPoint(Input.mousePosition) ?? Vector3.zero;
            return (pos.x, pos.y);
        }
    }
}
