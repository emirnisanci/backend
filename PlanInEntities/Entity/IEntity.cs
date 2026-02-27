using System;

namespace PlanIn.Entities.Entity
{
    public interface IEntity
    {
        DateTime Created_at { get; set; }
        int? Created_user { get; set; }
        DateTime? Updated_at { get; set; }
        int? Updated_user { get; set; }
        DateTime? Deleted_at { get; set; }
        int? Deleted_user { get; set; }
    }
}
