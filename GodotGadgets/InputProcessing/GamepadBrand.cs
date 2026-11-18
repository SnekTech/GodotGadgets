namespace GodotGadgets.InputProcessing;

public union GamepadBrand(GamepadBrand.Xbox, GamepadBrand.PlayStation, GamepadBrand.Nintendo)
{
    public readonly record struct Xbox;
    public readonly record struct PlayStation;
    public readonly record struct Nintendo;
}