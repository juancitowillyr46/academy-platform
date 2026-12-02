namespace AcademyPlatform.Modules.Tenancy.Persistence;

public enum BusinessType { Academy, Gym, Daycare, Other }

public enum TenantStatus { Active, Suspended }

public enum MemberRole { Owner, Admin, Staff, Viewer }

public enum MemberStatus { Active, Disabled }

/// <summary>Rol al aceptar una invitación: nunca OWNER.</summary>
public enum InvitationRole { Admin, Staff, Viewer }

public enum AuditActorType { User, System }

public enum AuditAction { Create, Update, Delete, Restore, Login, Invite }

public enum TaxIdType { Nit, Cc }

public enum TaxRegime { VatResponsible, NotVatResponsible, SimpleRegime }

public enum InvoicingProvider { Alegra, Factus, Dataico }
