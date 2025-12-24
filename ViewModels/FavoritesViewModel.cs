using CinemaProjectt.Models;
using CinemaProjectt.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CinemaProjectt.ViewModels;

public partial class FavoritesViewModel : ViewModelBase
{
    private readonly IFilmRepository _filmRepository;
    private readonly ObservableCollection<Film> _allFavoriteFilms = new();

    [ObservableProperty]
    private ObservableCollection<Film> _filteredFilms;

    public FavoritesViewModel(IFilmRepository filmRepository)
    {
        _filmRepository = filmRepository;
        LoadFavoriteFilms();
    }

    public FavoritesViewModel() : this(new InMemoryFilmRepository()) { }

    private void LoadFavoriteFilms()
    {
        var favorites = _filmRepository.GetAllFilms()
                                       .Where(f => f.IsFavorite)
                                       .ToList();
        _allFavoriteFilms.Clear();
        foreach (var film in favorites)
            _allFavoriteFilms.Add(film);
        FilteredFilms = new ObservableCollection<Film>(_allFavoriteFilms);
    }

    [RelayCommand]
    private void Poisk(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            FilteredFilms = new ObservableCollection<Film>(_allFavoriteFilms);
        }
        else
        {
            var result = _allFavoriteFilms
                .Where(f => f.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
            FilteredFilms = new ObservableCollection<Film>(result);
        }
    }

    [RelayCommand]
    private void NavigateToMain()
    {
        OnNavigateToMain?.Invoke();
    }

    // ✅ УДАЛИТЬ ИЗ ИЗБРАННОГО — ТОЛЬКО ОДИН РАЗ
    [RelayCommand]
    private void RemoveFromFavorites(Film film)
    {
        if (film == null) return;
        film.IsFavorite = false;
        _filmRepository.UpdateFilm(film);
        LoadFavoriteFilms(); // Обновляем UI
    }

    // ✅ ОТМЕТИТЬ ПРОСМОТРЕННЫМ — ОБЯЗАТЕЛЬНО С [RelayCommand]
    [RelayCommand]
    private void MarkAsViewed(Film film)
    {
        if (film == null) return;
        film.LastViewed = DateTime.Now;
        _filmRepository.UpdateFilm(film);
        // UI обновится сам — LastViewed не влияет на отображение в этом списке
    }

    public event Action? OnNavigateToMain;
}