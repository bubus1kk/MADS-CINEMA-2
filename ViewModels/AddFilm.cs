using System;
using System.Collections.ObjectModel;
using System.Linq;
using CinemaProjectt.Models;
using CinemaProjectt.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CinemaProjectt.ViewModels
{
    public partial class AddFilmViewModel : ObservableObject
    {
        private readonly IFilmRepository _repo;

        public event Action? OnRequestClose;

        [ObservableProperty] private string _title = "";
        [ObservableProperty] private string _description = "";
        [ObservableProperty] private string _genre = "";
        [ObservableProperty] private DateTime? _releaseDate;

        // ✅ железно: список строк, без шаблонов и конвертеров
        public ObservableCollection<string> AuthorNames { get; } = new();

        [ObservableProperty] private string? _selectedAuthorName;

        public AddFilmViewModel(IFilmRepository repo)
        {
            _repo = repo;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorNames.Clear();
            AuthorNames.Add("Не выбран");

            var names = _repo.GetAllAuthors()
                .Select(a => a?.Name)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct()
                .OrderBy(n => n)
                .ToList();

            foreach (var n in names)
                AuthorNames.Add(n!);

            SelectedAuthorName = "Не выбран";
        }

        [RelayCommand]
        private void Back()
        {
            OnRequestClose?.Invoke();
        }

        [RelayCommand]
        private void Save()
        {
            // Минимальная защита
            if (string.IsNullOrWhiteSpace(Title))
                return;

            var film = new Film
            {
                Title = Title.Trim(),
                Description = Description?.Trim() ?? "",
                Genre = Genre?.Trim() ?? "",
                ReleaseDate = ReleaseDate ?? DateTime.Now,

                // Если у Film нет поля Authors/Author — НЕ ТРОГАЕМ.
                // Автор в UI просто выбран, но в модель не пишем.
            };

            _repo.AddFilm(film);

            OnRequestClose?.Invoke();
        }
    }
}
