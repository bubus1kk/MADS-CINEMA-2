using System;

namespace CinemaProjectt.Models;

public class Film
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; } = DateTime.Now;
    public string Description { get; set; } = string.Empty;

    public Author? Authors { get; set; }
    public string Genre { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public DateTime? LastViewed { get; set; }

    public string ImagePath { get; set; } = "/Assets/placeholder.jpg";

    //public void MarkAsViewed()
    //{
    //    LastViewed = DateTime.Now;
    //}

    public void ToggleFavorite()
    {
        IsFavorite = !IsFavorite;
    }
}