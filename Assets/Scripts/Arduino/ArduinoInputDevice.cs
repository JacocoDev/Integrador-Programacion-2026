
using System.Runtime.InteropServices;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

[StructLayout(LayoutKind.Explicit, Size = 1)]
public struct ArduinoInputState : IInputStateTypeInfo
{
    [FieldOffset(0)]
    [InputControl(name = "rotateLeft", layout = "Button", bit = 0)]
    [InputControl(name = "rotateRight", layout = "Button", bit = 1)]
    [InputControl(name = "shoot", layout = "Button", bit = 2)]
    [InputControl(name = "rack", layout = "Button", bit = 3)]
    [InputControl(name = "reload", layout = "Button", bit = 4)]
    public byte buttons;

    public FourCC format
    {
        get
        {
            return new FourCC('A', 'R', 'D', 'U');
        }
    }
}

[InputControlLayout(
    stateType = typeof(ArduinoInputState),
    displayName = "Arduino Controller"
)]
public class ArduinoInputDevice : InputDevice
{
    public ButtonControl rotateLeft { get; private set; }
    public ButtonControl rotateRight { get; private set; }
    public ButtonControl shoot { get; private set; }
    public ButtonControl rack { get; private set; }
    public ButtonControl reload { get; private set; }

    protected override void FinishSetup()
    {
        base.FinishSetup();

        rotateLeft = GetChildControl<ButtonControl>("rotateLeft");
        rotateRight = GetChildControl<ButtonControl>("rotateRight");
        shoot = GetChildControl<ButtonControl>("shoot");
        rack = GetChildControl<ButtonControl>("rack");
        reload = GetChildControl<ButtonControl>("reload");
    }
}
