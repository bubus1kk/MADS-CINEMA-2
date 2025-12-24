using Avalonia.Threading;
using CinemaProjectt.Models;
using CinemaProjectt.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CinemaProjectt.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly IFilmRepository _filmRepository;

        [ObservableProperty]
        private ObservableObject? _currentPage;

        [ObservableProperty]
        private bool _isDashboardVisible = true;

        [ObservableProperty]
        private ObservableCollection<Film> _filteredFilms = new();

        [ObservableProperty]
        private ObservableCollection<Author> _authors = new();

        [ObservableProperty]
        private Author? _selectedAuthor;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private DateTime? _selectedDate;

        [ObservableProperty]
        private bool _isSearchBarVisible = true;
        public void SetSearchBarVisibility(bool isVisible)
        {
            IsSearchBarVisible = isVisible;
        }

        public MainWindowViewModel(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;
            Initialize();
        }

        public MainWindowViewModel() : this(new InMemoryFilmRepository()) { }

        private void Initialize()
        {
            LoadAllAuthors();
            LoadAllFilms();
        }

        private void LoadAllFilms()
        {
            var allFilms = _filmRepository.GetAllFilms();
            UpdateFilmsOnScreen(allFilms);
        }

        private void LoadAllAuthors()
        {
            var allAuthors = _filmRepository.GetAllAuthors();
            Authors.Clear();

            Authors.Add(new Author { Name = "Все авторы", ImagePath = "" });

            foreach (var author in allAuthors)
            {
                Authors.Add(author);
            }
        }

        
        [RelayCommand]
        private void SearchFilms()
        {
            ApplyFilters();
        }

        // Команда для сброса фильтра по дате
        [RelayCommand]
        private void ClearDateFilter()
        {
            SelectedDate = null;
            ApplyFilters();
        }

        // Команда для сброса фильтра по автору
        [RelayCommand]
        private void ClearAuthorFilter()
        {
            SelectedAuthor = Authors.FirstOrDefault(a => a.Name == "Все авторы");
            ApplyFilters();
        }

        // Команда для сброса всех фильтров
        [RelayCommand]
        private void ClearAllFilters()
        {
            SearchText = string.Empty;
            SelectedAuthor = Authors.FirstOrDefault(a => a.Name == "Все авторы");
            SelectedDate = null;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var allFilms = _filmRepository.GetAllFilms();
            var filtered = allFilms.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var query = SearchText.ToLower().Trim();
                filtered = filtered.Where(f => f.Title.ToLower().Contains(query));
            }

            if (SelectedAuthor != null && SelectedAuthor.Name != "Все авторы")
            {
                filtered = filtered.Where(f => f.Authors != null && f.Authors.Name == SelectedAuthor.Name);
            }

            if (SelectedDate.HasValue)
            {
                var searchDate = SelectedDate.Value.Date;
                filtered = filtered.Where(f => f.ReleaseDate.Date == searchDate);
            }

            UpdateFilmsOnScreen(filtered.ToList());
        }

        private void UpdateFilmsOnScreen(List<Film> filmsToDisplay)
        {
            Dispatcher.UIThread.Post(() =>
            {
                FilteredFilms.Clear();
                foreach (var film in filmsToDisplay)
                {
                    FilteredFilms.Add(film);
                }
            });
        }

        [RelayCommand]
        public void NavigateToDashboard()
        {
            CurrentPage = null;
            IsDashboardVisible = true;
            SetSearchBarVisibility(true);
        }

        [RelayCommand]
        private void NavigateToAddFilm()
        {
            var vm = new AddFilmViewModel(_filmRepository);
            vm.OnRequestClose += () =>
            {
                NavigateToDashboard();
                RefreshDashboard();
            };
            CurrentPage = vm;
            IsDashboardVisible = false;
            SetSearchBarVisibility(false);
        }

        [RelayCommand]
        private void NavigateToAddActor()
        {
            var vm = new AddActorViewModel(_filmRepository);
            vm.OnRequestClose += () =>
            {
                NavigateToDashboard();
                RefreshDashboard();
            };
            CurrentPage = vm;
            IsDashboardVisible = false;
            SetSearchBarVisibility(false);
        }

        [RelayCommand]
        private void MarkAsViewed(Film film)
        {
            if (film == null) return;
            film.MarkAsViewed(); // ← ЭТОГО не хватало!
            _filmRepository.UpdateFilm(film);
        }

        [RelayCommand]
        private void ToggleFavorite(Film film)
        {
            if (film == null) return;
            film.IsFavorite = !film.IsFavorite;
            _filmRepository.UpdateFilm(film);
        }
        private void RefreshDashboard()
        {
            LoadAllAuthors();
            ApplyFilters(); // или LoadAllFilms();
        }


        private void RefreshDashboard()
        {
            LoadAllAuthors();
            ApplyFilters(); 

        }

        [RelayCommand]
        private void NavigateToRecent()
        {
            var vm = new RecentViewModel(_filmRepository);
            vm.OnNavigateToMain += NavigateToDashboard;
            CurrentPage = vm;
            IsDashboardVisible = false;
        }
        //Переход на страницу избранное
            [RelayCommand]
            private void NavigateToFavorites()
            {
                var vm = new FavoritesViewModel(_filmRepository);
                vm.OnNavigateToMain += NavigateToDashboard;
                CurrentPage = vm;
                IsDashboardVisible = false;
                SetSearchBarVisibility(false);
            }
    }
}