using DocumentScanner.Interfaces;
using DocumentScanner.Models;

namespace DocumentScanner.Services;

// TEMPORARY — replaced by a SQLite repository in Lesson 6.
// Documents are lost when the app closes.
public class InMemoryDocumentRepository : IDocumentRepository
{
    private readonly List<ScannedDocument> _documents = new();

    public Task<IReadOnlyList<ScannedDocument>> GetAllAsync() =>
        Task.FromResult<IReadOnlyList<ScannedDocument>>(_documents);

    public Task AddAsync(ScannedDocument document)
    {
        _documents.Add(document);
        return Task.CompletedTask;
    }
}