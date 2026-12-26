namespace E_CommerceDataAccessLayer.DTOs;

public class OrderDTO
{
    public int OrderID { get; set; }
    public int UserID { get; set; }
    public int AddressID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public string ShippingCountry { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string? ShippingState { get; set; }
    public string ShippingStreet { get; set; } = string.Empty;
    public string? ShippingPostalCode { get; set; }
}