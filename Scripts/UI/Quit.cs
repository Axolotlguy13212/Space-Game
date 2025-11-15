using Godot;
using System;

public partial class Quit : Button
{
    public override void _Ready()
    {
        this.Pressed += OnButtonPressed;
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionPressed("QuitGame"))
        {
            GetTree().Quit();
        }
    }

    private void OnButtonPressed()
    {
        GetTree().Quit();
    }
}
