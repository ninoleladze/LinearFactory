namespace LinearFactory.Application.Exceptions;

public class InsufficientStockException : Exception
{
    public InsufficientStockException(string productName, int available, int requested)
        : base($"Insufficient stock for '{productName}'. Available: {available}, Requested: {requested}.") { }
}
