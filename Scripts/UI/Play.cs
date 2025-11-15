using Godot;
using System;

public partial class Play : Button
{
    public override void _Ready()
    {
        this.Pressed += OnButtonPressed;
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionPressed("StartGame"))
        {
            PlayGame();
        }
    }

    public void OnButtonPressed()
    {
        PlayGame();
    }

    public void PlayGame()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Normal/Space.tscn");
    }

}
