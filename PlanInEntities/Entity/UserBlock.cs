using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlanIn.Entities.Entity
{
    /// <summary>
    /// Kullanıcı A, Kullanıcı B'yi engellediğinde: BlockerId=A, BlockedId=B.
    /// A artık B'nin içeriklerini (etkinlik, feed) görmez.
    /// </summary>
    public class UserBlock
    {
        [Key]
        public int Id { get; set; }
        public int BlockerId { get; set; }
        public int BlockedId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(BlockerId))]
        [JsonIgnore]
        public User Blocker { get; set; } = null!;

        [ForeignKey(nameof(BlockedId))]
        [JsonIgnore]
        public User Blocked { get; set; } = null!;
    }
}
