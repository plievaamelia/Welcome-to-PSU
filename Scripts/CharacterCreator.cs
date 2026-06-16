using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CharacterCreator : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField nameInput;
    public Button boyButton;
    public Button girlButton;
    public Button playButton;
    public Image boyHighlight;
    public Image girlHighlight;
    public Image previewImage;
    public Sprite boySprite;
    public Sprite girlSprite;

    [Header("Next Scene")]
    public string gameSceneName = "game";

    private int selectedGender = -1; // 0=boy, 1=girl
    private Color selectedColor = new Color(1f, 0.85f, 0.3f, 1f); // gold
    private Color normalColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    void Start()
    {
        if (playButton != null) playButton.interactable = false;
        if (boyHighlight != null) boyHighlight.color = normalColor;
        if (girlHighlight != null) girlHighlight.color = normalColor;

        if (boyButton != null) boyButton.onClick.AddListener(() => SelectGender(0));
        if (girlButton != null) girlButton.onClick.AddListener(() => SelectGender(1));
        if (playButton != null) playButton.onClick.AddListener(OnPlay);
        if (nameInput != null) nameInput.onValueChanged.AddListener(OnNameChanged);
    }

    void SelectGender(int gender)
    {
        selectedGender = gender;

        if (boyHighlight != null)
            boyHighlight.color = (gender == 0) ? selectedColor : normalColor;
        if (girlHighlight != null)
            girlHighlight.color = (gender == 1) ? selectedColor : normalColor;

        if (previewImage != null)
            previewImage.sprite = (gender == 0) ? boySprite : girlSprite;

        UpdatePlayButton();
    }

    void OnNameChanged(string value)
    {
        UpdatePlayButton();
    }

    void UpdatePlayButton()
    {
        bool canPlay = selectedGender >= 0
            && nameInput != null
            && !string.IsNullOrWhiteSpace(nameInput.text);

        if (playButton != null)
            playButton.interactable = canPlay;
    }

    void OnPlay()
    {
        if (nameInput == null || string.IsNullOrWhiteSpace(nameInput.text)) return;

        string playerName = nameInput.text.Trim();
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetInt("PlayerGender", selectedGender);
        // Also save selected index for old CharacterSelect compatibility
        PlayerPrefs.SetInt("SelectPlayer", selectedGender);
        PlayerPrefs.Save();

        // Delete old save so game starts fresh
        PlayerPrefs.SetString("NewGame", "true");

        SceneManager.LoadScene(gameSceneName);
    }
}
