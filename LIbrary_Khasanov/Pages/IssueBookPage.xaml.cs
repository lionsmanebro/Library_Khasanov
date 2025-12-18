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
    /// Логика взаимодействия для IssueBookPage.xaml
    /// </summary>
    public partial class IssueBookPage : Page
    {
        public IssueBookPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            CBBooks.ItemsSource = App.db.Books.Where(b => b.Status == "В наличии").ToList();
            CBReaders.ItemsSource = App.db.Readers.ToList();
        }

        private void IssueBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CBBooks.SelectedItem == null || CBReaders.SelectedItem == null ||
                DPReturnDate.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            var book = CBBooks.SelectedItem as Books;
            var reader = CBReaders.SelectedItem as Readers;

            var issue = new BookIssues
            {
                Books = book,
                Readers = reader,
                IssueDate = DateTime.Now,
                ReturnDate = DPReturnDate.SelectedDate.Value
            };

            App.db.BookIssues.Add(issue);
            book.Status = "Выдана";

            App.db.SaveChanges();

            MessageBox.Show("Книга выдана");
            LoadData();
        }
    }
}
