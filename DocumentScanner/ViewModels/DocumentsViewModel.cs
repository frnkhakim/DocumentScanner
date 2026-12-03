using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentScanner.Interfaces;
using DocumentScanner.Models;

namespace DocumentScanner.ViewModels;

public partial class DocumentsViewModel : ObservableObject
{
    private readonly IDocumentRepository _repository;
    private readonly IDocumentStorage _storage;
    private readonly ICaptureService _capture;

    public ObservableCollection<DocumentListItem> Documents { get; } = new();

    [ObservableProperty]
    private bool _isBusy;

    public DocumentsViewModel(
        IDocumentRepository repository,
        IDocumentStorage storage,
        ICaptureService capture)
    {
        _repository = repository;
        _storage = storage;
        _capture = capture;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;        // guard against a double-tap or a re-entrant refresh
        IsBusy = true;

        try
        {
            Documents.Clear();

            foreach (var doc in await _repository.GetAllAsync())
            {
                var firstPage = doc.Pages.FirstOrDefault();

                Documents.Add(new DocumentListItem
                {
                    Id = doc.Id,
                    Title = doc.Title,
                    PageCount = doc.Pages.Count,
                    Thumbnail = firstPage is null
                        ? null
                        : ImageSource.FromStream(() =>
                            _storage.OpenPageAsync(doc.Id, firstPage.FileName).Result)
                });
            }
        }
        finally
        {
            IsBusy = false;        // runs even if something throws
        }
    }

    [RelayCommand]
    private async Task NewDocumentAsync()
    {
        await using var captured = await _capture.CapturePageAsync();
        if (captured is null) return;          // cancelled — nothing to do

        var document = new ScannedDocument();

        var fileName = await _storage.SavePageAsync(document.Id, captured);
        document.AddPage(fileName);

        await _repository.AddAsync(document);
        await LoadAsync();                     // refresh the list
    }
}