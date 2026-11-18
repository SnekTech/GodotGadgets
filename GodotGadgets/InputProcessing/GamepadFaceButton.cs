namespace GodotGadgets.InputProcessing;

public union GamepadFaceButton(GamepadFaceButton.West, GamepadFaceButton.North, GamepadFaceButton.East,
    GamepadFaceButton.South)
{
    public readonly record struct West;
    public readonly record struct North;
    public readonly record struct East;
    public readonly record struct South;
}