namespace AcademyPlatform.Modules.Tenancy.Persistence;

public enum BusinessType { Academy, Gym, Daycare, Other }

public enum TenantStatus { Active, Suspended }

public enum MemberRole { Owner, Admin, Staff, Viewer }

public enum MemberStatus { Active, Disabled }

/// <summary>Role granted when an invitation is accepted. Only academy creation makes OWNER (HU-01.01); the database rejects it for members.</summary>
public enum InvitationRole { Owner, Admin, Staff, Viewer }

public enum TaxIdType { Nit, Cc }

public enum TaxRegime { VatResponsible, NotVatResponsible, SimpleRegime }

public enum InvoicingProvider { Alegra, Factus, Dataico }
