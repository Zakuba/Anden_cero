using UnityEngine;
using System.IO;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;
    public GameSettings currentSettings;
    
    private string savePath;

    private void Awake()
    {
        // Patrón Singleton para mantener el gestor entre escenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Application.persistentDataPath + "/settings.json";
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadSettings()
    {
        currentSettings = null;

        if (File.Exists(savePath))
        {
            try
            {
                currentSettings = JsonUtility.FromJson<GameSettings>(File.ReadAllText(savePath));
                Debug.Log("Opciones cargadas desde: " + savePath);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("settings.json ilegible, se usan valores por defecto: " + e.Message);
            }
        }
        else
        {
            Debug.Log("No se encontraron opciones. Cargando valores por defecto.");
        }

        if (currentSettings == null) currentSettings = new GameSettings();

        AudioListener.volume = currentSettings.masterVolume;
    }

    public void SaveSettings()
    {
        string json = JsonUtility.ToJson(currentSettings, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Opciones guardadas en: " + savePath);
    }
}
