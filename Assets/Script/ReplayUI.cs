using UnityEngine;
using UnityEngine.SceneManagement;

public class ReplayUI : MonoBehaviour
{
    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}
