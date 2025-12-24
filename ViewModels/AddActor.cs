using System;
using System.Collections.Generic;
using System.Linq;
using CinemaProjectt.Models;
using CinemaProjectt.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CinemaProjectt.ViewModels;

public partial class AddActorViewModel : ObservableObject
{
    private readonly IFilmRepository _repo;
    private Author? _original;

    public event Action? OnRequestClose;

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string biography = string.Empty;
    [ObservableProperty] private string career = string.Empty;
    [ObservableProperty] private DateTime? birthDate;
    [ObservableProperty] private string genresText = string.Empty;

    public AddActorViewModel(IFilmRepository repo)
    {
        _repo = repo;
    }

    public bool IsEditMode => _original is not null;

    public void BeginAdd()
    {
        _original = null;
        Clear();
        SaveCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(IsEditMode));
    }

    public void BeginEdit(Author author)
    {
        _original = author;

        Name = author.Name;
        Biography = author.Biography;
        Career = author.Career;
        BirthDate = author.BirthDate;
        GenresText = string.Join(", ", author.Genres ?? new List<string>());

        SaveCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(IsEditMode));
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        var genres = (GenresText ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(g => g.Trim())
            .Where(g => g.Length > 0)
            .ToList();

        var author = _original ?? new Author();

        author.Name = Name.Trim();
        author.Biography = Biography.Trim();
        author.Career = Career.Trim();
        author.BirthDate = BirthDate;
        author.Genres = genres;

        if (_original is null)
            _repo.AddAuthor(author);
        else
            _repo.UpdateAuthor(author);

        Clear();
        OnRequestClose?.Invoke();
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand]
    private void Back()
    {
        Clear();
        OnRequestClose?.Invoke();
    }

    private void Clear()
    {
        Name = string.Empty;
        Biography = string.Empty;
        Career = string.Empty;
        BirthDate = null;
        GenresText = string.Empty;
    }

    partial void OnNameChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
}
