using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    public string Category { get; set; }

    public NewsListPage(string category)
    {
        InitializeComponent();
        Category = category;
        Title = category;
        BindingContext = this;
        LoadNewsForCategory();
    }

    private async void LoadNewsForCategory()
    {
        var apiService = new ApiService();
        var newsResult = await apiService.GetNews(Category);
        CvNews.ItemsSource = newsResult.Articles;
    }

    private async void CvNews_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e
    )
    {
        if (e.CurrentSelection.FirstOrDefault() is Article selectedArticle)
        {
            await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
            CvNews.SelectedItem = null;
        }
    }
}