using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using TMPro;
using UnityEngine;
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

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Initialize(SettingsService settings)
        {
            foreach (var section in settings.Sections)
            {
                CreateTab(section);
            }

            ShowSection(settings.Sections[0]);
        }

        private void CreateTab(SettingsSection section)
        {
            var tabButton = Instantiate(tabButtonPrefab, tabsRoot);
            tabButton.GetComponentInChildren<TMP_Text>().text = section.Category;
            tabButton.onClick.AddListener(() => ShowSection(section));
        }

        private void ShowSection(SettingsSection section)
        {
            ClearContent();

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
