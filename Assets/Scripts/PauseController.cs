using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] GameObject pauseUI;
    bool paused = false;

    void Awake()
    {
        // 如果误带到主菜单，立刻自毁，避免抢鼠标/监听Esc
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (pauseUI) pauseUI.SetActive(false);
        Time.timeScale = 1f;
        HideCursorForGameplay();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            paused = !paused;
            ApplyPause(paused);
        }
    }

    public void OnResume() { paused = false; ApplyPause(false); }
    public void OnRestart() { paused = false; ApplyPause(false); FindObjectOfType<SceneLoader>().Restart(); }
    public void OnBackToMain() { paused = false; ApplyPause(false); FindObjectOfType<SceneLoader>().LoadMain(); }

    void ApplyPause(bool p)
    {
        if (pauseUI) pauseUI.SetActive(p);
        Time.timeScale = p ? 0f : 1f;
        if (p) ShowCursorForUI(); else HideCursorForGameplay();
    }
    void ShowCursorForUI() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    void HideCursorForGameplay() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
}
