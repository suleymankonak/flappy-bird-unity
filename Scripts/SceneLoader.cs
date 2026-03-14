using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGameScene()
    {
        // Loads the scene at index 1 in Build Settings (usually the Game scene)
        SceneManager.LoadScene(1);
        Debug.Log("Loading Game Scene...");
    }
}
