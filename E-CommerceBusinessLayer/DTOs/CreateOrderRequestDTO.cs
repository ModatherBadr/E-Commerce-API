public class CreateOrderRequestDTO
{
    public int AddressID { get; set; }
}

public class UpdateOrderStatusRequestDTO
{
    public string Status { get; set; } = string.Empty;
}