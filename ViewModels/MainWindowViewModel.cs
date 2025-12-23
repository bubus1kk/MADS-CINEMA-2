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
        // Зависимости
        private readonly IFilmRepository _filmRepository;

        // Навигация
        [ObservableProperty]
        private ObservableObject? _currentPage;

        [ObservableProperty]
        private bool _isDashboardVisible = true;

        // Данные для отображения (синхронизировано с вашим XAML)
        [ObservableProperty]
        private ObservableCollection<Film> _filteredFilms = new();

        [ObservableProperty]
        private ObservableCollection<Author> _authors = new();

        [ObservableProperty]
        private Author? _selectedAuthor;

        [ObservableProperty]
        private string _searchText = string.Empty;

        // Конструкторы
        public MainWindowViewModel(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;
            Initialize();
        }

        public MainWindowViewModel() : this(new InMemoryFilmRepository())
        {
        }

        private void Initialize()
        {
            LoadAllAuthors();
            LoadAllFilms();
        }

        // Загрузка данных
        private void LoadAllFilms()
        {
            var allFilms = _filmRepository.GetAllFilms();
            UpdateFilmsOnScreen(allFilms);
        }

        private void LoadAllAuthors()
        {
            var allAuthors = _filmRepository.GetAllAuthors();
            Authors.Clear();
            foreach (var author in allAuthors)
            {
                Authors.Add(author);
            }
        }

        // --- ЛОГИКА ФИЛЬТРАЦИИ ---

        // Вызывается автоматически при изменении текста поиска
        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

        // Вызывается автоматически при выборе автора в ComboBox
        partial void OnSelectedAuthorChanged(Author? value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var allFilms = _filmRepository.GetAllFilms();
            var filtered = allFilms.AsEnumerable();

            // Фильтр по тексту
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var query = SearchText.ToLower().Trim();
                filtered = filtered.Where(f => f.Title.ToLower().Contains(query) ||
                                             f.Genre.ToLower().Contains(query));
            }

            // Фильтр по автору
            if (SelectedAuthor != null)
            {
                filtered = filtered.Where(f => f.Authors != null &&
                                             f.Authors.Name == SelectedAuthor.Name);
            }

            UpdateFilmsOnScreen(filtered.ToList());
        }

        private void UpdateFilmsOnScreen(List<Film> filmsToDisplay)
        {
            // Используем Dispatcher для безопасного обновления UI из любого потока
            Dispatcher.UIThread.Post(() =>
            {
                FilteredFilms.Clear();
                foreach (var film in filmsToDisplay)
                {
                    FilteredFilms.Add(film);
                }
            });
        }

        // --- КОМАНДЫ НАВИГАЦИИ ---

        [RelayCommand]
        private void NavigateToDashboard()
        {
            CurrentPage = null;
            IsDashboardVisible = true;
        }

        [RelayCommand]
        private void NavigateToAddFilm()
        {
            var vm = new AddFilmViewModel();

            vm.OnRequestClose += () =>
            {
                CurrentPage = null;
                IsDashboardVisible = true;
                LoadAllFilms(); // Обновляем список после добавления
            };

            CurrentPage = vm;
            IsDashboardVisible = false;
        }

        [RelayCommand]
        private void NavigateToAddActor()
        {
            var vm = new AddActorViewModel();

            vm.OnRequestClose += () =>
            {
                CurrentPage = null;
                IsDashboardVisible = true;
                LoadAllAuthors(); // Обновляем список авторов
            };

            CurrentPage = vm;
            IsDashboardVisible = false; // Теперь дашборд скроется корректно
        }

        // --- КОМАНДЫ ДЕЙСТВИЙ ---

        [RelayCommand]
        private void MarkAsViewed(Film film)
        {
            if (film == null) return;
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
    }
}