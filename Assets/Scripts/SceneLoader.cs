using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadDriving() => Load("CarGame");
    public void LoadFlying() => Load("FlyingGame");
    public void LoadSumo() => Load("SumoBallGame");
    public void LoadMain() => Load("MainMenu");
    public void Restart() => Load(SceneManager.GetActiveScene().name);

    void Load(string sceneName)
    {
        // 切场景前统一复位，避免把暂停/光标状态带过去
        Time.timeScale = 1f;
        Cursor.lockState = (sceneName == "MainMenu") ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = (sceneName == "MainMenu");

        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}