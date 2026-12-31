using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.UI;

public sealed class ComponentCatalog
{
    private readonly Container _background;
    private readonly TextBox _title;

    private readonly List<Button> _buttons = new();

    private readonly SpriteFont _headingFont;
    private readonly SpriteFont _bodyFont;

    private const int Padding = 12;
    private const int ButtonSpacing = 6;

    public event Action<ComponentDefinition>? ComponentSelected;

    public ComponentCatalog(
        SceneComponent scene,
        ComponentRegistry registry,
        SpriteFont headingFont,
        SpriteFont bodyFont)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(registry);

        _headingFont = headingFont;
        _bodyFont = bodyFont;

        _background = new Container(
            new Color(35, 40, 52),
            300,
            300);

        _title = new TextBox(
            0,
            0,
            "COMPONENT CATALOG",
            headingFont,
            1,
            1)
        {
            BackgroundOpacity = 0f
        };

        scene.AddChild(_background);
        scene.AddChild(_title);

        foreach (ComponentDefinition definition in
                 registry.Definitions.OrderBy(d => d.Name))
        {
            // Capture a separate definition for each button.
            ComponentDefinition selectedDefinition = definition;

            var button = new Button(
                0,
                0,
                definition.Name,
                bodyFont,
                200,
                36)
            {
                OnButtonAction = () =>
                    ComponentSelected?.Invoke(selectedDefinition)
            };

            _buttons.Add(button);
            scene.AddChild(button);
        }
    }

    public void SetBounds(
        int x,
        int y,
        int width,
        int height)
    {
        _background.SetBounds(x, y, width, height);

        int contentX = x + Padding;
        int contentWidth = Math.Max(1, width - Padding * 2);

        int currentY = y + Padding;

        int titleHeight = _headingFont.LineSpacing + 8;

        _title.SetBounds(
            contentX,
            currentY,
            contentWidth,
            titleHeight);

        currentY += titleHeight + 12;

        foreach (Button button in _buttons)
        {
            button.SetBounds(
                contentX,
                currentY,
                contentWidth,
                36);

            currentY += 36 + ButtonSpacing;
        }
    }
}
