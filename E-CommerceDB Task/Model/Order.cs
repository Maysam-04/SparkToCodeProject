using System.ComponentModel.DataAnnotations.Schema;

namespace E_CommerceDB_Task.Model;

public class Order
{
    public int OrderId { get; set; }
    
    public DateTime OrderDate { get; set; }
    
    public string OrderStatus { get; set; }
    
    public double OrderTotalAmount { get; set; }
    
    // Place 1-M
    [ForeignKey(("User"))]
    public int UserId{ get; set; }
    public User User{get;set;}
    
    //Contain 1-M
    public List<OrderProduct>OrderProducts{ get; set; }
    
    //has 1-1 (Review)
    [ForeignKey(("Rev"))]
    public int ReviewId { get; set; }
    public Review Rev{get;set;}
}