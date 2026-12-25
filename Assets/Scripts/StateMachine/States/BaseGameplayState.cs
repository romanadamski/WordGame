using System.Collections;
using UnityEngine;

public class BaseGameplayState : StateWithMenu<GameplayMenu>
{
    [SerializeField]
    protected EventChannelSO eventChannelSO;
    
    [SerializeField]
    protected GameStateSO gameStateSO;

    [SerializeField]
    protected ConfirmationPopup confirmationPopup;
    
    [SerializeField]
    private BaseGameController gameController;
    
    [SerializeField]
    private GamesCounterUI gamesCounter;
    
    [SerializeField]
    private float gameEndPopupDelay = 0f;
    
    protected virtual string GamesCounterKey => "";
    protected virtual string WinsKey => "";

    private int gamesCount;

    protected override void OnEnter()
    {
        base.OnEnter();

        eventChannelSO.OnGameEnd.AddListener(OnGameEnd);
        eventChannelSO.OnFirstEntry.AddListener(OnFirstEntry);

        gamesCount = PlayerPrefs.GetInt(GamesCounterKey, 0);
        var wins = PlayerPrefs.GetInt(WinsKey, 0);
        var winRatio = gamesCount > 0 ? (wins / (float)gamesCount) * 100f : 0;

        gamesCounter.InitCounter(gamesCount, winRatio);
        gameController.LoadGame();
    }

    protected override void OnExit()
    {
        base.OnExit();
        eventChannelSO.OnGameEnd.RemoveListener(OnGameEnd);
        eventChannelSO.OnFirstEntry.RemoveListener(OnFirstEntry);

        eventChannelSO.OnGameplayClear?.Invoke();
        gameController.UnloadGame();

        StopAllCoroutines();
    }

    private void OnFirstEntry()
    {
        gamesCount++;
        PlayerPrefs.SetInt(GamesCounterKey, gamesCount);
        eventChannelSO.OnFirstEntry.RemoveListener(OnFirstEntry);
    }

    private void OnGameEnd(bool isWin, string answer)
    {
        // Update wins amount
        var wins = PlayerPrefs.GetInt(WinsKey, 0);
        if (isWin)
        {
            wins++;
            PlayerPrefs.SetInt(WinsKey, wins);
        }

        // Refresh UI
        var winRatio = gamesCount > 0 ? (wins / (float)gamesCount) * 100f : 0;
        gamesCount = PlayerPrefs.GetInt(GamesCounterKey, 0);
        gamesCounter.InitCounter(gamesCount, winRatio);
        var isPl = gameStateSO.CurrentLanguageConfig.Language == LanguageType.PL;

        var title = isWin ? "You've won!" : "You've lost!";
        var wordLink = isPl ? answer.ToUpper()
            : $"<link={UrlUtils.TMPLinkId}><color=#21CAD4>{answer.ToUpper()}</color></link>";
        var message = $"The word was: {wordLink}\nPlay again?";
        confirmationPopup.Show(title, message, ReinitState, GoToMainMenu, gameEndPopupDelay);

        if (!isPl)
        {
            // Show translation
            StartCoroutine(GetWordTranslation(answer, wordLink));
        }
    }

    private IEnumerator GetWordTranslation(string answer, string wordLink)
    {
        yield return UrlUtils.WaitForInternet();

        yield return UrlUtils.GetTranslatedWord(answer, translatedWord =>
        {
            if (translatedWord != "")
            {
                confirmationPopup.ObservableMessage = $"The word was: {wordLink} (pl. {translatedWord.Trim()})\nPlay again?";
            }
        });
    }

    protected void OnCloseClick()
    {
        confirmationPopup.Show("Close", $"Are you sure you want to leave?\n", LeaveGame);
    }

    protected void ReinitState()
    {
        StateMachine.SetState(this);
    }

    private void LeaveGame()
    {
        GoToMainMenu();
    }

    protected void GoToMainMenu()
    {
        StateMachine.SetState<MainMenuState>();
    }
}
