namespace GodotGadgets.InputProcessing;

public partial union GamepadBrand(GamepadBrand.Xbox, GamepadBrand.PlayStation, GamepadBrand.Nintendo);

public partial union GamepadBrand
{
    public readonly record struct Xbox;
    public readonly record struct PlayStation;
    public readonly record struct Nintendo;
}