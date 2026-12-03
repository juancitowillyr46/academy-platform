namespace AcademyPlatform.Modules.Tenancy.Persistence;

public enum BusinessType { Academy, Gym, Daycare, Other }

public enum TenantStatus { Active, Suspended }

public enum MemberRole { Owner, Admin, Staff, Viewer }

public enum MemberStatus { Active, Disabled }

/// <summary>Rol al aceptar una invitación. OWNER solo lo crea el alta de la academia (HU-01.01); la base lo rechaza a los miembros.</summary>
public enum InvitationRole { Owner, Admin, Staff, Viewer }

public enum TaxIdType { Nit, Cc }

public enum TaxRegime { VatResponsible, NotVatResponsible, SimpleRegime }

public enum InvoicingProvider { Alegra, Factus, Dataico }
