using System;
using System.Linq;
using System.Collections.Generic;
using CinemaProjectt.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CinemaProjectt.ViewModels;

public partial class AddActorViewModel : ObservableObject
{
    private Author? _original;
    
    //добавил мшк
    public event Action? OnRequestClose;

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string biography = string.Empty;
    [ObservableProperty] private string career = string.Empty;
    [ObservableProperty] private DateTime? birthDate;
    [ObservableProperty] private string genresText = string.Empty;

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

        if (_original is null)
            _original = new Author();

        _original.Name = Name.Trim();
        _original.Biography = Biography.Trim();
        _original.Career = Career.Trim();
        _original.BirthDate = BirthDate;
        _original.Genres = genres;

        Clear();

        //добавил мшк
        OnRequestClose?.Invoke();
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand]
    private void Back() => Clear();

    private void Clear()
    {
        Name = string.Empty;
        Biography = string.Empty;
        Career = string.Empty;
        BirthDate = null;
        GenresText = string.Empty;

        //добавил мшк
        OnRequestClose?.Invoke();
    }

    partial void OnNameChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
}
