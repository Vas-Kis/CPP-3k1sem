namespace Core.Reports;

public sealed record MovementSummary(string Sku, string Name, string Unit, int Count, int Received, int Issued);
