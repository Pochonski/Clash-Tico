namespace ClashTico.Application.Services
{
    public interface IUINavigationService
    {
        void ShowScreen(string screenName);
        void ShowModal(string modalName);
        void HideModal();
        void HideAll();
    }
}
