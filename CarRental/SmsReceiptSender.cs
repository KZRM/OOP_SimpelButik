namespace CarRental;

class SmsReceiptSender : IReceiptSender
{
    public void Send(string text)
    {
        Console.WriteLine($"[SMS]: {text}");
    }
}
