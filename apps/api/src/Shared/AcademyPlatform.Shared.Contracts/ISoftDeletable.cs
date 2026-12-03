namespace AcademyPlatform.Shared.Contracts;

/// <summary>Soft-deleted entity (catalogs and people, 5.2): a <c>Remove()</c> stores <c>deleted_at</c>/<c>deleted_by</c> and the <c>SoftDelete</c> filter hides it.</summary>
public interface ISoftDeletable
{
    public DateTimeOffset? DeletedAt { get; set; }

    public Guid? DeletedBy { get; set; }
}
