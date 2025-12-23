using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CinemaProjectt.ViewModels;

public partial class FavoritesViewModel : ViewModelBase
{
    // Исходный список фильмов
    private readonly ObservableCollection<Film> _allFilms = new();

    // Отфильтрованный список (bind к ItemsControl)
    [ObservableProperty]
    private ObservableCollection<Film> _filteredFilms;

    public FavoritesViewModel()
    {
        // Инициализация тестовых данных (заменить на реальные)
        _allFilms.Add(new Film { Title = "Интерстеллар" });
        _allFilms.Add(new Film { Title = "Начало" });
        _allFilms.Add(new Film { Title = "Матрица" });
        _allFilms.Add(new Film { Title = "Властелин Колец" });
        _allFilms.Add(new Film { Title = "Гравитация" });

        FilteredFilms = new ObservableCollection<Film>(_allFilms);
    }

    [RelayCommand]
    private void Poisk(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            FilteredFilms = new ObservableCollection<Film>(_allFilms);
        }
        else
        {
            var result = _allFilms.Where(f => f.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            FilteredFilms = new ObservableCollection<Film>(result);
        }
    }

    [RelayCommand]
    private void NavigateToMain()
    {
        // Пример навигации — у тебя может быть свой NavigationService
        // Например:
        // NavigationService.NavigateTo(nameof(MainViewModel));
        // Или через событие/делегат:
        OnNavigateToMain?.Invoke();
    }

    // Событие для навигации (можно заменить на INavigationAware и т.п.)
    public event Action? OnNavigateToMain;
}

// Минимальная модель фильма
public class Film
{
    public string Title { get; set; } = string.Empty;
}

// Базовый ViewModel (если не используешь CommunityToolkit.Mvvm)
public partial class ViewModelBase : ObservableObject { }