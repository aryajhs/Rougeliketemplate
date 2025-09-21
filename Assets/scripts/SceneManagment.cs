using UnityEngine;
using UnityEngine.SceneManagement; // needed for scene loading

public class SceneChanger : MonoBehaviour
{
    // Call this function to change scene
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Example: Reload current scene
    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Example: Quit game (works in build, not in editor)
}