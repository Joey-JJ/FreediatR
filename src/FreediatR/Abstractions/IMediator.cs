namespace FreediatR;

/// <summary>
/// Defines a mediator to encapsulate request/response interaction patterns.
/// Currently extends ISender, but kept separate for future extensibility
/// (e.g., adding IPublisher for notifications).
/// </summary>
public interface IMediator : ISender
{
}
