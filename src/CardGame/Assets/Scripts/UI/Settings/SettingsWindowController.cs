using System;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls;
using MIDIFrogs.CardGame.Assets.Scripts.UI.Settings.Views;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Settings
{
    public class SettingsWindowController : MonoBehaviour
    {
        [SerializeField] private Transform tabsRoot;
        [SerializeField] private Transform contentRoot;

        [SerializeField] private SettingViewFactory factory;
        [SerializeField] private Button tabButtonPrefab;
        [SerializeField] private SettingsSectionView sectionViewPrefab;
        [SerializeField] private SettingsControlsSectionView controlsSectionPrefab;
        [SerializeField] private Button resetButton;

        [SerializeField] private InputActionReference backAction;

        private SettingsService settingsService;

        public bool IsOpen => gameObject.activeSelf;

        public event Action OnClosed;

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            if (!IsOpen) return;
            ClearContent();
            gameObject.SetActive(false);

            if (settingsService != null)
            {
                settingsService.Controls?.Persist();
                SettingsApplier.Apply(settingsService);
            }

            OnClosed?.Invoke();
        }

        public void Initialize(SettingsService settings)
        {
            settingsService = settings;

            foreach (var section in settings.Sections)
            {
                CreateTab(section);
            }

            ShowSection(settings.Sections[0]);
        }

        private void OnEnable()
        {
            if (backAction != null && backAction.action != null)
            {
                backAction.action.performed += OnBack;
                backAction.action.Enable();
            }

            if (resetButton != null)
                resetButton.onClick.AddListener(OnReset);
        }

        private void OnDisable()
        {
            if (backAction != null && backAction.action != null)
            {
                backAction.action.performed -= OnBack;
            }

            if (resetButton != null)
                resetButton.onClick.RemoveListener(OnReset);
        }

        private void OnBack(InputAction.CallbackContext _)
        {
            if (!IsOpen) return;
            Close();
        }

        private void CreateTab(SettingsSection section)
        {
            var tabButton = Instantiate(tabButtonPrefab, tabsRoot);
            tabButton.GetComponentInChildren<TMP_Text>().text = section.Category;
            tabButton.onClick.AddListener(() => ShowSection(section));
        }

        private void OnReset() => settingsService.ResetAll();

        private void ShowSection(SettingsSection section)
        {
            ClearContent();

            if (section is ControlsSettingsSection controls && controlsSectionPrefab != null)
            {
                var controlsView = Instantiate(controlsSectionPrefab, contentRoot);
                controlsView.Build(controls);
                return;
            }

            var view = Instantiate(sectionViewPrefab, contentRoot);
            view.Build(section, factory);
        }

        private void ClearContent()
        {
            foreach (Transform child in contentRoot)
                Destroy(child.gameObject);
        }
    }
}
