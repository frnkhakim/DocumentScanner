using DocumentScanner.Models;

namespace DocumentScanner.Interfaces;

public interface IDocumentRepository
{
    Task<IReadOnlyList<ScannedDocument>> GetAllAsync();

    Task AddAsync(ScannedDocument document);
}