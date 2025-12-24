using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Library.Data;

namespace Library
{
    public partial class MainWindow : Window
    {
        private LibraryEntities1 db = new LibraryEntities1();
        private bool darkTheme = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadFilters();
            LoadBooks();
        }
        private void LoadBooks()
        {
            var books = db.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .Include(b => b.Statuses)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string text = SearchBox.Text.ToLower();
                books = books.Where(b =>
                    b.BookName.ToLower().Contains(text) ||
                    b.Authors.Surname.ToLower().Contains(text));
            }
            if (StatusFilterBox.SelectedItem is Statuses status)
            {
                books = books.Where(b => b.ReadingStatusID == status.StatusID);
            }

            BooksGrid.ItemsSource = books.ToList();
        }

        private void LoadFilters()
        {
            StatusFilterBox.ItemsSource = db.Statuses.ToList();
            StatusFilterBox.SelectedIndex = -1;
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            LoadBooks();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new EditBookWindow();
            if (win.ShowDialog() == true)
                LoadBooks();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Books book)
            {
                var win = new EditBookWindow(book);
                if (win.ShowDialog() == true)
                    LoadBooks();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Books book)
            {
                if (MessageBox.Show("Удалить книгу?", "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    db.Books.Remove(book);
                    db.SaveChanges();
                    LoadBooks();
                }
            }
        }

        private void Theme_Click(object sender, RoutedEventArgs e)
        {
            darkTheme = !darkTheme;

            var bg = (SolidColorBrush)Resources["BgBrush"];
            var fg = (SolidColorBrush)Resources["FgBrush"];

            if (darkTheme)
            {
                bg.Color = Colors.Pink;
                fg.Color = Colors.Green;
            }
            else
            {
                bg.Color = Colors.White;
                fg.Color = Colors.Green;
            }
        }
    }
}
