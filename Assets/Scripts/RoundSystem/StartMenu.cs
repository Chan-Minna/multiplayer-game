using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The start menu shown when the game opens.
// RoundManager adds this automatically and builds the screen in code,
// so nothing needs to be set up in the Inspector.
public class StartMenu : MonoBehaviour
{
    public string gameTitle = "Deathmatch \n Two Player Game";
    public TMP_FontAsset font;   // RoundManager passes in the font the game's text already uses

    private GameObject menuCanvas;

    public void Show()
    {
        if (menuCanvas == null)
            BuildMenu();

        menuCanvas.SetActive(true);
    }

    public void Hide()
    {
        if (menuCanvas != null)
            menuCanvas.SetActive(false);
    }

    // Makes a canvas that covers the whole screen with a dark background and some text
    private void BuildMenu()
    {
        menuCanvas = new GameObject("StartMenuCanvas");
        menuCanvas.transform.SetParent(transform, false);

        Canvas canvas = menuCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // draw on top of every other canvas

        CanvasScaler scaler = menuCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Dark background covering the whole screen
        GameObject background = new GameObject("Background");
        background.transform.SetParent(menuCanvas.transform, false);
        Image image = background.AddComponent<Image>();
        image.color = new Color(0.08f, 0.08f, 0.1f, 1f);
        RectTransform bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        AddText("Title", $"<color=red>{gameTitle}</color>", 160, new Vector2(0, 200));
        AddText("PlayText", "Press SPACE or ENTER to start", 70, new Vector2(0, -80));
        AddText("PlayersText", "by gotheeater3 and minna3d", 50, new Vector2(0, -200));
    }

    private void AddText(string objectName, string words, float size, Vector2 position)
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(menuCanvas.transform, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        if (font != null)
            text.font = font;
        text.text = words;
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1600, 200);
        rect.anchoredPosition = position;
    }
}
