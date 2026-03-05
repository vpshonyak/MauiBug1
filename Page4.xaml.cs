namespace MauiBug1;

public partial class Page4 : ContentPage
{
	public Page4()
	{
		InitializeComponent();
	}
    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(Page41)}");
    }
}