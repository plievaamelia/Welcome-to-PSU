using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class GameSaveSystem : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform playerTransform;
    public GameProgressManager progressManager;

    private static GameSaveSystem instance;
    private string savePath;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Application.persistentDataPath + "/game_save.json";
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (HasSaveFile())
        {
            LoadGame();
        }
    }

    public void SaveAndExit()
    {
        Debug.Log("Сохраняем прогресс и выходим...");
        SaveGame();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.sceneName = SceneManager.GetActiveScene().name;

        if (playerTransform != null)
        {
            data.playerPosX = playerTransform.position.x;
            data.playerPosY = playerTransform.position.y;
            data.playerPosZ = playerTransform.position.z;
        }

        // Save excursion progress
        if (progressManager != null)
        {
            data.currentStep = progressManager.GetCurrentStep();
            data.playerName = progressManager.GetPlayerName();
            data.completedBuildings = new bool[progressManager.steps.Count];
            for (int i = 0; i < progressManager.steps.Count; i++)
            {
                data.completedBuildings[i] = progressManager.IsStepCompleted(i);
            }
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log($"Прогресс сохранён! Сцена: {data.sceneName}, Шаг: {data.currentStep}");
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("Сохранение не найдено, начинаем новую игру");
            return;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data != null && !string.IsNullOrEmpty(data.sceneName))
            {
                SceneManager.LoadScene(data.sceneName);
                StartCoroutine(LoadAfterScene(data));
            }

            Debug.Log("Прогресс загружен!");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Ошибка загрузки: " + e.Message);
        }
    }

    private System.Collections.IEnumerator LoadAfterScene(SaveData data)
    {
        yield return null;
        yield return new WaitForEndOfFrame();

        // Restore player position
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerTransform.position = new Vector3(data.playerPosX, data.playerPosY, data.playerPosZ);
            Debug.Log($"Игрок перемещён на: ({data.playerPosX}, {data.playerPosY}, {data.playerPosZ})");
        }
        else
        {
            Debug.LogWarning("Игрок не найден! Проверьте тег 'Player'.");
        }

        // Save last loaded data for GameProgressManager to pick up
        lastLoadedData = data;
        Debug.Log($"Восстановлен прогресс: шаг {data.currentStep}, имя: {data.playerName}");
    }

    private SaveData lastLoadedData;

    public int GetSavedStep()
    {
        if (lastLoadedData != null)
            return lastLoadedData.currentStep;
        return 0;
    }

    public string GetSavedName()
    {
        if (lastLoadedData != null && !string.IsNullOrEmpty(lastLoadedData.playerName))
            return lastLoadedData.playerName;
        return PlayerPrefs.GetString("PlayerName", "");
    }

    public bool HasSaveFile()
    {
        return File.Exists(savePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Сохранение удалено");
        }
    }
}

[System.Serializable]
public class SaveData
{
    public string sceneName;
    public float playerPosX;
    public float playerPosY;
    public float playerPosZ;
    public int currentStep;
    public string playerName;
    public bool[] completedBuildings;
}