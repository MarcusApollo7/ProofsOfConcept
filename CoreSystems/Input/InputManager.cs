using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace TheUnbornQueen.CoreSystems.Input;

public class InputManager
{
    private readonly Dictionary<InputAction, HashSet<Keys>> _keyBindings = [];
    private readonly Dictionary<InputAction, HashSet<MouseButton>> _mouseBindings = [];

    /// <summary>
    /// Gets the state information of keyboard input.
    /// </summary>
    public KeyboardInfo Keyboard { get; private set; }
    public MouseInfo Mouse { get; private set; }

    /// <summary>
    /// Creates a new InputManager with the default keyboard and mouse bindings.
    /// </summary>
    public InputManager()
    {
        Keyboard = new KeyboardInfo();
        Mouse = new MouseInfo();

        BindKey(InputAction.RotateLeft, Keys.Q);
        BindKey(InputAction.RotateRight, Keys.E);
        BindKey(InputAction.Attack, Keys.Space);
        BindKey(InputAction.Exit, Keys.Escape);
        BindMouseButton(InputAction.PrimaryClick, MouseButton.Left);
        BindMouseButton(InputAction.SecondaryClick, MouseButton.Right);
    }

    /// <summary>
    /// Adds a keyboard key as a binding for an action.
    /// </summary>
    public void BindKey(InputAction action, Keys key)
    {
        if (!_keyBindings.TryGetValue(action, out HashSet<Keys> bindings))
        {
            bindings = [];
            _keyBindings.Add(action, bindings);
        }

        bindings.Add(key);
    }

    /// <summary>
    /// Removes a keyboard key binding from an action.
    /// </summary>
    /// <returns>true if the binding existed and was removed.</returns>
    public bool UnbindKey(InputAction action, Keys key)
    {
        return _keyBindings.TryGetValue(action, out HashSet<Keys> bindings) && bindings.Remove(key);
    }

    /// <summary>
    /// Adds a mouse button as a binding for an action.
    /// </summary>
    public void BindMouseButton(InputAction action, MouseButton button)
    {
        if (!_mouseBindings.TryGetValue(action, out HashSet<MouseButton> bindings))
        {
            bindings = [];
            _mouseBindings.Add(action, bindings);
        }

        bindings.Add(button);
    }

    /// <summary>
    /// Removes a mouse button binding from an action.
    /// </summary>
    /// <returns>true if the binding existed and was removed.</returns>
    public bool UnbindMouseButton(InputAction action, MouseButton button)
    {
        return _mouseBindings.TryGetValue(action, out HashSet<MouseButton> bindings) && bindings.Remove(button);
    }

    /// <summary>
    /// Removes all keyboard and mouse bindings for an action.
    /// </summary>
    public void ClearBindings(InputAction action)
    {
        _keyBindings.Remove(action);
        _mouseBindings.Remove(action);
    }

    /// <summary>
    /// Returns whether any binding for the action is currently down.
    /// </summary>
    public bool IsActionDown(InputAction action)
    {
        if (_keyBindings.TryGetValue(action, out HashSet<Keys> keys))
        {
            foreach (Keys key in keys)
            {
                if (Keyboard.IsKeyDown(key))
                    return true;
            }
        }

        if (_mouseBindings.TryGetValue(action, out HashSet<MouseButton> buttons))
        {
            foreach (MouseButton button in buttons)
            {
                if (Mouse.IsButtonDown(button))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Returns whether all bindings for the action are currently up.
    /// </summary>
    public bool IsActionUp(InputAction action) => !IsActionDown(action);

    /// <summary>
    /// Returns whether a binding for the action was pressed this frame.
    /// </summary>
    public bool WasActionJustPressed(InputAction action)
    {
        if (_keyBindings.TryGetValue(action, out HashSet<Keys> keys))
        {
            foreach (Keys key in keys)
            {
                if (Keyboard.WasKeyJustPressed(key))
                    return true;
            }
        }

        if (_mouseBindings.TryGetValue(action, out HashSet<MouseButton> buttons))
        {
            foreach (MouseButton button in buttons)
            {
                if (Mouse.WasButtonJustPressed(button))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Returns whether a binding for the action was released this frame.
    /// </summary>
    public bool WasActionJustReleased(InputAction action)
    {
        if (_keyBindings.TryGetValue(action, out HashSet<Keys> keys))
        {
            foreach (Keys key in keys)
            {
                if (Keyboard.WasKeyJustReleased(key))
                    return true;
            }
        }

        if (_mouseBindings.TryGetValue(action, out HashSet<MouseButton> buttons))
        {
            foreach (MouseButton button in buttons)
            {
                if (Mouse.WasButtonJustReleased(button))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Updates the keyboard and mouse state information.
    /// </summary>
    /// <param name="gameTime">A snapshot of the timing values for the current frame.</param>
    public void Update(GameTime gameTime)
    {
        Keyboard.Update();
        Mouse.Update();
    }
}

