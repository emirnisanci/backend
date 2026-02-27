using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class OTPRecord : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string EmailOrPhone { get; set; }
        public string Code { get; set; }
        public DateTime ExpireAt { get; set; }
    }
}
