using CinemaProjectt.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CinemaProjectt.Repositories;

public class InMemoryFilmRepository : IFilmRepository
{
    private List<Film> _films = new();
    private int _nextId = 1;

    public InMemoryFilmRepository()
    {
        SeedInitialData();
    }

    private void SeedInitialData()
    {
        // Создаем тестовых авторов
        var nolan = new Author
        {
            Name = "Кристофер Нолан",
            Biography = "Британский кинорежиссер, сценарист и продюсер",
            BirthDate = new DateTime(1970, 7, 30),
            Genres = new List<string> { "Боевик", "Научная фантастика", "Триллер" },
            Career = "Режиссер, сценарист, продюсер",
            ImagePath = "/Assets/Authors/nolan.jpg"
        };

        var tarantino = new Author
        {
            Name = "Квентин Тарантино",
            Biography = "Американский кинорежиссер, сценарист, актер и продюсер",
            BirthDate = new DateTime(1963, 3, 27),
            Genres = new List<string> { "Криминал", "Драма", "Триллер" },
            Career = "Режиссер, сценарист, актер",
            ImagePath = "/Assets/Authors/tarantino.jpg"
        };

        var wachowski = new Author
        {
            Name = "Лана и Лилли Вачовски",
            Biography = "Американские кинематографистки, сестры-близнецы",
            BirthDate = new DateTime(1965, 6, 21),
            Genres = new List<string> { "Научная фантастика", "Боевик", "Экшен" },
            Career = "Режиссеры, сценаристы, продюсеры",
            ImagePath = "/Assets/Authors/placeholder.jpg"
        };

        var nolan2 = new Author
        {
            Name = "Кристофер Нолан",
            Biography = "Британский кинорежиссер, сценарист и продюсер",
            BirthDate = new DateTime(1970, 7, 30),
            Genres = new List<string> { "Боевик", "Научная фантастика", "Триллер" },
            Career = "Режиссер, сценарист, продюсер",
            ImagePath = "/Assets/Authors/nolan.jpg"
        };

        var jackson = new Author
        {
            Name = "Питер Джексон",
            Biography = "Новозеландский кинорежиссер, сценарист и продюсер",
            BirthDate = new DateTime(1961, 10, 31),
            Genres = new List<string> { "Фэнтези", "Приключения", "Драма" },
            Career = "Режиссер, сценарист, продюсер",
            ImagePath = "/Assets/Authors/placeholder.jpg"
        };

        // Добавляем фильмы в репозиторий
        _films = new List<Film>
            {
                new Film
                {
                    Id = _nextId++,
                    Title = "Начало",
                    ReleaseDate = new DateTime(2010, 7, 16),
                    Description = "Профессиональные воры, ворующие секреты из подсознания людей, получают опасное задание.",
                    Authors = nolan,
                    Genre = "Научная фантастика, Боевик, Триллер",
                    IsFavorite = false,
                    LastViewed = null,
                    ImagePath = "/Assets/Images/nachalo.jpg"
                },
                new Film
                {
                    Id = _nextId++,
                    Title = "Интерстеллар",
                    ReleaseDate = new DateTime(2014, 11, 5),
                    Description = "Космическая эпопея о путешествии через черную дыру в поисках нового дома для человечества.",
                    Authors = nolan2,
                    Genre = "Научная фантастика, Драма, Приключения",
                    IsFavorite = false,
                    LastViewed = null,
                    ImagePath = "/Assets/Images/interstellar.jpg"
                },
                new Film
                {
                    Id = _nextId++,
                    Title = "Матрица",
                    ReleaseDate = new DateTime(1999, 3, 31),
                    Description = "Будущее, где реальность - иллюзия, созданная машинами для порабощения человечества.",
                    Authors = wachowski,
                    Genre = "Научная фантастика, Боевик, Фэнтези",
                    IsFavorite = false,
                    LastViewed = null,
                    ImagePath = "/Assets/Images/matrix.jpg"
                },
                new Film
                {
                    Id = _nextId++,
                    Title = "Темный рыцарь",
                    ReleaseDate = new DateTime(2008, 7, 18),
                    Description = "Бэтмен против Джокера, гениального преступника, который сеет хаос и панику в Готэме.",
                    Authors = nolan,
                    Genre = "Боевик, Триллер, Драма",
                    IsFavorite = false,
                    LastViewed = null,
                    ImagePath = "/Assets/Images/dark_knight.jpg"
                },
                new Film
                {
                    Id = _nextId++,
                    Title = "Властелин колец: Братство Кольца",
                    ReleaseDate = new DateTime(2001, 12, 19),
                    Description = "Эпическая сага о кольце власти и путешествии Фродо Бэггинса к Роковой горе.",
                    Authors = jackson,
                    Genre = "Фэнтези, Приключения, Драма",
                    IsFavorite = false,
                    LastViewed = null,
                    ImagePath = "/Assets/Images/lorgs_of_the_ring.jpg"
                }
            };
    }

    public List<Film> GetAllFilms()
    {
        return _films.ToList(); // Возвращаем копию для предотвращения прямого изменения внутренней коллекции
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
            // Обновляем все свойства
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
}
