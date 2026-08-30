using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Serialization.Commands;

/// <summary>
/// Converts between <see cref="ICommand"/> and <see cref="CommandDto"/>.
/// </summary>
public class CommandConverter(ICommandCodecRegistry registry) {
  protected readonly ICommandCodecRegistry _registry = registry;

  public CommandDto ToDto(ICommand command) {
    if (!_registry.TryGetValue(command.Id, out var codec)) {
      throw new InvalidOperationException($"Unknown command: {command.Id}");
    }

    return new CommandDto(command.Id, codec.Version, codec.Serialize(command));
  }

  public ICommand FromDto(CommandDto dto) {
    if (!_registry.TryGetValue(dto.CommandId, dto.Version, out var codec)) {
      throw new InvalidOperationException($"Unknown command: {dto.CommandId}");
    }

    return codec.Deserialize(dto.Payload);
  }
}
