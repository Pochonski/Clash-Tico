using UnityEngine;
using UnityEngine.InputSystem;
using ClashTico.Application.Services;

namespace ClashTico.Presentation.Wireup
{
    public class UnityInputService : IInputService
    {
        public bool IsClicked() =>
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        public bool IsRightClicked() =>
            Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

        public bool IsDragging() =>
            Mouse.current != null && Mouse.current.rightButton.isPressed;

        public float PanDeltaX =>
            Mouse.current != null ? Mouse.current.delta.ReadValue().x : 0f;

        public float PanDeltaY =>
            Mouse.current != null ? Mouse.current.delta.ReadValue().y : 0f;

        public float ZoomDelta =>
            Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;

        public (float worldX, float worldY) GetMouseWorldPosition()
        {
            var mouse = Mouse.current;
            var cam = Camera.main;
            if (mouse == null || cam == null) return (0f, 0f);
            var screen = mouse.position.ReadValue();
            var world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            return (world.x, world.y);
        }
    }
}