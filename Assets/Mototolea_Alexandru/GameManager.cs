using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject deathMenuUI;
    public PlayerController playerController;

    private bool isPaused = false;
    private bool isPlayerDead = false;

    void Start()
    {
        deathMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        isPlayerDead = false;
    }

    void Update()
    {

        if (isPlayerDead) return;


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        deathMenuUI.SetActive(true);
        Time.timeScale = 0f;


        if (playerController != null) playerController.enabled = false;


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        deathMenuUI.SetActive(false);
        Time.timeScale = 1f;


        if (playerController != null) playerController.enabled = true;


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void PlayerDied()
    {
        isPlayerDead = true;
        deathMenuUI.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Respawn()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Jocul s-a închis!");
        Application.Quit();
    }
}