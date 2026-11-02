using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject deathMenuUI;

    void Start()
    {

        deathMenuUI.SetActive(false);
        Time.timeScale = 1f;
    }


    public void PlayerDied()
    {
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
}