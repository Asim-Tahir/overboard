using System;
using UnityEngine;

namespace Overboard.Showroom
{
    public class ShowroomSelectionUIManager : MonoBehaviour
    {
        [SerializeField] private GameObject _characterPanel;
        [SerializeField] private GameObject _skateboardPanel;

        public event Action<bool> OnCharacterPanelChanged;
        public event Action<bool> OnSkateboardPanelChanged;

        public void ShowCharacterPanelOnly()
        {
            if (_characterPanel != null)
            {
                _characterPanel.SetActive(true);
                OnCharacterPanelChanged?.Invoke(true);
            }

            if (_skateboardPanel != null)
            {
                _skateboardPanel.SetActive(false);
                OnSkateboardPanelChanged?.Invoke(false);
            }
        }

        public void ShowSkateboardPanelOnly()
        {
            if (_skateboardPanel != null)
            {
                _skateboardPanel.SetActive(true);
                OnSkateboardPanelChanged?.Invoke(true);
            }

            if (_characterPanel != null)
            {
                _characterPanel.SetActive(false);
                OnCharacterPanelChanged?.Invoke(false);
            }
        }

        public void HideAllPanels()
        {
            if (_characterPanel != null)
            {
                _characterPanel.SetActive(false);
                OnCharacterPanelChanged?.Invoke(false);
            }

            if (_skateboardPanel != null)
            {
                _skateboardPanel.SetActive(false);
                OnSkateboardPanelChanged?.Invoke(false);
            }
        }

        private void Start()
        {
            ShowCharacterPanelOnly();
        }
    }
}
