namespace MauiBug1;

public partial class Page5 : ContentPage
{
	public Page5()
	{
		InitializeComponent();
	}
    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(Page51)}");
    }
}