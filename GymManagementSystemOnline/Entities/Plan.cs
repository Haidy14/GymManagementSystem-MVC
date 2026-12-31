using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemOnline.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;

        //[Required(ErrorMessage = "Description Is Required")]
        //[Length(5,100, ErrorMessage = "Description Must Be Between 5 and 100")]
        public string Description { get; set; } = default!;

        //[Range(5, 365, ErrorMessage = "DurationDays Must Be Between 5 and 365")]
        public int DurationDays { get; set; }

        //[Range(0.1, 10000, ErrorMessage = "Price Must Be Between 0.1 and 10000")]
        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public ICollection<MemberShip> PlanSubscriptions { get; set; } = default!;
    }
}
