using System;
using CinemaProjectt.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CinemaProjectt.ViewModels;

public partial class AddFilmViewModel : ObservableObject
{
    private Film? _original;

    //добавил мшк
    public event Action? OnRequestClose;

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string description = string.Empty;

    // Film.Genre есть (строка)
    [ObservableProperty] private string genre = string.Empty;

    // В Film нет Author — оставляем только для UI (пока)
    [ObservableProperty] private string author = string.Empty;

    // Для CalendarDatePicker удобно nullable
    [ObservableProperty] private DateTime? releaseDate;

    public bool IsEditMode => _original is not null;

    public void BeginAdd()
    {
        _original = null;
        Clear();
        SaveCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(IsEditMode));
    }

    public void BeginEdit(Film film)
    {
        _original = film;

        Title = film.Title ?? string.Empty;
        Description = film.Description ?? string.Empty;
        Genre = film.Genre ?? string.Empty;

        // Film.ReleaseDate не nullable
        ReleaseDate = film.ReleaseDate;

        SaveCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(IsEditMode));
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_original is null)
            _original = new Film();

        _original.Title = Title.Trim();
        _original.Description = Description.Trim();
        _original.Genre = Genre.Trim();

        _original.ReleaseDate = ReleaseDate ?? DateTime.Now;

        // Author пока некуда сохранять (в Film нет поля)
        Clear();

        //добавил мшк
        OnRequestClose?.Invoke();
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Title);


    //изменено мшк
    [RelayCommand]
    private void Back()
    {
        Clear();
        OnRequestClose?.Invoke();
    }
    //изменено мшк

    private void Clear()
    {
        Title = string.Empty;
        Description = string.Empty;
        Genre = string.Empty;
        Author = string.Empty;
        ReleaseDate = null;
    }

    partial void OnTitleChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
}
