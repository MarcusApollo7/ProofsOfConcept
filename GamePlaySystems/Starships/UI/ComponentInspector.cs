using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.GamePlaySystems.Starships.UI;

public sealed class ComponentInspector // Turn into GUIComponent
{
    private readonly Container _background;
    private readonly TextBox _title;
    private readonly TextBox _description;

    private readonly List<TextBox> _propertyLabels = new();

    private readonly SpriteFont _headingFont;
    private readonly SpriteFont _bodyFont;

    private const int Padding = 16;
    private const int PropertySpacing = 6;

    public ComponentInspector(
        SceneComponent scene,
        SpriteFont headingFont,
        SpriteFont bodyFont,
        int maxProperties = 12)
    {
        _headingFont = headingFont;
        _bodyFont = bodyFont;

        _background = new Container(
            new Color(35, 40, 52),
            300,
            400);

        _title = CreateLabel(
            "COMPONENT INSPECTOR",
            headingFont);

        _description = CreateLabel(
            "Select a component to inspect.",
            bodyFont);

        scene.AddChild(_background);
        scene.AddChild(_title);
        scene.AddChild(_description);

        for (int i = 0; i < maxProperties; i++)
        {
            TextBox label = CreateLabel("", bodyFont);

            _propertyLabels.Add(label);

            scene.AddChild(label);
        }
    }

    private static TextBox CreateLabel(
        string text,
        SpriteFont font)
    {
        return new TextBox(
            0,
            0,
            text,
            font,
            1,
            1)
        {
            BackgroundOpacity = 0f
        };
    }

    public void SetSelection(SelectionData? data)
    {
        if (data is null)
        {
            _title.Text = "COMPONENT INSPECTOR";

            _description.Text =
                "Select a component to inspect.";

            foreach (TextBox label in _propertyLabels)
            {
                label.Text = "";
            }

            return;
        }

        _title.Text = data.Name.ToUpperInvariant();

        _description.Text = data.Description;

        for (int i = 0; i < _propertyLabels.Count; i++)
        {
            _propertyLabels[i].Text =
                i < data.OtherText.Count
                    ? data.OtherText[i]
                    : "";
        }
    }

    public void SetBounds(
        int x,
        int y,
        int width,
        int height)
    {
        _background.SetBounds(
            x,
            y,
            width,
            height);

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

        int descriptionHeight =
            _bodyFont.LineSpacing * 2 + 8;

        _description.SetBounds(
            contentX,
            currentY,
            contentWidth,
            descriptionHeight);

        currentY += descriptionHeight + 16;

        int propertyHeight =
            _bodyFont.LineSpacing + PropertySpacing;

        foreach (TextBox label in _propertyLabels)
        {
            label.SetBounds(
                contentX,
                currentY,
                contentWidth,
                propertyHeight);

            currentY += propertyHeight;
        }
    }
}
