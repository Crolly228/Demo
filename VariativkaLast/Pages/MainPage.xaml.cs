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
using VariableLibrary.Services;
using VariableLibrary.Models;

namespace VariativkaLast.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            CBGenre.ItemsSource = DBService.Instance.GetModelData<BookGenre>().ToList();
            CBAuthor.ItemsSource = DBService.Instance.GetModelData<Author>().ToList();
            Refresh();
        }
        
        private void Refresh()
        {
            var search = TBSearch.Text.ToLower();
            var filtred = DBService.Instance.GetModelData<Book>().ToList();
            var selectedGenre = CBGenre.SelectedItem as BookGenre;
            var selectedAuthor = CBAuthor.SelectedItem as Author;
            if (string.IsNullOrEmpty(search) == false)
                filtred = filtred.Where(x => x.Title.ToLower().Contains(search) && x.Description.ToLower().Contains(search)).ToList();
            if (selectedGenre != null)
                filtred = filtred.Where(x => x.GenreId == selectedGenre.Id).ToList();
            if (selectedAuthor != null)
                filtred = filtred.Where(x => x.AuthorId == selectedAuthor.Id).ToList();
            LVBooks.ItemsSource = filtred.ToList();
        }

        private void TBSearch_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void CBGenre_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void CBAuthor_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void LVBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedBook = LVBooks.SelectedItem as Book;
            if(selectedBook != null)
            {
                NavigationService.Navigate(new BookPage(selectedBook));
            }
        }
    }
}
