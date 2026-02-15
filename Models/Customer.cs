namespace Internship2026.Models
{
    public class Customer
    {
        public int Id { get; set; }

        public string FirstName { get; set; } 
        public string LastName { get; set; } 
        public string Email { get; set; } 

        public DateTime RegisteredAt { get; set; }

        public Address Address { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
