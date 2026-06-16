using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MapGift : MonoBehaviour
{
    [Header("UI")]
    public GameObject giftPanel;
    public Image mapImage;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public Button closeButton;

    [Header("Exit")]
    public Sprite buttonBackgroundSprite;

    private GameObject exitPanel;
    private bool isClosed;

    void Awake()
    {
        if (giftPanel != null)
            giftPanel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(OnClose);
        }
    }

    public void Show()
    {
        isClosed = false;
        if (giftPanel != null) giftPanel.SetActive(true);

        if (titleText != null)
            titleText.text = "Поздравляем!";

        if (messageText != null)
            messageText.text = "Вы посетили все корпуса!";
    }

    void OnClose()
    {
        isClosed = true;
        if (giftPanel != null) giftPanel.SetActive(false);
        ShowExitButton();
    }

    void ShowExitButton()
    {
        if (exitPanel != null) return;

        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;

        // Panel background
        exitPanel = new GameObject("ExitPanel");
        exitPanel.transform.SetParent(canvas.transform, false);
        var bg = exitPanel.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.7f);
        var panelRT = exitPanel.GetComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.sizeDelta = Vector2.zero;

        // Button with same background as dialogue textbox
        var btnObj = new GameObject("ExitButton");
        btnObj.transform.SetParent(exitPanel.transform, false);
        var btnImg = btnObj.AddComponent<Image>();
        if (buttonBackgroundSprite != null)
            btnImg.sprite = buttonBackgroundSprite;
        btnImg.type = Image.Type.Sliced;
        var btnRT = btnObj.GetComponent<RectTransform>();
        btnRT.anchorMin = new Vector2(0.5f, 0.5f);
        btnRT.anchorMax = new Vector2(0.5f, 0.5f);
        btnRT.sizeDelta = new Vector2(250, 70);
        btnRT.anchoredPosition = Vector2.zero;

        var btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(QuitGame);

        // Button text
        var textObj = new GameObject("ExitText");
        textObj.transform.SetParent(btnObj.transform, false);
        var text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "Выйти из игры";
        text.fontSize = 28;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        var textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.sizeDelta = Vector2.zero;
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public bool IsClosed() => isClosed;
}
