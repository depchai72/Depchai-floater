using UnityEngine;

public class GameMenu : MonoBehaviour
{
    public PlayerControllerX playerControllerScript;

    public void retry()
    {
        Debug.Log("Retru");
        playerControllerScript.gameOver = false;
        playerControllerScript.transform.position = new Vector3(-1.91f, 10, 0);
        playerControllerScript.menu.SetActive(false);
    }    
    public void ExitGame()
    {
        Debug.Log("Rage quit...");
        Application.Quit();
    }
}