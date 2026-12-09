namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; set; }
   public  int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    public string CustomerName { get; set; }
    public int CustomerId {get; set;} 
    public string PhoneNumber { get; set; }
    public string DeliveryAddress { get; set; }
    public int Quantity {get; set;}
    public decimal TotalAmount {get; set;}
    public string Status { get; set; } = "Pending"; // Default status is "Pending"

}


