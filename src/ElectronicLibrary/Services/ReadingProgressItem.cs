namespace ElectronicLibrary.Services;

public sealed record ReadingProgressItem(int? CurrentChapterId, double Percent, int ScrollOffset);
