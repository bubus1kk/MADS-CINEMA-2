// RecentViewModel.cs
using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CinemaProjectt.Models;
using CinemaProjectt.Repositories;

namespace CinemaProjectt.ViewModels
{
    public partial class RecentViewModel : ObservableObject
    {
        private readonly IFilmRepository _filmRepository;
        private readonly ObservableCollection<Film> _allFilms = new();

        [ObservableProperty]
        private ObservableCollection<Film> _filteredFilms;

        public RecentViewModel(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;

            // Загружаем все фильмы из репозитория
            var films = _filmRepository.GetAllFilms();
            foreach (var film in films)
            {
                _allFilms.Add(film);
            }

            FilteredFilms = new ObservableCollection<Film>(_allFilms);
        }

        // Команда поиска фильмов по названию
        [RelayCommand]
        private void Poisk(string? query)
        {
            var films = string.IsNullOrWhiteSpace(query)
                ? _allFilms
                : _allFilms.Where(f => f.Title.Contains(query, StringComparison.OrdinalIgnoreCase));

            FilteredFilms = new ObservableCollection<Film>(films);
        }

        // Команда возврата на главную страницу
        [RelayCommand]
        private void NavigateToMain() => OnNavigateToMain?.Invoke();

        public event Action? OnNavigateToMain;
    }
}
