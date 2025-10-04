using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSetup : MonoBehaviour
{
    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 彻底清理误留在主菜单的暂停对象（如果有）
        var pauses = FindObjectsOfType<PauseController>(true);
        foreach (var p in pauses) Destroy(p.gameObject);
    }
}
