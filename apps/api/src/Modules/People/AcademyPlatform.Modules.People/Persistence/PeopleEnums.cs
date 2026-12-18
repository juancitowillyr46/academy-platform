namespace AcademyPlatform.Modules.People.Persistence;

public enum DocumentType { Cc, Ti, Rc, Ce, Pa, Ppt, Pep, ForeignId }

public enum InvoiceDocumentType { Cc, Nit, Ce }

public enum NotifyChannel { Whatsapp, Email }

public enum DominantFoot { Right, Left, Both }

/// <summary>Undisclosed is "prefers not to say".</summary>
public enum Gender { Female, Male, Undisclosed }

/// <summary>In the order the player file lists them.</summary>
public enum Position { Goalkeeper, Defender, Midfielder, Forward }

public enum PlayerStatus { Active, Inactive, Graduated }

public enum ConsentPurpose { General, Health, Images }

public enum ConsentChannel { App, Paper, Whatsapp }

public enum Relationship { Mother, Father, Grandparent, UncleAunt, Self, Other }
