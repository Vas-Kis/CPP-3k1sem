namespace Core;

// lab08 S2, DoD5 - власний виняток для порушень бізнес-правил (не для поганих аргументів).
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception inner) : base(message, inner) { }
}
