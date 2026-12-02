namespace AcademyPlatform.Shared.Contracts;

/// <summary>
/// Entidad con columnas de auditoría (<c>created_at</c>, <c>created_by</c>, <c>updated_at</c>, <c>updated_by</c>; propiedades reales o sombra
/// con esos nombres). Las llena el interceptor de auditoría desde <see cref="ICurrentUser"/>; el código de las features nunca las asigna.
/// </summary>
public interface IAuditable;
