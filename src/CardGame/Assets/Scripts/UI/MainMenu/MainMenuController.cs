using Cysharp.Threading.Tasks;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.UI.MainMenu;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private MainMenuView view;
    [SerializeField] private MainMenuAnimator animator;
    [SerializeField] private SceneReference gameScene;

    private MainMenuActions _actions;

    private void Awake()
    {
        _actions = new MainMenuActions(animator, this, gameScene);

        view.PlayButton.onClick.AddListener(_actions.StartGame);
        view.ExitButton.onClick.AddListener(_actions.ExitGame);
        view.SettingsButton.onClick.AddListener(OnSettingsClicked);
    }

    private void Start()
    {
        animator.PlayIntro().Forget();
        view.SettingsWindow.Initialize(new()); // TODO: maybe move settings service somewhere
    }

    private void OnSettingsClicked()
    {
        _actions.OpenSettings(() =>
        {
            view.SettingsWindow.Show();
        });
    }
}
