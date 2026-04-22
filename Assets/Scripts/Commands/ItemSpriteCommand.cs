using System;
using Naninovel;
using Naninovel.Commands;
using UnityEngine;

[Serializable, Alias("itemSprite")]
public class ItemSpriteCommand : Command
{
    [Alias("path")] public StringParameter Path;
    [Alias("w")] public IntegerParameter Width;
    [Alias("h")] public IntegerParameter Height;
    [Alias("color")] public StringParameter ColorHex;

    public override Awaitable Execute(ExecutionContext ctx)
    {
        var ui = Engine.GetService<IUIManager>()?.GetUI<ItemOverlayUI>();
        if (ui == null)
        {
            Debug.LogError("[itemSprite] ItemOverlayUI UI not found.");
            return Async.Completed;
        }

        int width = Assigned(Width) ? Width.Value : 300;
        int height = Assigned(Height) ? Height.Value : 300;

        ui.SetCenter();
        ui.SetSize(width, height);

        if (!Assigned(Path))
        {
            Debug.LogError("[itemSprite] 'path' parameter is required.");
            ui.SetSprite(null);
            return Async.Completed;
        }

        var path = Path.Value.Trim('"');
        var sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogError($"[itemSprite] Sprite not found at Resources path: {path}");
            ui.SetSprite(null);
            return Async.Completed;
        }

        ui.SetSprite(sprite);

        if (Assigned(ColorHex))
        {
            var hex = ColorHex.Value.Trim().Trim('"');
            if (ColorUtility.TryParseHtmlString(hex, out var color))
                ui.SetColor(color);
            else
            {
                Debug.LogError($"[itemSprite] Invalid color hex: {hex}");
                ui.SetColor(Color.white);
            }
        }
        else
        {
            ui.SetColor(Color.white);
        }

        return Async.Completed;
    }
}