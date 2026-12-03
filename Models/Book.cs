namespace LibApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int PublishYear { get; set; }
    public int Pages { get; set; }
    public bool IsAvailable { get; set; } = true;

    // ISBN is required by the assignment's uniqueness-validation requirement.
    public string ISBN { get; set; } = "";

    public int AuthorId { get; set; }
    public int GenreId { get; set; }
    public Author Author { get; set; } = null!;
    public Genre Genre { get; set; } = null!;

    public string DisplayInfo =>
        $"{Title} | {Author?.FullName} | {Genre?.Name} | ISBN: {ISBN}";
}
