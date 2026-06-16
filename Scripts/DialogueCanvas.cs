using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueCanvas : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialoguePanel;
    public Image backgroundImage;
    public Image npcImage;
    public Image textBoxImage;
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI npcNameText;
    public Button nextButton;
    public TextMeshProUGUI nextButtonText;

    [Header("Typewriter Settings")]
    [Range(0.01f, 0.2f)]
    public float charDelay = 0.04f;
    public float sentencePause = 2f;
    public float extraPauseLong = 4f;

    private string[] currentLines;
    private int lineIndex;
    private bool isTyping;
    private bool finished;
    private Coroutine typingCoroutine;

    void Awake()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNext);
            nextButton.gameObject.SetActive(false);
        }
    }

    public void Setup(Sprite npc, string npcName, Sprite bg, string[] lines, string playerName)
    {
        currentLines = new string[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            currentLines[i] = lines[i].Replace("[Name]", playerName).Replace("[Имя]", playerName);
        }

        if (npcImage != null) npcImage.sprite = npc;
        if (npcNameText != null) npcNameText.text = npcName;
        if (backgroundImage != null) backgroundImage.sprite = bg;

        lineIndex = 0;
        finished = false;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (nextButton != null) nextButton.gameObject.SetActive(false);
    }

    public IEnumerator PlayDialogue()
    {
        while (lineIndex < currentLines.Length)
        {
            yield return StartCoroutine(TypeLine(currentLines[lineIndex]));

            // Wait before next line
            yield return new WaitForSeconds(sentencePause);

            lineIndex++;
        }

        // All lines done -> show next button
        if (nextButton != null)
        {
            nextButton.gameObject.SetActive(true);
            if (nextButtonText != null)
                nextButtonText.text = "Go further";
        }
    }

    IEnumerator TypeLine(string line)
    {
        isTyping = true;
        if (dialogueText != null) dialogueText.text = "";

        foreach (char c in line)
        {
            if (dialogueText != null) dialogueText.text += c;
            yield return new WaitForSeconds(charDelay);
        }

        isTyping = false;
    }

    void OnNext()
    {
        if (isTyping)
        {
            // Skip typewriter
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);
            if (dialogueText != null && currentLines != null && lineIndex < currentLines.Length)
                dialogueText.text = currentLines[lineIndex];
            isTyping = false;
        }
        else if (lineIndex >= currentLines.Length)
        {
            finished = true;
        }
    }

    public bool IsFinished() => finished;

    public void Hide()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
        finished = false;
    }
}
