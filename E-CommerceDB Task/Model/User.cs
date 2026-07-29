namespace E_CommerceDB_Task.Model;

public class User
{
    public int UserId { get; set; }
    
    public string UserFirstName { get; set; }
    
    public string UserLastName { get; set; }
    
    public string UserPassword { get; set; }
    
    public string UserEmail { get; set; }
    
    public string UserPhoneNumber { get; set; }
    
    public string UserAddress { get; set; }
    
    // Place 1-M
    public List<Order> Orders { get; set; }
}