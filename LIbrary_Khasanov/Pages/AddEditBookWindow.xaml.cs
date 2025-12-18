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
using System.Windows.Shapes;

namespace LIbrary_Khasanov.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditBookWindow.xaml
    /// </summary>
    public partial class AddEditBookWindow : Window
    {
        private Books _book;

        public AddEditBookWindow()
        {
            InitializeComponent();
            LoadAuthors();
        }

        public AddEditBookWindow(Books book) : this()
        {
            _book = book;

            TBTitle.Text = book.Title;
            TBYear.Text = book.PublishYear.ToString();
            TBGenre.Text = book.Genre;
            CBStatus.Text = book.Status;

        }

        private void LoadAuthors()
        {
            LBAuthors.ItemsSource = App.db.Authors.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_book == null)
            {
                _book = new Books();
                App.db.Books.Add(_book);
            }

            _book.Title = TBTitle.Text;
            _book.PublishYear = int.Parse(TBYear.Text);
            _book.Genre = TBGenre.Text;
            _book.Status = CBStatus.Text;
            App.db.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
