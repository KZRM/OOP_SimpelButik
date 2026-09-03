namespace CarRental;

class EmailReceiptSender : IReceiptSender
{
    public void Send(string text)
    {
        Console.WriteLine($"[E-mail]: {text}");
    }
}
