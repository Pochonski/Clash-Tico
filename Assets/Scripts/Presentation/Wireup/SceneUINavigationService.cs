using System.Collections.Generic;
using UnityEngine;
using ClashTico.Application.Services;

namespace ClashTico.Presentation.Wireup
{
    public class SceneUINavigationService : IUINavigationService
    {
        private readonly Dictionary<string, GameObject> _screens = new Dictionary<string, GameObject>();
        private GameObject _activeModal;

        public void RegisterScreen(string name, GameObject screen)
        {
            if (screen == null) return;
            _screens[name] = screen;
            screen.SetActive(false);
        }

        public void ShowScreen(string screenName)
        {
            foreach (var kv in _screens)
                if (kv.Value != null) kv.Value.SetActive(false);
            if (_screens.TryGetValue(screenName, out var screen) && screen != null)
                screen.SetActive(true);
        }

        public void ShowModal(string modalName)
        {
            if (_screens.TryGetValue(modalName, out var modal) && modal != null)
            {
                _activeModal = modal;
                modal.SetActive(true);
            }
        }

        public void HideModal()
        {
            if (_activeModal != null)
            {
                _activeModal.SetActive(false);
                _activeModal = null;
            }
        }

        public void HideAll()
        {
            foreach (var kv in _screens)
                if (kv.Value != null) kv.Value.SetActive(false);
            _activeModal = null;
        }
    }
}
