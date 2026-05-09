using UnityEngine;
using UnityEngine.UI;

public class RetryButtonScript : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager
                .LoadScene(UnityEngine.SceneManagement
                .SceneManager.GetActiveScene().buildIndex);
        });
    }
}
