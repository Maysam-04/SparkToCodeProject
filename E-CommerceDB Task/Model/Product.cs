using System.ComponentModel.DataAnnotations.Schema;

namespace E_CommerceDB_Task.Model;

public class Product
{
    public int ProductId { get; set; }
    
    public string ProductName { get; set; }
    
    public double ProductPrice { get; set; }
    
    // has 1-M
    [ForeignKey(("Cate"))]
    public int CategoryId{ get; set; }
    public Category Cate{get;set;}
    
    // has 1-M (OrderProduct)
    public List<OrderProduct>OrderProducts{ get; set; }
}