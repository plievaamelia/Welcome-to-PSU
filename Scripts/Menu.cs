using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject continueButton; // Show only if save exists

    void Start()
    {
        GameSaveSystem saveSystem = FindObjectOfType<GameSaveSystem>();
        bool hasSave = saveSystem != null && saveSystem.HasSaveFile();

        if (continueButton != null)
            continueButton.SetActive(hasSave);
    }

    public void PlayButton()
    {
        // Always go to character creation for new game
        GameSaveSystem saveSystem = FindObjectOfType<GameSaveSystem>();
        if (saveSystem != null) saveSystem.DeleteSave();
        SceneManager.LoadScene("CreateCharacter");
    }

    public void ContinueButton()
    {
        GameSaveSystem saveSystem = FindObjectOfType<GameSaveSystem>();
        if (saveSystem != null && saveSystem.HasSaveFile())
        {
            saveSystem.LoadGame();
        }
    }

    public void ExitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
