namespace AcademyPlatform.Shared.Contracts;

/// <summary>
/// Entity with audit columns (<c>created_at</c>, <c>created_by</c>, <c>updated_at</c>, <c>updated_by</c>; real or shadow properties
/// with those names). The audit interceptor fills them from <see cref="ICurrentUser"/>; feature code never assigns them.
/// </summary>
public interface IAuditable;
