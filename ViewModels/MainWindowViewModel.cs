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

        // Наблюдаемые свойства
        [ObservableProperty]
        private ObservableCollection<Film> _films = new();

        [ObservableProperty]
        private DateTime? _selectedDate;

        [ObservableProperty]
        private ObservableCollection<Author> _authors = new();

        [ObservableProperty]
        private Author? _selectedAuthor;

        [ObservableProperty]
        private string _searchQuery = string.Empty;

        // Конструктор с внедрением репозитория (для использования в коде)
        public MainWindowViewModel(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;
            Initialize();
        }

        // Конструктор по умолчанию (для XAML)
        public MainWindowViewModel() : this(new InMemoryFilmRepository())
        {
        }

        // Инициализация данных
        private void Initialize()
        {
            LoadInitialData();
        }

        // Загрузка начальных данных
        private void LoadInitialData()
        {
            LoadAllFilms();
            LoadAllAuthors();
        }

        // Загрузка всех фильмов из репозитория
        private void LoadAllFilms()
        {
            var allFilms = _filmRepository.GetAllFilms();
            UpdateFilmsOnScreen(allFilms);
        }

        // Загрузка всех авторов из репозитория
        private void LoadAllAuthors()
        {
            var allFilms = _filmRepository.GetAllFilms();

            var allAuthors = allFilms
                .Select(f => f.Authors)
                .Where(a => a != null)
                .DistinctBy(a => a.Name)
                .ToList();

            Dispatcher.UIThread.Post(() =>
            {
                Authors.Clear();
                foreach (var author in allAuthors)
                {
                    Authors.Add(author);
                }
            });
        }

        // Применение фильтра по дате
        partial void OnSelectedDateChanged(DateTime? value)
        {
            ApplyDateFilter();
        }

        // Применение фильтра по автору
        partial void OnSelectedAuthorChanged(Author? value)
        {
            ApplyAuthorFilter();
        }

        // Автоматический поиск при изменении запроса
        partial void OnSearchQueryChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                LoadAllFilms();
            }
            else
            {
                Dispatcher.UIThread.InvokeAsync(() =>
                {
                    SearchFilmsInternal();
                }, DispatcherPriority.Background);
            }
        }

        // Применение фильтра по дате
        private void ApplyDateFilter()
        {
            if (SelectedDate == null)
            {
                LoadAllFilms();
                return;
            }

            var filteredFilms = _filmRepository.GetAllFilms()
                .Where(film => film.ReleaseDate.Date == SelectedDate.Value.Date)
                .ToList();

            UpdateFilmsOnScreen(filteredFilms);
        }

        // Применение фильтра по автору
        private void ApplyAuthorFilter()
        {
            if (SelectedAuthor == null)
            {
                LoadAllFilms();
                return;
            }

            var filteredFilms = _filmRepository.GetAllFilms()
                .Where(film => film.Authors != null &&
                              film.Authors.Name == SelectedAuthor.Name)
                .ToList();

            UpdateFilmsOnScreen(filteredFilms);
        }

        // Внутренний метод поиска
        private void SearchFilmsInternal()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                LoadAllFilms();
                return;
            }

            var searchQuery = SearchQuery.ToLower().Trim();

            var filteredFilms = _filmRepository.GetAllFilms()
                .Where(film =>
                    film.Title.ToLower().Contains(searchQuery) ||
                    film.Description.ToLower().Contains(searchQuery) ||
                    (film.Authors?.Name.ToLower().Contains(searchQuery) ?? false) ||
                    film.Genre.ToLower().Contains(searchQuery))
                .ToList();

            UpdateFilmsOnScreen(filteredFilms);
        }

        // Обновление списка фильмов на экране
        private void UpdateFilmsOnScreen(List<Film> filmsToDisplay)
        {
            Dispatcher.UIThread.Post(() =>
            {
                Films.Clear();
                foreach (var film in filmsToDisplay)
                {
                    Films.Add(film);
                }
            });
        }

        // Команды
        [RelayCommand]
        private void NavigateToFavorites()
        {
            Console.WriteLine("Переход в раздел 'Избранное'");
        }

        [RelayCommand]
        private void NavigateToRecent()
        {
            Console.WriteLine("Переход в раздел 'Недавние'");
        }

        [RelayCommand]
        private void MarkAsViewed(Film film)
        {
            if (film == null) return;

            film.LastViewed = DateTime.Now;
            _filmRepository.UpdateFilm(film);
            Console.WriteLine($"Фильм '{film.Title}' добавлен в недавние");
        }

        [RelayCommand]
        private void ToggleFavorite(Film film)
        {
            if (film == null) return;

            film.IsFavorite = !film.IsFavorite;
            _filmRepository.UpdateFilm(film);

            string action = film.IsFavorite ? "добавлен в избранное" : "удален из избранного";
            Console.WriteLine($"Фильм '{film.Title}' {action}");
        }

        [RelayCommand]
        private void SearchFilms()
        {
            SearchFilmsInternal();
        }

        [RelayCommand]
        private void AddNewFilm()
        {
            try
            {
                Console.WriteLine("Инициализация создания нового фильма");

                // В реальном приложении здесь будет:
                // 1. Создание новой пустой модели Film
                // 2. Открытие диалогового окна редактирования
                // 3. Ожидание ввода данных пользователем

                // Для демонстрации создадим тестовый фильм
                var newFilm = new Film
                {
                    Id = _filmRepository.GetAllFilms().Max(f => f.Id) + 1,
                    Title = $"Новый фильм {DateTime.Now:HHmmss}",
                    ReleaseDate = DateTime.Now,
                    Description = "Описание нового фильма",
                    Authors = Authors.FirstOrDefault() ?? new Author
                    {
                        Name = "Неизвестный автор",
                        ImagePath = "/Assets/Authors/placeholder.jpg"
                    },
                    Genre = "Драма",
                    IsFavorite = false,
                    LastViewed = null,
                    ImagePath = "/Assets/Images/placeholder.jpg"
                };

                // Добавляем фильм в репозиторий
                _filmRepository.AddFilm(newFilm);

                // Обновляем отображение
                LoadAllFilms();

                Console.WriteLine($"Создан и добавлен новый фильм: '{newFilm.Title}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании фильма: {ex.Message}");
                // В реальном приложении здесь должна быть валидация и обработка ошибок
            }
        }
    }
}