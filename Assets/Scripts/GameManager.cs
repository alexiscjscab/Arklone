using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int blockLeft;

    void Start()
    {
        blockLeft = GameObject.FindGameObjectsWithTag("Block").Length;
    }



    public void RestartScene()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex);
    }

    public void DecreaseBlocks()
    {
        blockLeft--;
        if (blockLeft == 0)
        {
            Debug.Log("You Win!");
            LoadNextScene();
        }

    }

    public void LoadNextScene()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex + 1);

    }

    public void CloseButton()
    {
        Application.Quit();
    }
}
