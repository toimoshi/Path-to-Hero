using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OpeningMenu : MonoBehaviour
{
    private const string MainFieldSceneName = "main field";

    private void Awake()
    {
        AddButtonListener("NEW GAME", StartNewGame);
        AddButtonListener("CLOSE", CloseGame);
    }

    public void StartNewGame()
    {
        SceneManager.LoadScene(MainFieldSceneName);
    }

    public void CloseGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void AddButtonListener(string buttonName, UnityEngine.Events.UnityAction action)
    {
        Transform buttonTransform = transform.Find(buttonName);
        if (buttonTransform == null)
        {
            Debug.LogWarning($"OpeningMenu could not find '{buttonName}' button.", this);
            return;
        }

        Button button = buttonTransform.GetComponent<Button>();
        if (button == null)
        {
            Debug.LogWarning($"OpeningMenu found '{buttonName}', but it has no Button component.", this);
            return;
        }

        button.onClick.AddListener(action);
    }
}
