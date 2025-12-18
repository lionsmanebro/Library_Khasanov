using LIbrary_Khasanov.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LIbrary_Khasanov.Pages
{
    /// <summary>
    /// Логика взаимодействия для BooksPage.xaml
    /// </summary>
    public partial class BooksPage : Page
    {
        public BooksPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DTBooks.ItemsSource = App.db.Books.ToList();
        }

        private void AddBookBtn_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new AddEditBookWindow();
            if (wnd.ShowDialog() == true)
                LoadData();
        }

        private void EditBookBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DTBooks.SelectedItem is Books selectedBook)
            {
                var wind = new AddEditBookWindow(selectedBook);
                if (wind.ShowDialog() == true)
                    LoadData();
            }
            else
            {
                MessageBox.Show("Выберите книгу пабрацки");
            }
        }

        private void DeleteBookBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DTBooks.SelectedItem is Books selectedBook)
            {
                if (MessageBox.Show("Удалить книгу, вацок?", "Подтверждаю, вацок",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    App.db.Books.Remove(selectedBook);
                    App.db.SaveChanges();
                    LoadData();
                }
            }
        }

        //не работает
        private void TBSearchTitle_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadData();
        }

        //не работает
        private void TBSearchAuthor_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadData();
        }

        //не работает
        private void TBSearchGenre_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadData();
        }
    }
}
