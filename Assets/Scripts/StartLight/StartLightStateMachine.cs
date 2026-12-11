using System;

public class StartLightStateMachine
{
  public StartLightColor Color { get; private set; } = StartLightColor.Neutral;

  public event Action<StartLightColor> OnColorChanged;

  public void SetColor(StartLightColor color)
  {
    Color = color;
    OnColorChanged?.Invoke(Color);
  }
}