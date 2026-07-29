using System.ComponentModel.DataAnnotations.Schema;

namespace E_CommerceDB_Task.Model;

public class OrderProduct
{
    public int OrderId { get; set; }
    
    public int ProductId { get; set; }
    
    public int Quantity { get; set; }
    
    //has 1-M
    [ForeignKey(("ProductId"))]
    public Product Product{get;set;}
    
    //Contain 1-M
    [ForeignKey(("OrderId"))]
    public Order Order{get;set;}
}