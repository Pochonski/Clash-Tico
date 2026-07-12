namespace ClashTico.Application.Services
{
    public interface IInputService
    {
        bool IsClicked();
        bool IsRightClicked();
        bool IsDragging();
        float PanDeltaX { get; }
        float PanDeltaY { get; }
        float ZoomDelta { get; }
        (float worldX, float worldY) GetMouseWorldPosition();
    }
}
