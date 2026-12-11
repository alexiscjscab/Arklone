using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private const int StartingLives = 3;

    private static int runScore;
    private static int runLives = StartingLives;
    private static bool runInitialized;
    private static bool handlingLifeLoss;

    private int blockLeft;
    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI livesText;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRunState()
    {
        runScore = 0;
        runLives = StartingLives;
        runInitialized = false;
        handlingLifeLoss = false;
    }

    private void Start()
    {
        handlingLifeLoss = false;
        if (!runInitialized)
        {
            BeginNewRun();
        }

        blockLeft = GameObject.FindGameObjectsWithTag("Block").Length;
        if (IsGameplayScene())
        {
            CreateHud();
            UpdateHud();
        }
    }

    public void RestartScene()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex);
    }

    public static void BeginNewRun()
    {
        runScore = 0;
        runLives = StartingLives;
        runInitialized = true;
        handlingLifeLoss = false;
    }

    public void AddScore(int points)
    {
        if (points < 0)
        {
            Debug.LogError($"Cannot add a negative score value ({points}).", this);
            return;
        }

        runScore += points;
        UpdateHud();
    }

    public void LoseLife(BallMovement ball)
    {
        if (handlingLifeLoss)
        {
            return;
        }

        if (ball == null)
        {
            Debug.LogError("Cannot lose a life without a BallMovement component.", this);
            return;
        }

        handlingLifeLoss = true;
        runLives = Mathf.Max(0, runLives - 1);

        if (runLives == 0)
        {
            Debug.Log("Game over. Starting a new run.");
            BeginNewRun();
            SceneManager.LoadScene("Level1");
            return;
        }

        ball.ResetForNextLife();
        handlingLifeLoss = false;
        UpdateHud();
    }

    public void DecreaseBlocks()
    {
        if (blockLeft <= 0)
        {
            Debug.LogError("Cannot decrement the block count below zero.", this);
            return;
        }

        blockLeft--;
        if (blockLeft == 0)
        {
            Debug.Log("You Win!");
            LoadNextScene();
        }

    }

    public void LoadNextScene()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex + 1);

    }

    public void CloseButton()
    {
        Application.Quit();
    }

    private bool IsGameplayScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        return sceneName == "Level1" || sceneName == "Level2";
    }

    private void CreateHud()
    {
        GameObject canvasObject = new GameObject("LevelHUD",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        scoreText = CreateHudPanel(canvas.transform, "ScorePanel", new Vector2(32f, -32f),
            new Vector2(300f, 66f), new Vector2(0f, 1f), new Vector2(0f, 1f));
        livesText = CreateHudPanel(canvas.transform, "LivesPanel", new Vector2(-32f, -32f),
            new Vector2(230f, 66f), new Vector2(1f, 1f), new Vector2(1f, 1f));
    }

    private TextMeshProUGUI CreateHudPanel(Transform parent, string panelName, Vector2 position,
        Vector2 size, Vector2 anchor, Vector2 pivot)
    {
        GameObject panelObject = new GameObject(panelName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(parent, false);

        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = anchor;
        panelRect.anchorMax = anchor;
        panelRect.pivot = pivot;
        panelRect.anchoredPosition = position;
        panelRect.sizeDelta = size;

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(0.02f, 0.04f, 0.12f, 0.88f);
        panelImage.raycastTarget = false;
        panelObject.AddComponent<Outline>().effectColor = new Color(0.2f, 0.65f, 0.95f, 0.65f);

        GameObject textObject = new GameObject(panelName + "Text",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(panelObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = 25f;
        text.fontStyle = FontStyles.Bold;
        text.color = new Color(0.8f, 0.92f, 1f, 1f);
        text.alignment = TextAlignmentOptions.Midline;
        text.enableAutoSizing = true;
        text.fontSizeMin = 18f;
        text.fontSizeMax = 25f;
        text.raycastTarget = false;
        return text;
    }

    private void UpdateHud()
    {
        if (scoreText != null)
        {
            scoreText.text = $"PUNTOS  {runScore:D6}";
        }

        if (livesText != null)
        {
            livesText.text = $"VIDAS  {runLives}";
        }
    }
}
