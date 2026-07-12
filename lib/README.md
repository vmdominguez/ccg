# Core Library

## Design

### Match

The core match logic is built around three concepts:

- **Commands** - extend from [`ICommand`](./Core/Match/Commands/ICommand.cs), commands represent inputs from a game controller. commands are translated into one or more actions.
- **Actions** - extend from [`IAction`](./Core/Match/Actions/IAction.cs), actions are match rules codified into objects. actions are resolved by the [`ActionEngine`](./Core/Match/Actions/ActionEngine.cs) and can produce more actions as well as events.
- **Events** - extend from [`IEvent`](./Core/Match/Events/IEvent.cs), events represent changes in match state. user interfaces can use the stream of events produced by execution of commands to represent the progression of a match.
