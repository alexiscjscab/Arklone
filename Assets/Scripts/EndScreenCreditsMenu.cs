using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static MenuUiFactory;

public class EndScreenCreditsMenu : MonoBehaviour
{
    private const string PortfolioUrl = "https://alexisbeasdev.vercel.app/";

    [SerializeField] private Sprite[] blockSprites;
    [SerializeField] private Sprite ballSprite;
    [SerializeField] private Sprite paddleSprite;

    private RectTransform arcadeMotif;
    private Vector2 arcadeMotifHome;
    private RectTransform decorativeBall;
    private Vector2 decorativeBallHome;
    private Button menuButton;

    private void Start()
    {
        transform.localScale = Vector3.one;
        ConfigureBackground();
        HideLegacyElement("TitleText");
        HideLegacyElement("AutorText");
        HideLegacyElement("CloseButton");
        CreateOverlay();
        CreateCreditsPanel();
        CreateArcadeDecoration();
        SelectMenuButton();
        StartCoroutine(AnimatePanelEntrance());
    }

    private void Update()
    {
        if (arcadeMotif != null)
        {
            arcadeMotif.anchoredPosition = arcadeMotifHome +
                new Vector2(0f, Mathf.Sin(Time.unscaledTime * 1.1f) * 7f);
        }

        if (decorativeBall != null)
        {
            decorativeBall.anchoredPosition = decorativeBallHome +
                new Vector2(Mathf.Sin(Time.unscaledTime * 1.5f) * 14f,
                    Mathf.Cos(Time.unscaledTime * 1.2f) * 8f);
        }
    }

    private void ConfigureBackground()
    {
        Sprite[] backgroundSprites = Resources.LoadAll<Sprite>("arkalone-background");
        if (backgroundSprites.Length == 0)
        {
            Debug.LogError("Could not load Assets/Resources/arkalone-background.png.", this);
            return;
        }

        Transform existingBackground = transform.Find("Background");
        Image background = existingBackground != null
            ? existingBackground.GetComponent<Image>()
            : null;
        if (background == null)
        {
            background = CreateImage("MenuBackground", transform, Vector2.zero,
                new Vector2(1920f, 1080f), Color.white);
        }

        background.sprite = backgroundSprites[0];
        background.color = Color.white;
        background.raycastTarget = false;
        SetStretch(background.rectTransform);
    }

    private void HideLegacyElement(string objectName)
    {
        Transform legacyElement = transform.Find(objectName);
        if (legacyElement != null)
        {
            legacyElement.gameObject.SetActive(false);
        }
    }

    private void CreateOverlay()
    {
        Image overlay = CreateImage("MenuOverlay", transform, Vector2.zero,
            new Vector2(1920f, 1080f), new Color(0.015f, 0.025f, 0.08f, 0.16f));
        overlay.raycastTarget = false;
        SetStretch(overlay.rectTransform);
        CreateAccent(transform, new Vector2(0f, 506f), new Vector2(700f, 2f),
            new Color(0.42f, 0.72f, 1f, 0.42f));
    }

    private void CreateCreditsPanel()
    {
        Image panel = CreateImage("CreditsPanel", transform, new Vector2(-455f, 0f),
            new Vector2(650f, 760f), new Color(0.035f, 0.045f, 0.13f, 0.82f));
        panel.raycastTarget = false;
        panel.gameObject.AddComponent<Outline>().effectColor = new Color(0.36f, 0.72f, 1f, 0.58f);

        CreateAccent(panel.transform, new Vector2(0f, 330f), new Vector2(390f, 4f),
            new Color(0.35f, 0.82f, 1f, 0.95f));
        CreateText(panel.transform, "GABINETE ARCADE  /  CRÉDITOS", 15f,
            new Vector2(0f, 286f), new Vector2(500f, 28f), new Color(0.52f, 0.82f, 1f, 0.95f));
        CreateText(panel.transform, "ARKLONE", 90f, new Vector2(0f, 202f),
            new Vector2(570f, 125f), new Color(0.69f, 0.9f, 1f, 1f));
        CreateText(panel.transform, "GRACIAS POR JUGAR", 23f, new Vector2(0f, 116f),
            new Vector2(560f, 45f), new Color(0.9f, 0.91f, 1f, 1f));
        CreateText(panel.transform, "JUEGO Y PROGRAMACIÓN", 17f,
            new Vector2(0f, 47f), new Vector2(560f, 36f), new Color(0.65f, 0.78f, 0.96f, 1f));
        CreateText(panel.transform, "ALEXIS BEAS", 36f, new Vector2(0f, -5f),
            new Vector2(560f, 52f), Color.white);
        CreateAccent(panel.transform, new Vector2(0f, -55f), new Vector2(300f, 2f),
            new Color(0.42f, 0.72f, 1f, 0.45f));
        CreateText(panel.transform, "UN PROYECTO ARCADE INDEPENDIENTE", 15f,
            new Vector2(0f, -82f), new Vector2(550f, 30f), new Color(0.65f, 0.78f, 0.96f, 0.9f));

        CreateButton(panel.transform, "PORTAFOLIO", new Vector2(0f, -151f),
            OpenPortfolio, true);
        menuButton = CreateButton(panel.transform, "VOLVER AL MENÚ",
            new Vector2(0f, -245f), () => SceneManager.LoadScene("StartScreen"));
        CreateText(panel.transform, "RATÓN  /  ENTER PARA SELECCIONAR", 14f,
            new Vector2(0f, -334f), new Vector2(560f, 30f), new Color(0.65f, 0.74f, 0.9f, 1f));
    }

    private void CreateArcadeDecoration()
    {
        if (blockSprites == null || blockSprites.Length < 6 ||
            ballSprite == null || paddleSprite == null)
        {
            Debug.LogError("Assign six block sprites, the ball sprite, and the paddle sprite to EndScreenCreditsMenu.",
                this);
            return;
        }

        for (int i = 0; i < 6; i++)
        {
            if (blockSprites[i] == null)
            {
                Debug.LogError($"Block sprite {i} is not assigned on EndScreenCreditsMenu.", this);
                return;
            }
        }

        Image motif = CreateImage("ArcadeMotif", transform, new Vector2(465f, -160f),
            new Vector2(430f, 320f), new Color(0.025f, 0.045f, 0.12f, 0.7f));
        motif.gameObject.AddComponent<Outline>().effectColor = new Color(0.36f, 0.72f, 1f, 0.48f);
        arcadeMotif = motif.rectTransform;
        arcadeMotifHome = arcadeMotif.anchoredPosition;
        CreateAccent(motif.transform, new Vector2(0f, 132f), new Vector2(290f, 3f),
            new Color(0.35f, 0.82f, 1f, 0.88f));
        CreateText(motif.transform, "DESAFÍO ARCADE", 19f,
            new Vector2(0f, 104f), new Vector2(370f, 38f), new Color(0.83f, 0.92f, 1f, 1f));

        Vector2[] blockPositions =
        {
            new Vector2(-96f, 38f), new Vector2(0f, 38f), new Vector2(96f, 38f),
            new Vector2(-96f, -10f), new Vector2(0f, -10f), new Vector2(96f, -10f)
        };

        for (int i = 0; i < blockPositions.Length; i++)
        {
            CreateSpriteImage(motif.transform, $"BlockDecoration{i}", blockSprites[i],
                blockPositions[i], new Vector2(88f, 44f));
        }

        CreateSpriteImage(motif.transform, "BallDecoration", ballSprite,
            new Vector2(-60f, -82f), new Vector2(32f, 32f));
        decorativeBall = motif.transform.Find("BallDecoration").GetComponent<RectTransform>();
        decorativeBallHome = decorativeBall.anchoredPosition;
        CreateSpriteImage(motif.transform, "PaddleDecoration", paddleSprite,
            new Vector2(48f, -82f), new Vector2(136f, 34f));
        CreateText(motif.transform, "REBOTA  /  APUNTA  /  ROMPE", 14f,
            new Vector2(0f, -130f), new Vector2(370f, 30f), new Color(0.66f, 0.76f, 0.95f, 1f));
    }

    private IEnumerator AnimatePanelEntrance()
    {
        Transform panel = transform.Find("CreditsPanel");
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = panel.gameObject.AddComponent<CanvasGroup>();
        Vector2 targetPosition = panelRect.anchoredPosition;
        panelRect.anchoredPosition = targetPosition + new Vector2(0f, -30f);
        panelRect.localScale = Vector3.one * 0.96f;
        canvasGroup.alpha = 0f;

        const float duration = 0.55f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            panelRect.anchoredPosition = Vector2.Lerp(targetPosition + new Vector2(0f, -30f),
                targetPosition, eased);
            panelRect.localScale = Vector3.Lerp(Vector3.one * 0.96f, Vector3.one, eased);
            canvasGroup.alpha = eased;
            yield return null;
        }

        panelRect.anchoredPosition = targetPosition;
        panelRect.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
    }

    private void SelectMenuButton()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(menuButton.gameObject);
        }
    }

    private static void OpenPortfolio()
    {
        Application.OpenURL(PortfolioUrl);
    }
}
