using System;
using System.Collections.ObjectModel;
using CinemaProjectt.Models;
using CinemaProjectt.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CinemaProjectt.ViewModels;

public partial class AddFilmViewModel : ObservableObject
{
    private readonly IFilmRepository _repo;
    private Film? _original;

    public event Action? OnRequestClose;

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private string genre = string.Empty;
    [ObservableProperty] private DateTime? releaseDate;

    [ObservableProperty] private ObservableCollection<Author> authors = new();
    [ObservableProperty] private Author? selectedAuthor;

    public AddFilmViewModel(IFilmRepository repo)
    {
        _repo = repo;

        // список авторов для комбобокса
        Authors = new ObservableCollection<Author>(_repo.GetAllAuthors());
    }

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

        Title = film.Title;
        Description = film.Description;
        Genre = film.Genre;
        ReleaseDate = film.ReleaseDate;

        SelectedAuthor = film.Authors;

        SaveCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(IsEditMode));
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        var film = _original ?? new Film();

        film.Title = Title.Trim();
        film.Description = Description.Trim();
        film.Genre = Genre.Trim();
        film.ReleaseDate = ReleaseDate ?? DateTime.Now;
        film.Authors = SelectedAuthor;

        // картинка по умолчанию как у сидов
        if (string.IsNullOrWhiteSpace(film.ImagePath))
            film.ImagePath = "/Assets/placeholder.jpg";

        if (_original is null)
            _repo.AddFilm(film);
        else
            _repo.UpdateFilm(film);

        Clear();
        OnRequestClose?.Invoke();
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Title);

    [RelayCommand]
    private void Back()
    {
        Clear();
        OnRequestClose?.Invoke();
    }

    private void Clear()
    {
        Title = string.Empty;
        Description = string.Empty;
        Genre = string.Empty;
        ReleaseDate = null;
        SelectedAuthor = null;
    }

    partial void OnTitleChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
}
