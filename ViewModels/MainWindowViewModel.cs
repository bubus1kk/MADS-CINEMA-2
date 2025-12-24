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

        // ПРАВКА ДАТЫ: Используем DateTimeOffset для связи с календарем, 
        // но храним как DateTime для поиска.
        private DateTimeOffset? _selectedDateOffset;
        public DateTimeOffset? SelectedDate
        {
            get => _selectedDateOffset;
            set
            {
                if (SetProperty(ref _selectedDateOffset, value))
                {
                    // Обновляем фильтр сразу при выборе, если нужно, 
                    // или просто сохраняем значение
                }
            }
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

            // Добавляем пустой элемент для сброса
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

            // ПРАВКА ФИЛЬТРА: Явное сравнение дат
            if (SelectedDate.HasValue)
            {
                var searchDate = SelectedDate.Value.DateTime.Date;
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
        }

        [RelayCommand]
        private void NavigateToAddFilm()
        {
            var vm = new AddFilmViewModel();
            vm.OnRequestClose += NavigateToDashboard;
            CurrentPage = vm;
            IsDashboardVisible = false;
        }

        [RelayCommand]
        private void NavigateToAddActor()
        {
            var vm = new AddActorViewModel();
            vm.OnRequestClose += NavigateToDashboard;
            CurrentPage = vm;
            IsDashboardVisible = false;
        }

        [RelayCommand]
        private void MarkAsViewed(Film film)
        {
            if (film == null)
                return;

            film.LastViewed = DateTime.Now;
            _filmRepository.UpdateFilm(film);
        }


        [RelayCommand]
        private void ToggleFavorite(Film film)
        {
            if (film == null) return;
            film.IsFavorite = !film.IsFavorite;
            _filmRepository.UpdateFilm(film);
        }
        // MainWindowViewModel.cs (фрагмент, который обрабатывает переход)
        [RelayCommand]
        private void NavigateToRecent()
        {
            var vm = new RecentViewModel(_filmRepository);
            vm.OnNavigateToMain += NavigateToDashboard; // Возврат на главную
            CurrentPage = vm;
            IsDashboardVisible = false;
        }


    }
}