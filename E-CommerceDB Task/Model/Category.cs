namespace E_CommerceDB_Task.Model;

public class Category
{
    public int CategoryId { get; set; }
    
    public string CategoryName { get; set; }
    
    public string CategoryDescription { get; set; }
    
    //has 1-M
    public List<Product> Products { get; set; }
    
}