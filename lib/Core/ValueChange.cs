namespace vmd.ccg.Core;

public record ValueChange(int Value, int Delta) {
  public override string ToString() => $"{Value} ({(Delta >= 0 ? "+" : "")}{Delta})";

  public static implicit operator ValueChange((int Value, int Delta) tuple) => new(tuple.Value, tuple.Delta);
}
