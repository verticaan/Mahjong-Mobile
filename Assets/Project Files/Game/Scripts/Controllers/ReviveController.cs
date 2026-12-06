using TMPro;
using UnityEngine;
using Watermelon;

public class ReviveController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject reviveTextHolder;
    [SerializeField] private GameObject scoreOrTimerTextHolder;
    [SerializeField] private TMP_Text reviveBonusText;
    [SerializeField] private TMP_Text scoreOrTimerText;

    private ScoreDataModel scoreDataModel;
    private bool isScoreLevel;
    private bool isTimerLevel;
    private bool initialised;

    private int lastScore = -1;
    private int lastTarget = -1;

    private void OnEnable()
    {
        initialised = false;
        lastScore = -1;
        lastTarget = -1;

        Initialise();
    }

    private void Update()
    {
        // Retry until level data exists, then stop doing setup work.
        if (!initialised)
        {
            Initialise();
            return;
        }

        if (isScoreLevel)
            RefreshScoreText();
    }

    private void Initialise()
    {
        if (GameController.Instance == null ||
            LevelController.Level == null ||
            GameController.Data == null)
            return;

        scoreDataModel = LevelController.ScoreDataModel;

        if (scoreDataModel == null)
            return;

        isScoreLevel = scoreDataModel.TargetScoreExists;
        isTimerLevel = LevelController.ActiveTimerEnabled;

        bool showAnything = isScoreLevel || isTimerLevel;

        SetActive(reviveTextHolder, showAnything);
        SetActive(scoreOrTimerTextHolder, isScoreLevel);

        if (showAnything && reviveBonusText != null)
        {
            GameData data = GameController.Data;

            // Set once: these values don't change mid-level.
            reviveBonusText.text = isScoreLevel
                ? data.ReviveScoreBonus.ToString()
                : $"{data.ReviveTimerBonusSeconds:0.#}s";
        }

        initialised = true;

        if (isScoreLevel)
            RefreshScoreText();
    }

    private void RefreshScoreText()
    {
        if (scoreOrTimerText == null)
            return;

        int score = scoreDataModel.CurrentScore;
        int target = scoreDataModel.TargetScore;

        // Only rebuild the string when the numbers actually change.
        if (score == lastScore && target == lastTarget)
            return;

        lastScore = score;
        lastTarget = target;

        scoreOrTimerText.text = $"{score}/{target}";
    }

    private static void SetActive(GameObject go, bool state)
    {
        if (go != null && go.activeSelf != state)
            go.SetActive(state);
    }
}