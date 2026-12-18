namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>What a concept charges for, used by the reports.</summary>
public enum ConceptCategory { MonthlyFee, EnrollmentFee, Uniform, Tournament, Other }

public enum BillingPeriod { Monthly, Once }

public enum EnrollmentStatus { Active, Paused, Ended }

public enum ChargeStatus { Pending, Partial, Paid, Void }

public enum PaymentMethod { Cash, Transfer, Nequi, Daviplata, Card }

public enum PaymentStatus { Confirmed, Reversed }
