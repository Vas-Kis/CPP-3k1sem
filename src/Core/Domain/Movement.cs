namespace Core.Domain;

// lab07 Add 1 - друга колекція для з'єднання: переміщення товару (Delta > 0 - прихід, Delta < 0 - видача).
public sealed class Movement
{
    public string Id { get; }
    public string ProductId { get; }
    public int Delta { get; }

    private Movement(string id, string productId, int delta)
    {
        Id = id;
        ProductId = productId;
        Delta = delta;
    }

    public static Movement Create(string id, string productId, int delta)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Ідентифікатор переміщення обов'язковий", nameof(id));
        if (string.IsNullOrWhiteSpace(productId))
            throw new ArgumentException("Ідентифікатор товару обов'язковий", nameof(productId));
        if (delta == 0)
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Зміна кількості не може дорівнювати нулю");

        return new Movement(id.Trim(), productId.Trim(), delta);
    }
}
