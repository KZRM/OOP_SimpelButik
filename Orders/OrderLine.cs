class OrderLine
{
    public Ware Ware { get; set; }
    public int Quantity { get; set; }

    public OrderLine(Ware ware, int quantity)
    {
        Ware = ware;
        Quantity = quantity;
    }
}
