using System;
using System.Collections.Generic;

namespace CinemaProject.Models;

public class Author
{

    public string Name { get; set; } = string.Empty;

    public string Biography { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public List<string> Genres { get; set; } = new List<string>();
    public string Career { get; set; } = string.Empty;
}