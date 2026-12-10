using System.Security.AccessControl;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private PlayerDeath playerDeath;
    [SerializeField] private GameObject panel;

    private void OnEnable()
    {
        playerDeath.Died += Show;
    }

    private void OnDisable()
    {
        playerDeath.Died -= Show;
    }

    private void Start()
    {
        panel.SetActive(false);
    }

    private void Show()
    {
        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
    
    public void Restart()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}