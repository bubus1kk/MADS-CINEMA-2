using System;

namespace CinemaProject.Models;

public class Film
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; } = DateTime.Now;
    public string Description { get; set; } = string.Empty;

    //расскоментим, когда добавим соответствующие модели
    //public List<Actor> Actors { get; set; } = new();
    public string Genre { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public DateTime? LastViewed { get; set; }

    public void MarkAsViewed()
    {
        LastViewed = DateTime.Now;
    }

    public void ToggleFavorite()
    {
        IsFavorite = !IsFavorite;
    }
}