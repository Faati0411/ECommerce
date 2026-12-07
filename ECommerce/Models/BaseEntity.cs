namespace ECommerce.Models
{
    public class BaseEntity
    {        
            public int Id { get; set; }
            public required DateTime CreatedAt { get; set; } 
            public DateTime? UpdatedAt { get; set; }
        
    }
}
