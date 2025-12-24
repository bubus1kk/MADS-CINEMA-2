using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CinemaProjectt.Models;

namespace CinemaProjectt.ViewModels;

public partial class RecentViewModel : ViewModelBase
{
    private readonly ObservableCollection<Film> _allFilms = new();

    [ObservableProperty]
    private ObservableCollection<Film> _filteredFilms;

    public RecentViewModel()
    {
        _allFilms.Add(new Film { Title = "Дюна: Часть 2"});
        _allFilms.Add(new Film { Title = "Оппенгеймер" });
        _allFilms.Add(new Film { Title = "Барби"});
        _allFilms.Add(new Film { Title = "Машина желаний"});
        _allFilms.Add(new Film { Title = "Годзилла и Конг"});

        FilteredFilms = new ObservableCollection<Film>(_allFilms);
    }

    [RelayCommand]
    private void Poisk(string? query)
    {
        var films = string.IsNullOrWhiteSpace(query)
            ? _allFilms
            : _allFilms.Where(f => f.Title.Contains(query, StringComparison.OrdinalIgnoreCase));

        FilteredFilms = new ObservableCollection<Film>(films);
    }

    [RelayCommand]
    private void NavigateToMain() => OnNavigateToMain?.Invoke();

    public event Action? OnNavigateToMain;
}