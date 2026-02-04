namespace OrderManagement.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; } // Unique
        public string Phone { get; set; } // Unique
        public bool IsActive { get; set; }
    }   

}
