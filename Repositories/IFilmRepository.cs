using CinemaProjectt.Models;
using System;
using System.Collections.Generic;

namespace CinemaProjectt.Repositories;

public interface IFilmRepository
{
    List<Film> GetAllFilms();
    Film? GetFilmById(int id);
    void AddFilm(Film film);
    void UpdateFilm(Film film);
    void DeleteFilm(int id);
    List<Film> GetFilmsByDate(DateTime date);

    List<Author> GetAllAuthors();
    void AddAuthor(Author author);
    void UpdateAuthor(Author author);
}
