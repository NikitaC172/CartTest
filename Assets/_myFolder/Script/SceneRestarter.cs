using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneRestarter: MonoBehaviour
{
    [SerializeField] private Button _buttonRestart;

    private void OnEnable()
    {
        _buttonRestart.onClick.AddListener(RestartScene);
    }

    private void OnDisable()
    {
        _buttonRestart.onClick.RemoveListener(RestartScene);
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
