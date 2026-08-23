using UnityEngine;
using UnityEngine.SceneManagement; // Required for switching scenes
using TMPro; // Required for TextMeshPro UI elements

public class MenuManager : MonoBehaviour
{
    public TMP_Text highScoreText;
    public TMP_InputField nameInputField;

    void Start()
    {
        // Load the high score as soon as the menu opens
        UpdateHighScoreDisplay();
    }

    public void StartGame()
    {
        // 1. Get the text from the input field. If empty, default to "Pilot"
        string playerName = nameInputField.text;
        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Pilot"; 
        }

        // 2. Save the current player's name so the Main Scene can read it later
        PlayerPrefs.SetString("CurrentPlayerName", playerName);
        PlayerPrefs.Save();
        
        // 3. Load the actual game scene (we will name it "Main")
        SceneManager.LoadScene("Main"); 
    }

    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        
        // This closes the built application
        Application.Quit();
        
        // This stops Play Mode if you are testing inside the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void ResetScore()
    {
        // Delete the saved data
        PlayerPrefs.DeleteKey("HighScore");
        PlayerPrefs.DeleteKey("HighScoreName");
        
        // Refresh the text on screen
        UpdateHighScoreDisplay();
        Debug.Log("High score data wiped!");
    }

    private void UpdateHighScoreDisplay()
    {
        // Grab the saved data. The second parameter is the default value if nothing is saved yet.
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        string highScoreName = PlayerPrefs.GetString("HighScoreName", "None");

        highScoreText.text = $"High Score: {highScoreName} - {highScore}";
    }
}