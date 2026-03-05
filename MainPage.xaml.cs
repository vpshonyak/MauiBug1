namespace MauiBug1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnContinueClicked(object? sender, EventArgs e)
        {
            this.IsVisible = false;
            await Shell.Current.GoToAsync($"///{nameof(Page5)}");
        }
    }
}
