class Customer
{
    public string name { get; set; }
    public string phoneNumber { get; set; }
    public string email { get; set; }
    public string address { get; set; }
    public List<Order> Orders { get; set; } = new List<Order>();
}
