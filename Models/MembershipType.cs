using System.ComponentModel.DataAnnotations;

namespace tp3oolab.Models
{
    public class MembershipType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public decimal SignUpFee { get; set; }

        public int DurationInMonth { get; set; }

        public float DiscountRate { get; set; }

        // Relation one-to-Many
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();


    }
}
