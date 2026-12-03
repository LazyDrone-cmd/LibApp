using LibApp.Data;
using LibApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibApp;

public class Form1 : Form
{
    private readonly ListBox lstGenres = new();
    private readonly ListBox lstAuthors = new();
    private readonly ListBox lstBooks = new();

    private TextBox txtGenreName = new();
    private TextBox txtFirstName = new();
    private TextBox txtLastName = new();
    private TextBox txtBirthYear = new();
    private TextBox txtTitle = new();
    private TextBox txtPublishYear = new();
    private TextBox txtPages = new();
    private TextBox txtISBN = new();

    private readonly ComboBox cmbAuthor = new();
    private readonly ComboBox cmbGenre = new();
    private readonly CheckBox chkAvailable = new() { Text = "Available", Checked = true, AutoSize = true };

    public Form1()
    {
        Text = "LibApp - Book Catalog";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(850, 650);
        Size = new Size(1050, 760);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildGenresTab());
        tabs.TabPages.Add(BuildAuthorsTab());
        tabs.TabPages.Add(BuildBooksTab());
        Controls.Add(tabs);

        Shown += (_, _) => RefreshAll();
    }

    private static FlowLayoutPanel NewPanel() => new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(18)
    };

    private static Label Heading(string text) => new()
    {
        Text = text,
        Font = new Font("Segoe UI", 16, FontStyle.Bold),
        AutoSize = true,
        Margin = new Padding(3, 3, 3, 12)
    };

    private static TextBox AddTextField(FlowLayoutPanel panel, string label)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        var box = new TextBox { Width = 360 };
        panel.Controls.Add(box);
        return box;
    }

    private static Button AddButton(FlowLayoutPanel panel, string caption, Action action)
    {
        var button = new Button { Text = caption, Width = 160, Height = 34, Margin = new Padding(3, 10, 3, 10) };
        button.Click += (_, _) => action();
        panel.Controls.Add(button);
        return button;
    }

    private static void ConfigureList(ListBox list)
    {
        list.Width = 900;
        list.Height = 250;
        list.HorizontalScrollbar = true;
        list.IntegralHeight = false;
    }

    private TabPage BuildGenresTab()
    {
        var page = new TabPage("Genres");
        var panel = NewPanel();
        panel.Controls.Add(Heading("Genres"));
        txtGenreName = AddTextField(panel, "Genre name:");
        AddButton(panel, "Add genre", AddGenre);
        AddButton(panel, "Delete selected", DeleteGenre);
        ConfigureList(lstGenres);
        panel.Controls.Add(lstGenres);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage BuildAuthorsTab()
    {
        var page = new TabPage("Authors");
        var panel = NewPanel();
        panel.Controls.Add(Heading("Authors"));
        txtFirstName = AddTextField(panel, "First name:");
        txtLastName = AddTextField(panel, "Last name:");
        txtBirthYear = AddTextField(panel, "Birth year:");
        AddButton(panel, "Add author", AddAuthor);
        AddButton(panel, "Delete selected", DeleteAuthor);
        ConfigureList(lstAuthors);
        panel.Controls.Add(lstAuthors);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage BuildBooksTab()
    {
        var page = new TabPage("Books");
        var panel = NewPanel();
        panel.Controls.Add(Heading("Books"));
        txtTitle = AddTextField(panel, "Title:");
        txtPublishYear = AddTextField(panel, "Publication year:");
        txtPages = AddTextField(panel, "Pages:");
        txtISBN = AddTextField(panel, "ISBN:");

        panel.Controls.Add(new Label { Text = "Author:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        cmbAuthor.Width = 360;
        cmbAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
        panel.Controls.Add(cmbAuthor);

        panel.Controls.Add(new Label { Text = "Genre:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        cmbGenre.Width = 360;
        cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
        panel.Controls.Add(cmbGenre);

        panel.Controls.Add(chkAvailable);
        AddButton(panel, "Add book", AddBook);
        AddButton(panel, "Delete selected", DeleteBook);
        ConfigureList(lstBooks);
        panel.Controls.Add(lstBooks);
        page.Controls.Add(panel);
        return page;
    }

    private void RefreshAll()
    {
        try
        {
            using var db = new ApplicationDbContext();

            var genres = db.Genres.AsNoTracking().OrderBy(g => g.Name).ToList();
            var authors = db.Authors.AsNoTracking().OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToList();
            var books = db.Books.AsNoTracking()
                .Include(b => b.Author).Include(b => b.Genre)
                .OrderBy(b => b.Title).ToList();

            lstGenres.DataSource = null;
            lstGenres.DisplayMember = nameof(Genre.Name);
            lstGenres.DataSource = genres;

            lstAuthors.DataSource = null;
            lstAuthors.DisplayMember = nameof(Author.FullName);
            lstAuthors.DataSource = authors;

            lstBooks.DataSource = null;
            lstBooks.DisplayMember = nameof(Book.DisplayInfo);
            lstBooks.DataSource = books;

            cmbAuthor.DataSource = null;
            cmbAuthor.DisplayMember = nameof(Author.FullName);
            cmbAuthor.ValueMember = nameof(Author.Id);
            cmbAuthor.DataSource = authors;

            cmbGenre.DataSource = null;
            cmbGenre.DisplayMember = nameof(Genre.Name);
            cmbGenre.ValueMember = nameof(Genre.Id);
            cmbGenre.DataSource = genres;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load data from MySQL.\nCheck the connection string and make sure MySQL Server is running.\n\nDetails: " + ex.Message,
                "Database connection error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void AddGenre()
    {
        var name = txtGenreName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            Warn("Enter a genre name.");
            return;
        }
        if (name.Length > 100)
        {
            Warn("Genre name cannot exceed 100 characters.");
            return;
        }

        try
        {
            using var db = new ApplicationDbContext();
            if (db.Genres.Any(g => g.Name.ToLower() == name.ToLower()))
            {
                Warn("This genre already exists.");
                return;
            }

            db.Genres.Add(new Genre { Name = name });
            db.SaveChanges();
            txtGenreName.Clear();
            RefreshAll();
            Info("Genre added.");
        }
        catch (DbUpdateException)
        {
            Warn("Could not save the genre. Check whether it already exists.");
        }
    }

    private void DeleteGenre()
    {
        if (lstGenres.SelectedItem is not Genre selected)
        {
            Warn("Select a genre first.");
            return;
        }

        try
        {
            using var db = new ApplicationDbContext();
            var item = db.Genres.Find(selected.Id);
            if (item == null) return;
            db.Genres.Remove(item);
            db.SaveChanges();
            RefreshAll();
        }
        catch (DbUpdateException)
        {
            Warn("This genre cannot be deleted because one or more books use it.");
        }
    }

    private void AddAuthor()
    {
        var first = txtFirstName.Text.Trim();
        var last = txtLastName.Text.Trim();

        if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last) ||
            !int.TryParse(txtBirthYear.Text, out int birthYear))
        {
            Warn("Enter first name, last name and a valid birth year.");
            return;
        }
        if (first.Length > 100 || last.Length > 100 ||
            birthYear < 1000 || birthYear > DateTime.Now.Year)
        {
            Warn("Check the names and birth year. Names must be at most 100 characters.");
            return;
        }

        try
        {
            using var db = new ApplicationDbContext();
            db.Authors.Add(new Author { FirstName = first, LastName = last, BirthYear = birthYear });
            db.SaveChanges();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtBirthYear.Clear();
            RefreshAll();
            Info("Author added.");
        }
        catch (DbUpdateException)
        {
            Warn("Could not save the author.");
        }
    }

    private void DeleteAuthor()
    {
        if (lstAuthors.SelectedItem is not Author selected)
        {
            Warn("Select an author first.");
            return;
        }

        try
        {
            using var db = new ApplicationDbContext();
            var item = db.Authors.Find(selected.Id);
            if (item == null) return;
            db.Authors.Remove(item);
            db.SaveChanges();
            RefreshAll();
        }
        catch (DbUpdateException)
        {
            Warn("This author cannot be deleted because one or more books belong to them.");
        }
    }

    private void AddBook()
    {
        var title = txtTitle.Text.Trim();
        var isbn = txtISBN.Text.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(isbn) ||
            !int.TryParse(txtPublishYear.Text, out int year) ||
            !int.TryParse(txtPages.Text, out int pages) ||
            cmbAuthor.SelectedItem is not Author author ||
            cmbGenre.SelectedItem is not Genre genre)
        {
            Warn("Fill in all book fields and select an author and genre.");
            return;
        }

        if (title.Length > 250 || isbn.Length > 20 ||
            year < 1000 || year > DateTime.Now.Year || pages <= 0)
        {
            Warn("Check the title, ISBN, publication year and page count.");
            return;
        }

        try
        {
            using var db = new ApplicationDbContext();
            if (db.Books.Any(b => b.ISBN == isbn))
            {
                Warn("A book with this ISBN already exists.");
                return;
            }

            db.Books.Add(new Book
            {
                Title = title,
                ISBN = isbn,
                PublishYear = year,
                Pages = pages,
                IsAvailable = chkAvailable.Checked,
                AuthorId = author.Id,
                GenreId = genre.Id
            });
            db.SaveChanges();

            txtTitle.Clear();
            txtPublishYear.Clear();
            txtPages.Clear();
            txtISBN.Clear();
            chkAvailable.Checked = true;
            RefreshAll();
            Info("Book added.");
        }
        catch (DbUpdateException)
        {
            Warn("Could not save the book. Check the ISBN and selected records.");
        }
    }

    private void DeleteBook()
    {
        if (lstBooks.SelectedItem is not Book selected)
        {
            Warn("Select a book first.");
            return;
        }

        try
        {
            using var db = new ApplicationDbContext();
            var item = db.Books.Find(selected.Id);
            if (item == null) return;
            db.Books.Remove(item);
            db.SaveChanges();
            RefreshAll();
        }
        catch (DbUpdateException)
        {
            Warn("Could not delete the selected book.");
        }
    }

    private static void Warn(string message) =>
        MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void Info(string message) =>
        MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
