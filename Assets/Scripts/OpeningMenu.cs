using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OpeningMenu : MonoBehaviour
{
    private const string MainFieldSceneName = "main field";
    private const string VolumePrefsKey = "MasterVolume";

    private GameObject optionsPanel;

    private void Awake()
    {
        CreateOptionsPanel();

        AddButtonListener("NEW GAME", StartNewGame);
        AddButtonListener("OPTION", ToggleOptions);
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

    public void ToggleOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(!optionsPanel.activeSelf);
        }
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumePrefsKey, volume);
        PlayerPrefs.Save();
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

    private void CreateOptionsPanel()
    {
        float savedVolume = PlayerPrefs.GetFloat(VolumePrefsKey, AudioListener.volume);
        AudioListener.volume = savedVolume;

        optionsPanel = new GameObject("Options Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        optionsPanel.transform.SetParent(transform, false);

        RectTransform panelRect = optionsPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(360f, 200f);

        Image panelImage = optionsPanel.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.82f);

        Text title = CreateText("Title", "OPTION", optionsPanel.transform, new Vector2(0f, 58f), new Vector2(300f, 42f), 30);
        title.alignment = TextAnchor.MiddleCenter;

        Text volumeLabel = CreateText("Volume Label", "VOLUME", optionsPanel.transform, new Vector2(-105f, -10f), new Vector2(120f, 32f), 22);
        volumeLabel.alignment = TextAnchor.MiddleLeft;

        Slider volumeSlider = CreateSlider(optionsPanel.transform, new Vector2(65f, -10f), new Vector2(190f, 24f));
        volumeSlider.value = savedVolume;
        volumeSlider.onValueChanged.AddListener(SetVolume);

        Button closeButton = CreateButton("Close Options", "X", optionsPanel.transform, new Vector2(150f, 70f), new Vector2(34f, 34f));
        closeButton.onClick.AddListener(ToggleOptions);

        optionsPanel.SetActive(false);
    }

    private Text CreateText(string objectName, string text, Transform parent, Vector2 anchoredPosition, Vector2 size, int fontSize)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);

        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = size;

        Text textComponent = textObject.GetComponent<Text>();
        textComponent.text = text;
        textComponent.font = GetBuiltinFont();
        textComponent.fontSize = fontSize;
        textComponent.color = Color.white;
        textComponent.raycastTarget = false;

        return textComponent;
    }

    private Slider CreateSlider(Transform parent, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject sliderObject = new GameObject("Volume Slider", typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);

        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.pivot = new Vector2(0.5f, 0.5f);
        sliderRect.anchoredPosition = anchoredPosition;
        sliderRect.sizeDelta = size;

        RectTransform background = CreateSliderImage("Background", sliderObject.transform, new Color(0.25f, 0.25f, 0.25f, 1f));
        StretchToParent(background);

        RectTransform fillArea = CreateRectTransform("Fill Area", sliderObject.transform);
        fillArea.anchorMin = new Vector2(0f, 0.25f);
        fillArea.anchorMax = new Vector2(1f, 0.75f);
        fillArea.offsetMin = new Vector2(6f, 0f);
        fillArea.offsetMax = new Vector2(-6f, 0f);

        RectTransform fill = CreateSliderImage("Fill", fillArea, new Color(0.3f, 0.75f, 1f, 1f));
        StretchToParent(fill);

        RectTransform handleArea = CreateRectTransform("Handle Slide Area", sliderObject.transform);
        StretchToParent(handleArea);
        handleArea.offsetMin = new Vector2(6f, 0f);
        handleArea.offsetMax = new Vector2(-6f, 0f);

        RectTransform handle = CreateSliderImage("Handle", handleArea, Color.white);
        handle.sizeDelta = new Vector2(18f, 28f);

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.direction = Slider.Direction.LeftToRight;

        return slider;
    }

    private Button CreateButton(string objectName, string text, Transform parent, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.18f);

        Text label = CreateText("Label", text, buttonObject.transform, Vector2.zero, size, 22);
        label.alignment = TextAnchor.MiddleCenter;

        return buttonObject.GetComponent<Button>();
    }

    private RectTransform CreateRectTransform(string objectName, Transform parent)
    {
        GameObject gameObject = new GameObject(objectName, typeof(RectTransform));
        gameObject.transform.SetParent(parent, false);
        return gameObject.GetComponent<RectTransform>();
    }

    private RectTransform CreateSliderImage(string objectName, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        Image image = imageObject.GetComponent<Image>();
        image.color = color;

        return imageObject.GetComponent<RectTransform>();
    }

    private void StretchToParent(RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private Font GetBuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        return font;
    }
}

