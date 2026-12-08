using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // PlayerPrefs keys of the save (checkpoint, lives, coins, stars). The game scene writes them.
    private const string SaveKey = "Save_HasGame";
    private static readonly string[] SaveKeys =
        { SaveKey, "Save_Checkpoint", "Save_Lives", "Save_Coins", "Save_Stars" };

    public GameObject pressAnyButtonText;
    public GameObject menuButtons;
    public GameObject continueButton;
    public GameObject settingsPanel;

    private void Start()
    {
        // Baslangicta sadece "PRESS ANY BUTTON" gorunsun
        pressAnyButtonText.SetActive(true);
        menuButtons.SetActive(false);

        // Herhangi bir tusa basilinca menuyu ac
        InputSystem.onAnyButtonPress.CallOnce(control => OpenMenu());
    }

    void OpenMenu()
    {
        pressAnyButtonText.SetActive(false);
        menuButtons.SetActive(true);

        // Continue is only shown when there is a save.
        continueButton.SetActive(PlayerPrefs.HasKey(SaveKey));
    }

    public void ContinueGame()
    {
        LoadGame();
    }

    public void NewGame()
    {
        // Start from the beginning: delete the old save.
        foreach (string key in SaveKeys)
        {
            PlayerPrefs.DeleteKey(key);
        }
        PlayerPrefs.Save();
        LoadGame();
    }

    private void LoadGame()
    {
        // Short delay so the player can see the button punch before the scene changes.
        DOVirtual.DelayedCall(0.2f, () => SceneManager.LoadScene("Game"), true);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
