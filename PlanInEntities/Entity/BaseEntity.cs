using System;

namespace PlanIn.Entities.Entity
{
    public abstract class BaseEntity : IEntity
    {
        public DateTime Created_at { get; set; } 
        public int? Created_user { get; set; }
        public DateTime? Updated_at { get; set; }
        public int? Updated_user { get; set; }
        public DateTime? Deleted_at { get; set; }
        public int? Deleted_user { get; set; }
    }
}
