using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NPCMarker : MonoBehaviour
{
    [Header("NPC Info")]
    public string npcName = "NPC";
    public Sprite npcSprite;

    [Header("Dialogue")]
    [TextArea(2, 5)]
    public string[] dialogueLines;

    [Header("UI")]
    public GameObject interactPrompt;
    public TextMeshProUGUI promptText;
    public Button interactButton;

    private GameProgressManager progressManager;

    void Start()
    {
        progressManager = FindObjectOfType<GameProgressManager>();
        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        if (interactButton != null)
        {
            interactButton.onClick.RemoveAllListeners();
            interactButton.onClick.AddListener(OnInteractClick);
        }
    }

    void OnInteractClick()
    {
        if (progressManager != null)
            progressManager.RequestInteraction(this);
    }

    public void ShowInteractPrompt(bool show)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(show);
            if (show && promptText != null)
                promptText.text = string.IsNullOrEmpty(progressManager.playerName)
                    ? "Press E to talk"
                    : "Press E to talk";
        }
    }
}
