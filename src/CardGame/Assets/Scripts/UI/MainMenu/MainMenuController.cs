using Cysharp.Threading.Tasks;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.UI.MainMenu;
using MIDIFrogs.CardGame.Assets.Scripts.World;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private MainMenuView view;
    [SerializeField] private MainMenuAnimator animator;
    [SerializeField] private NewGameAsset newGameAsset;

    private MainMenuActions _actions;

    private void Awake()
    {
        _actions = new MainMenuActions(animator, this, newGameAsset);

        view.ContinueButton.gameObject.SetActive(SaveManager.Instance.SaveExists("slot_0"));
        view.ContinueButton.onClick.AddListener(_actions.ContinueGame);
        view.PlayButton.onClick.AddListener(_actions.StartNewGame);
        view.ExitButton.onClick.AddListener(_actions.ExitGame);
        view.SettingsButton.onClick.AddListener(OnSettingsClicked);
    }

    private void Start()
    {
        animator.PlayIntro().Forget();
        view.SettingsWindow.Initialize(Game.Services.GetSettings());
    }

    private void OnSettingsClicked()
    {
        _actions.OpenSettings(() =>
        {
            view.SettingsWindow.Show();
        });
    }
}
