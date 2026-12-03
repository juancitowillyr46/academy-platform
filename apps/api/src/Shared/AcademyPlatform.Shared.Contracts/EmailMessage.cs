namespace AcademyPlatform.Shared.Contracts;

/// <summary>Plain-text email. The text may carry secrets (links with tokens): never log it.</summary>
public sealed record EmailMessage(string To, string Subject, string Text);
