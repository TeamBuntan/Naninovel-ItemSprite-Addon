using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class ItemOverlayUI : CustomUI
{
    [Header("Assign in prefab")]
    [SerializeField] private RectTransform iconFrame;
    [SerializeField] private Image icon;

    private RectTransform iconRect;
    private float frameWidth = 300f;
    private float frameHeight = 300f;

    protected override void Awake()
    {
        base.Awake();

        if (icon)
        {
            iconRect = icon.rectTransform;
            icon.raycastTarget = false;
            icon.enabled = false;

            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = Vector2.zero;
            iconRect.localScale = Vector3.one;
        }

        if (iconFrame)
        {
            iconFrame.anchorMin = iconFrame.anchorMax = new Vector2(0.5f, 0.5f);
            iconFrame.pivot = new Vector2(0.5f, 0.5f);
            iconFrame.anchoredPosition = Vector2.zero;
        }
    }

    public void SetSprite(Sprite sprite)
    {
        if (!icon || !iconRect) return;

        icon.sprite = sprite;
        icon.enabled = sprite != null;
        icon.raycastTarget = false;

        RefreshIconSize();
    }

    public void SetSize(int width, int height)
    {
        frameWidth = Mathf.Max(1, width);
        frameHeight = Mathf.Max(1, height);

        if (iconFrame)
            iconFrame.sizeDelta = new Vector2(frameWidth, frameHeight);

        RefreshIconSize();
    }

    public void SetCenter()
    {
        if (!iconFrame) return;

        iconFrame.anchorMin = iconFrame.anchorMax = new Vector2(0.5f, 0.5f);
        iconFrame.pivot = new Vector2(0.5f, 0.5f);
        iconFrame.anchoredPosition = Vector2.zero;
    }

    public void SetColor(Color color)
    {
        if (!icon) return;
        icon.color = color;
    }

    private void RefreshIconSize()
    {
        if (!icon || !iconRect || !icon.sprite) return;

        var r = icon.sprite.rect;
        if (r.width <= 0 || r.height <= 0) return;

        float spriteW = r.width;
        float spriteH = r.height;

        float scale = Mathf.Min(frameWidth / spriteW, frameHeight / spriteH);

        float finalW = spriteW * scale;
        float finalH = spriteH * scale;

        iconRect.sizeDelta = new Vector2(finalW, finalH);
        iconRect.anchoredPosition = Vector2.zero;
        iconRect.localScale = Vector3.one;
    }
}