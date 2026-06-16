using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    [Header("Steps (in order)")]
    public List<ExcursionStep> steps = new List<ExcursionStep>();

    [Header("References")]
    public ArrowGuide arrowGuide;
    public DialogueCanvas dialogueCanvas;
    public FadeTransition fadeTransition;
    public MapGift mapGift;
    public PlayerControllingAnimated playerController;

    [Header("UI Prompt")]
    public GameObject promptPanel;
    public TextMeshProUGUI promptText;

    [Header("State")]
    public int currentStep = 0;
    public string playerName = "";

    private bool isDialogueActive = false;
    private bool promptVisible = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        // Auto-create prompt UI if not assigned
        if (promptPanel == null)
        {
            var canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                promptPanel = new GameObject("PromptPanel");
                promptPanel.transform.SetParent(canvas.transform, false);
                var rt = promptPanel.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.1f);
                rt.anchorMax = new Vector2(0.5f, 0.1f);
                rt.sizeDelta = new Vector2(400, 50);
                var bg = promptPanel.AddComponent<Image>();
                bg.color = new Color(0, 0, 0, 0.6f);

                var textObj = new GameObject("PromptText");
                textObj.transform.SetParent(promptPanel.transform, false);
                promptText = textObj.AddComponent<TextMeshProUGUI>();
                promptText.fontSize = 24;
                promptText.alignment = TextAlignmentOptions.Center;
                promptText.color = Color.white;
                var textRT = textObj.GetComponent<RectTransform>();
                textRT.anchorMin = Vector2.zero;
                textRT.anchorMax = Vector2.one;
                textRT.sizeDelta = Vector2.zero;
            }
        }
        if (promptPanel != null) promptPanel.SetActive(false);
    }

    void Start()
    {
        GameSaveSystem save = FindObjectOfType<GameSaveSystem>();
        if (save != null)
        {
            currentStep = save.GetSavedStep();
            playerName = save.GetSavedName();
        }

        if (steps.Count == 0)
        {
            Debug.LogError("[GameProgressManager] No steps defined!");
            return;
        }

        currentStep = Mathf.Clamp(currentStep, 0, steps.Count - 1);
        RefreshState();
    }

    void Update()
    {
        if (isDialogueActive || currentStep >= steps.Count) return;

        ExcursionStep step = steps[currentStep];
        if (step.marker == null || playerController == null) return;

        float dist = Vector2.Distance(
            playerController.transform.position,
            step.marker.transform.position
        );

        if (dist < step.interactionRange)
        {
            if (!promptVisible)
            {
                promptVisible = true;
                ShowPrompt("Заговорить с " + step.marker.npcName + "?  Нажми [E]");
            }

            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame || step.interactionRequested)
            {
                step.interactionRequested = false;
                HidePrompt();
                promptVisible = false;
                StartDialogue(step);
            }
        }
        else
        {
            if (promptVisible)
            {
                promptVisible = false;
                HidePrompt();
            }
        }
    }

    void ShowPrompt(string msg)
    {
        if (promptPanel == null) return;
        promptPanel.SetActive(true);
        if (promptText != null) promptText.text = msg;
    }

    void HidePrompt()
    {
        if (promptPanel != null) promptPanel.SetActive(false);
    }

    public void RequestInteraction(NPCMarker marker)
    {
        foreach (var step in steps)
        {
            if (step.marker == marker && step.stepIndex == currentStep)
            {
                step.interactionRequested = true;
                return;
            }
        }
        Debug.LogWarning("Cannot interact with this NPC yet");
    }

    void StartDialogue(ExcursionStep step)
    {
        if (isDialogueActive) return;
        isDialogueActive = true;

        if (playerController != null)
            playerController.SetInputEnabled(false);

        step.marker.ShowInteractPrompt(false);

        // Fade -> change background -> show NPC -> fade in -> start dialogue
        StartCoroutine(DialogueSequence(step));
    }

    System.Collections.IEnumerator DialogueSequence(ExcursionStep step)
    {
        // Fade out
        if (fadeTransition != null)
            yield return fadeTransition.FadeOut(0.4f);

        // Setup dialogue canvas
        if (dialogueCanvas != null)
            dialogueCanvas.Setup(
                step.marker.npcSprite,
                step.marker.npcName,
                step.backgroundSprite,
                step.marker.dialogueLines,
                playerName
            );

        // Load background scene (optional)
        // yield return StartCoroutine(LoadBackgroundScene(step.sceneName));

        // Fade in
        if (fadeTransition != null)
            yield return fadeTransition.FadeIn(0.4f);

        // Start typewriter
        if (dialogueCanvas != null)
            yield return dialogueCanvas.PlayDialogue();

        // Wait for player to click "Next"
        yield return new WaitUntil(() => dialogueCanvas == null || dialogueCanvas.IsFinished());

        // Fade out
        if (fadeTransition != null)
            yield return fadeTransition.FadeOut(0.4f);

        // Return to game
        if (dialogueCanvas != null)
            dialogueCanvas.Hide();

        // Advance step
        currentStep++;

        // Save progress
        GameSaveSystem save = FindObjectOfType<GameSaveSystem>();
        if (save != null) save.SaveGame();

        // Check if all done -> show map gift
        if (currentStep >= steps.Count)
        {
            if (mapGift != null)
            {
                if (fadeTransition != null)
                    yield return fadeTransition.FadeIn(0.4f);
                mapGift.Show();
                yield return new WaitUntil(() => mapGift.IsClosed());
            }
        }

        // Fade in
        if (fadeTransition != null)
            yield return fadeTransition.FadeIn(0.4f);

        RefreshState();

        if (playerController != null)
            playerController.SetInputEnabled(true);

        isDialogueActive = false;
    }

    void RefreshState()
    {
        // Update arrow
        if (arrowGuide != null)
        {
            if (currentStep < steps.Count)
                arrowGuide.PointTo(steps[currentStep].marker.transform);
            else
                arrowGuide.Hide();
        }

        // All steps completed
        if (currentStep >= steps.Count)
        {
            Debug.Log("[GameProgressManager] All steps completed!");
        }
    }

    public bool IsStepCompleted(int stepIndex)
    {
        return stepIndex < currentStep;
    }

    public int GetCurrentStep() => currentStep;
    public string GetPlayerName() => playerName;
}

[System.Serializable]
public class ExcursionStep
{
    [Header("Step")]
    public int stepIndex;
    public string corpusName;

    [Header("Scene")]
    public string sceneName;
    public Sprite backgroundSprite;

    [Header("NPC")]
    public NPCMarker marker;
    public float interactionRange = 3f;

    [HideInInspector] public bool playerInRange;
    [HideInInspector] public bool interactionRequested;
}
