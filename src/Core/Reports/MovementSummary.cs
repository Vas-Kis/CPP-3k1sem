namespace Core.Reports;

// lab07 Add 1 - зведений DTO: дані товару разом із підсумками його переміщень.
public sealed record MovementSummary(string Sku, string Name, string Unit, int Count, int Received, int Issued);
