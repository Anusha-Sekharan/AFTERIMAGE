
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTestLoader : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("Loading Kitchen scene...");

            SceneManager.LoadScene("SC_Kitchen");
        }
    }
}
