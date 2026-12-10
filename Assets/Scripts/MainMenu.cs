using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject pressAnyButtonText;
    public GameObject menuButtons;
    public GameObject continueButton;
    public GameObject settingsPanel;
    public MenuBackdrop backdrop;   // 3D level behind the menu (optional)

    private void Start()
    {
        // Coming back from the game: show the mouse again.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Baslangicta sadece "PRESS ANY BUTTON" gorunsun
        pressAnyButtonText.SetActive(true);
        menuButtons.SetActive(false);

        // Herhangi bir tusa basilinca menuyu ac
        InputSystem.onAnyButtonPress.CallOnce(control => OpenMenu());
    }

    void OpenMenu()
    {
        pressAnyButtonText.SetActive(false);
        AudioManager.Play(AudioManager.Sound.MenuStart);
        menuButtons.SetActive(true);

        // Continue is only shown when there is a save.
        continueButton.SetActive(SaveGame.Exists);
        if (backdrop != null) backdrop.OnMenuOpened();
    }

    public void ContinueGame()
    {
        LoadGame();
    }

    public void NewGame()
    {
        // Start from the beginning: delete the old save.
        SaveGame.Delete();
        LoadGame();
    }

    private void LoadGame()
    {
        // Short delay so the player can see the button punch before the scene changes.
        DOVirtual.DelayedCall(0.2f, () =>
        {
            if (TransitionScreen.Instance != null) TransitionScreen.Instance.LoadScene("Game");
            else SceneManager.LoadScene("Game");
        }, true);
    }

    public void OpenSettings()
    {
        settingsPanel.GetComponent<SettingsMenu>().Open();
    }

    public void CloseSettings()
    {
        settingsPanel.GetComponent<SettingsMenu>().Close();
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
