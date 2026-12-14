using UnityEngine;
using UnityEngine.InputSystem;

namespace PeakVR;

internal static class VRControls
{
    private const float FallbackDeadzone = 0.15f;
    private const int PadNone = 0;
    private const int PadUp = 1;
    private const int PadDown = -1;

    private static int leftPadRegion;
    private static int rightPadRegion;

    public static InputAction MoveStick { get; private set; }
    public static InputAction TurnStick { get; private set; }

    public static InputAction LeftGrip { get; private set; }
    public static InputAction RightGrip { get; private set; }
    public static InputAction LeftTrigger { get; private set; }
    public static InputAction RightTrigger { get; private set; }
    public static InputAction LeftPrimary { get; private set; }
    public static InputAction RightPrimary { get; private set; }
    public static InputAction RightSecondary { get; private set; }
    public static InputAction LeftGripValue { get; private set; }
    public static InputAction RightGripValue { get; private set; }
    public static InputAction LeftTriggerValue { get; private set; }
    public static InputAction RightTriggerValue { get; private set; }
    public static InputAction LeftThumbTouch { get; private set; }
    public static InputAction RightThumbTouch { get; private set; }
    public static InputAction Pause { get; private set; }
    public static InputAction Sprint { get; private set; }
    public static InputAction Stash { get; private set; }
    public static InputAction LeftPad { get; private set; }
    public static InputAction RightPad { get; private set; }
    public static InputAction LeftPadClick { get; private set; }
    public static InputAction RightPadClick { get; private set; }

    public static void Init()
    {
        MoveStick = new InputAction("VR Move", InputActionType.Value, expectedControlType: "Vector2");
        Bind(MoveStick, "LeftHand", "thumbstick");
        Bind(MoveStick, "LeftHand", "trackpad");
        TurnStick = new InputAction("VR Turn", InputActionType.Value, expectedControlType: "Vector2");
        Bind(TurnStick, "RightHand", "thumbstick");
        Bind(TurnStick, "RightHand", "trackpad");

        LeftPad = new InputAction("VR LeftPad", InputActionType.Value, expectedControlType: "Vector2");
        Bind(LeftPad, "LeftHand", "trackpad");
        RightPad = new InputAction("VR RightPad", InputActionType.Value, expectedControlType: "Vector2");
        Bind(RightPad, "RightHand", "trackpad");
        LeftPadClick = Button("VR LeftPadClick", "LeftHand", "trackpadClicked");
        RightPadClick = Button("VR RightPadClick", "RightHand", "trackpadClicked");

        LeftGrip = Button("VR LeftGrip", "LeftHand", "gripPressed");
        RightGrip = Button("VR RightGrip", "RightHand", "gripPressed");
        LeftTrigger = Button("VR LeftTrigger", "LeftHand", "triggerPressed");
        RightTrigger = Button("VR RightTrigger", "RightHand", "triggerPressed");
        LeftPrimary = Button("VR LeftPrimary", "LeftHand", "primaryButton");
        RightPrimary = Button("VR RightPrimary", "RightHand", "primaryButton");
        RightSecondary = Button("VR RightSecondary", "RightHand", "secondaryButton");

        LeftGripValue = Axis("VR LeftGripValue", "LeftHand", "grip");
        RightGripValue = Axis("VR RightGripValue", "RightHand", "grip");
        LeftTriggerValue = Axis("VR LeftTriggerValue", "LeftHand", "trigger");
        RightTriggerValue = Axis("VR RightTriggerValue", "RightHand", "trigger");
        LeftThumbTouch = Touch("VR LeftThumbTouch", "LeftHand");
        RightThumbTouch = Touch("VR RightThumbTouch", "RightHand");

        RightSecondary.AddBinding("<ViveController>{RightHand}/menu");

        Pause = Button("VR Pause", "LeftHand", "secondaryButton");
        Pause.AddBinding("<ViveController>{LeftHand}/menu");

        Sprint = Button("VR Sprint", "LeftHand", "thumbstickClicked");
        Sprint.AddBinding("<XRController>{LeftHand}/thumbstickpressed");

        Stash = Button("VR Stash", "RightHand", "thumbstickClicked");
        Stash.AddBinding("<XRController>{RightHand}/thumbstickpressed");

        MoveStick.Enable();
        TurnStick.Enable();
        LeftGrip.Enable();
        RightGrip.Enable();
        LeftTrigger.Enable();
        RightTrigger.Enable();
        LeftPrimary.Enable();
        RightPrimary.Enable();
        RightSecondary.Enable();
        LeftGripValue.Enable();
        RightGripValue.Enable();
        LeftTriggerValue.Enable();
        RightTriggerValue.Enable();
        LeftThumbTouch.Enable();
        RightThumbTouch.Enable();
        Pause.Enable();
        Sprint.Enable();
        Stash.Enable();
        LeftPad.Enable();
        RightPad.Enable();
        LeftPadClick.Enable();
        RightPadClick.Enable();
    }

    public static void Bind(InputAction action, string hand, string control)
    {
        action.AddBinding($"<XRController>{{{hand}}}/{control}");
        action.AddBinding($"<{OpenVRInput.Layout}>{{{hand}}}/{control}");
    }

    public static string PosePositionPath(string hand) =>
        OpenVRBackend.Active || VRSimulation.Active
            ? $"<XRController>{{{hand}}}/devicePosition"
            : $"<XRController>{{{hand}}}/pointer/position";

    public static string PoseRotationPath(string hand) =>
        OpenVRBackend.Active || VRSimulation.Active
            ? $"<XRController>{{{hand}}}/deviceRotation"
            : $"<XRController>{{{hand}}}/pointer/rotation";

    public static InputAction Button(string name, string hand, string control)
    {
        InputAction action = new InputAction(name, InputActionType.Button);
        Bind(action, hand, control);
        return action;
    }

    private static InputAction Axis(string name, string hand, string control)
    {
        InputAction action = new InputAction(name, InputActionType.Value, expectedControlType: "Axis");
        Bind(action, hand, control);
        return action;
    }

    private static InputAction Touch(string name, string hand)
    {
        InputAction action = new InputAction(name, InputActionType.PassThrough);
        action.AddBinding($"<XRController>{{{hand}}}/primaryTouched");
        action.AddBinding($"<XRController>{{{hand}}}/secondaryTouched");
        action.AddBinding($"<XRController>{{{hand}}}/trackpadTouched");
        action.AddBinding($"<{OpenVRInput.Layout}>{{{hand}}}/trackpadTouched");
        return action;
    }

    public static bool SprintWasPressed() => Sprint.WasPressedThisFrame() || PadWasPressed(true, PadUp);
    public static bool SprintIsPressed() => Sprint.IsPressed() || PadIsPressed(true, PadUp);
    public static bool CrouchWasPressed() => LeftPrimary.WasPressedThisFrame() || PadWasPressed(true, PadDown);
    public static bool PingWasPressed() => Stash.WasPressedThisFrame() || PadWasPressed(false, PadUp);
    public static bool JumpWasPressed() => RightPrimary.WasPressedThisFrame() || PadWasPressed(false, PadDown);
    public static bool JumpIsPressed() => RightPrimary.IsPressed() || PadIsPressed(false, PadDown);

    private static bool PadWasPressed(bool isLeft, int region) =>
        (isLeft ? LeftPadClick : RightPadClick).WasPressedThisFrame() && PadRegion(isLeft) == region;

    private static bool PadIsPressed(bool isLeft, int region) =>
        (isLeft ? LeftPadClick : RightPadClick).IsPressed() && PadRegion(isLeft) == region;

    private static int PadRegion(bool isLeft)
    {
        InputAction click = isLeft ? LeftPadClick : RightPadClick;
        if (click.WasPressedThisFrame())
        {
            float y = (isLeft ? LeftPad : RightPad).ReadValue<Vector2>().y;
            int region = y >= 0f ? PadUp : PadDown;
            if (isLeft)
                leftPadRegion = region;
            else
                rightPadRegion = region;
        }
        else if (!click.IsPressed())
        {
            if (isLeft)
                leftPadRegion = PadNone;
            else
                rightPadRegion = PadNone;
        }

        return isLeft ? leftPadRegion : rightPadRegion;
    }

    public static float GripValue(bool isLeft)
    {
        InputAction action = isLeft ? LeftGripValue : RightGripValue;
        return action != null ? action.ReadValue<float>() : 0f;
    }

    public static float TriggerValue(bool isLeft)
    {
        InputAction action = isLeft ? LeftTriggerValue : RightTriggerValue;
        return action != null ? action.ReadValue<float>() : 0f;
    }

    public static bool IsThumbTouched(bool isLeft)
    {
        InputAction action = isLeft ? LeftThumbTouch : RightThumbTouch;
        if (action == null)
            return false;

        foreach (InputControl control in action.controls)
        {
            if (control is UnityEngine.InputSystem.Controls.ButtonControl button && button.isPressed)
                return true;
        }
        return false;
    }

    public static Vector2 Move() =>
        PadIsPressed(true, PadDown)
            ? Vector2.zero
            : Deadzoned(MoveStick, Plugin.Config != null ? Plugin.Config.MoveDeadzone.Value : FallbackDeadzone);

    public static Vector2 Turn() =>
        Deadzoned(TurnStick, Plugin.Config != null ? Plugin.Config.TurnDeadzone.Value : FallbackDeadzone);

    private static Vector2 Deadzoned(InputAction action, float deadzone)
    {
        if (action == null)
            return Vector2.zero;

        var value = action.ReadValue<Vector2>();

        if (deadzone <= 0f)
            return value;

        var magnitude = value.magnitude;
        if (magnitude <= deadzone)
            return Vector2.zero;

        return value * ((magnitude - deadzone) / (1f - deadzone) / magnitude);
    }
}
