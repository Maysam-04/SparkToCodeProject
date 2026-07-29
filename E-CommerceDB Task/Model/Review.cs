using System.ComponentModel.DataAnnotations.Schema;

namespace E_CommerceDB_Task.Model;

public class Review
{
    public int ReviewId { get; set; }
    
    public int OrderId { get; set; }
    
    public string ReviewComment { get; set; }
    
    public DateTime ReviewDate { get; set; }
    
    public string ReviewRating { get; set; }
    
    //has 1-1( Order)
    public Order Order{get;set;}
}