using CinemaProjectt.Models;
using CinemaProjectt.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CinemaProjectt.ViewModels;

public partial class RecentViewModel : ViewModelBase
{
    private readonly IFilmRepository _filmRepository;
    private readonly ObservableCollection<Film> _allRecentFilms = new();

    [ObservableProperty]
    private ObservableCollection<Film> _filteredFilms;

    public RecentViewModel(IFilmRepository filmRepository)
    {
        _filmRepository = filmRepository;
        LoadRecentFilms();
    }

    public RecentViewModel() : this(new InMemoryFilmRepository()) { }

    private void LoadRecentFilms()
    {
        var recent = _filmRepository.GetAllFilms()
                                    .Where(f => f.LastViewed.HasValue)
                                    .OrderByDescending(f => f.LastViewed)
                                    .ToList();

        _allRecentFilms.Clear();
        foreach (var film in recent)
            _allRecentFilms.Add(film);

        FilteredFilms = new ObservableCollection<Film>(_allRecentFilms);
    }

    [RelayCommand]
    private void Poisk(string? query)
    {
        var films = string.IsNullOrWhiteSpace(query)
            ? _allRecentFilms
            : _allRecentFilms.Where(f => f.Title.Contains(query, StringComparison.OrdinalIgnoreCase));

        FilteredFilms = new ObservableCollection<Film>(films);
    }

    [RelayCommand]
    private void NavigateToMain() => OnNavigateToMain?.Invoke();

    // ✅ УДАЛЕНИЕ ИЗ НЕДАВНИХ
    [RelayCommand]
    private void RemoveFromRecent(Film film)
    {
        if (film == null) return;
        film.LastViewed = null;
        _filmRepository.UpdateFilm(film);
        LoadRecentFilms(); // обновить список
    }


    [RelayCommand]
    private void MarkAsViewed(Film film)
    {
        if (film == null) return;
        film.MarkAsViewed();
        _filmRepository.UpdateFilm(film);
        LoadRecentFilms();
    }

    public event Action? OnNavigateToMain;
}