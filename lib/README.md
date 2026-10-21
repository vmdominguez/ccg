# Core Library

## Design

### Match

The core match logic is built around three concepts:

- **Commands** - extend from [`ICommand`](./Core/Match/Commands/ICommand.cs), commands represent inputs from a game controller. commands are translated into one or more actions.
- **Actions** - extend from [`IAction`](./Core/Match/Actions/IAction.cs), actions are match rules codified into objects. actions are resolved by the [`ActionEngine`](./Core/Match/Actions/ActionEngine.cs) and can produce more actions as well as events.
- **Events** - extend from [`IEvent`](./Core/Match/Events/IEvent.cs), events represent changes in match state. user interfaces can use the stream of events produced by execution of commands to represent the progression of a match.

### Serialization registration

When adding a concrete command, initial trigger, or play-card argument type:

- Declare a unique, nonempty public constant string: `CommandId`, `TriggerId`, or `ArgsId`, respectively.
- Register its ID and `FromDictionary` factory in the corresponding registry in [`MatchSnapshotConverter`](./Core/Serialization/MatchSnapshotConverter.cs) or [`PlayCardCommand`](./Core/Match/Commands/PlayCardCommand.cs).

[`RegistrationCompletenessTest`](./Core.Test/Serialization/RegistrationCompletenessTest.cs) discovers implementations in the Core assembly and checks that each registry contains an entry for each type. These checks validate registration only, not behavior; it is meant to catch cases when a one of these types are added but the registration step was missed.
