using Library.Data;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class EditBookWindow : Window
    {
        private LibraryEntities1 db = new LibraryEntities1();
        private Books book;

        public EditBookWindow()
        {
            InitializeComponent();
            LoadData();
            book = new Books();
        }

        public EditBookWindow(Books editBook) : this()
        {
            book = editBook;

            NameBox.Text = book.BookName;
            YearBox.Text = book.Year;

            AuthorBox.SelectedItem = db.Authors.First(a => a.AuthorID == book.BookAuthorID);
            GenreBox.SelectedItem = db.Genres.First(g => g.GenreID == book.Genre);
            StatusBox.SelectedItem = db.Statuses.First(s => s.StatusID == book.ReadingStatusID);
        }

        private void LoadData()
        {
            AuthorBox.ItemsSource = db.Authors.ToList();
            GenreBox.ItemsSource = db.Genres.ToList();
            StatusBox.ItemsSource = db.Statuses.ToList();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                ErrorText.Text = "Введите название книги";
                return;
            }

            if (!int.TryParse(YearBox.Text, out int year) || YearBox.Text.Length != 4)
            {
                ErrorText.Text = "Введите корректный год";
                return;
            }

            if (AuthorBox.SelectedItem == null ||
                GenreBox.SelectedItem == null ||
                StatusBox.SelectedItem == null)
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }

            book.BookName = NameBox.Text.Trim();
            book.Year = YearBox.Text;
            book.BookAuthorID = ((Authors)AuthorBox.SelectedItem).AuthorID;
            book.Genre = ((Genres)GenreBox.SelectedItem).GenreID;
            book.ReadingStatusID = ((Statuses)StatusBox.SelectedItem).StatusID;

            if (book.BookID == 0)
                db.Books.Add(book);

            db.SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
