using CinemaProjectt.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CinemaProjectt.Repositories;

public class InMemoryFilmRepository : IFilmRepository
{
    private List<Film> _films = new();
    private List<Author> _authors = new(); // Вынесем авторов в список уровня класса
    private int _nextId = 1;

    public InMemoryFilmRepository()
    {
        SeedInitialData();
    }

    private void SeedInitialData()
    {
        // 1. Создаем авторов с правильными путями (avares://CinemaProjectt...)
        var nolan = new Author
        {
            Name = "Кристофер Нолан",
            Biography = "Британский кинорежиссер, сценарист и продюсер",
            BirthDate = new DateTime(1970, 7, 30),
            Genres = new List<string> { "Боевик", "Научная фантастика", "Триллер" },
            Career = "Режиссер, сценарист, продюсер",
            ImagePath = "avares://CinemaProjectt/Assets/Authors/nolan.jpg" // Исправлен путь
        };
        var tarantino = new Author
        {
            Name = "Квентин Тарантино",
            Biography = "Американский кинорежиссер, сценарист, актер и продюсер",
            BirthDate = new DateTime(1963, 3, 27),
            Genres = new List<string> { "Криминал", "Драма", "Триллер" },
            Career = "Режиссер, сценарист, актер",
            ImagePath = "avares://CinemaProjectt/Assets/Authors/tarantino.jpg" // Исправлен путь
        };
        var spielberg = new Author
        {
            Name = "Стивен Спилберг",
            Biography = "Американский кинорежиссер, сценарист и продюсер",
            BirthDate = new DateTime(1946, 12, 18),
            Genres = new List<string> { "Приключения", "Фантастика", "Драма" },
            Career = "Режиссер, сценарист, продюсер",
            ImagePath = "avares://CinemaProjectt/Assets/Authors/spielberg.jpg" // Исправлен путь
        };
        var cameron = new Author
        {
            Name = "Джеймс Кэмерон",
            Biography = "Канадско-американский кинорежиссер, сценарист и продюсер",
            BirthDate = new DateTime(1954, 8, 16),
            Genres = new List<string> { "Фантастика", "Экшен", "Приключения" },
            Career = "Режиссер, сценарист, продюсер",
            ImagePath = "avares://CinemaProjectt/Assets/Authors/kameron.jpg" // Исправлен путь
        };

        // Сохраняем их в общий список, чтобы метод GetAllAuthors мог их вернуть
        _authors = new List<Author> { nolan, tarantino, spielberg, cameron };

        // 2. Добавляем фильмы с правильными путями
        _films = new List<Film>
        {
            new Film
            {
                Id = _nextId++,
                Title = "Начало",
                ReleaseDate = new DateTime(2010, 7, 16),
                Description = "Профессиональные воры, ворующие секреты из подсознания людей.",
                Authors = nolan,
                Genre = "Научная фантастика, Боевик, Триллер",
                IsFavorite = false,
                LastViewed = null,
                ImagePath = "avares://CinemaProjectt/Assets/Images/nachalo.jpg" // Исправлен путь
            },
            new Film
            {
                Id = _nextId++,
                Title = "Интерстеллар",
                ReleaseDate = new DateTime(2014, 11, 5),
                Description = "Космическая эпопея о путешествии через черную дыру.",
                Authors = nolan,
                Genre = "Научная фантастика, Драма, Приключения",
                IsFavorite = false,
                LastViewed = null,
                ImagePath = "avares://CinemaProjectt/Assets/Images/interstellar.jpg" // Исправлен путь
            },
            new Film
            {
                Id = _nextId++,
                Title = "Темный рыцарь",
                ReleaseDate = new DateTime(2008, 7, 18),
                Description = "Бэтмен против Джокера в Готэме.",
                Authors = nolan,
                Genre = "Боевик, Триллер, Драма",
                IsFavorite = false,
                LastViewed = null,
                ImagePath = "avares://CinemaProjectt/Assets/Images/dark_knight.jpg" // Исправлен путь
            },
            new Film
            {
                Id = _nextId++,
                Title = "Аватар",
                ReleaseDate = new DateTime(2009, 12, 18),
                Description = "История о человеке на планете Пандора.",
                Authors = cameron,
                Genre = "Научная фантастика, Приключения, Экшен",
                IsFavorite = false,
                LastViewed = null,
                ImagePath = "avares://CinemaProjectt/Assets/Images/avatar.jpg" // Исправлен путь
            },
            new Film
            {
                Id = _nextId++,
                Title = "Индиана Джонс и Королевство хрустального черепа",
                ReleaseDate = new DateTime(2008, 5, 22),
                Description = "Приключения археолога Индианы Джонса.",
                Authors = spielberg,
                Genre = "Приключения, Фантастика, Экшен",
                IsFavorite = false,
                LastViewed = null,
                ImagePath = "avares://CinemaProjectt/Assets/Images/indiana.jpg" // Исправлен путь
            }
        };
    }

    public List<Film> GetAllFilms()
    {
        return _films.ToList();
    }

    // Реализация нового метода
    public List<Author> GetAllAuthors()
    {
        return _authors.ToList();
    }

    public Film? GetFilmById(int id)
    {
        return _films.FirstOrDefault(f => f.Id == id);
    }

    public void AddFilm(Film film)
    {
        film.Id = _nextId++;
        _films.Add(film);
    }

    public void UpdateFilm(Film film)
    {
        var existingFilm = GetFilmById(film.Id);
        if (existingFilm != null)
        {
            existingFilm.Title = film.Title;
            existingFilm.ReleaseDate = film.ReleaseDate;
            existingFilm.Description = film.Description;
            existingFilm.Authors = film.Authors;
            existingFilm.Genre = film.Genre;
            existingFilm.IsFavorite = film.IsFavorite;
            existingFilm.LastViewed = film.LastViewed;
            existingFilm.ImagePath = film.ImagePath;
        }
    }
    public void DeleteFilm(int id)
    {
        var film = GetFilmById(id);
        if (film != null)
        {
            _films.Remove(film);
        }
    }

    public List<Film> GetFilmsByDate(DateTime date)
    {
        return _films
            .Where(f => f.ReleaseDate.Date == date.Date)
            .ToList();
    }
    public void AddAuthor(Author author)
    {
        _authors.Add(author);
    }

    public void UpdateAuthor(Author author)
    {
        var existing = _authors.FirstOrDefault(a => a.Name == author.Name);
        if (existing != null)
        {
            existing.Name = author.Name;
            existing.Biography = author.Biography;
            existing.BirthDate = author.BirthDate;
            existing.Genres = author.Genres;
            existing.Career = author.Career;
            existing.ImagePath = author.ImagePath;
        }
    }

}