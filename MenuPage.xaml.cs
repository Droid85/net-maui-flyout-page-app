namespace lab7;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
		InitializeComponent();
	}

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await (Application.Current.MainPage as FlyoutPage).Detail.Navigation.PushAsync(new HomePage());
        (Application.Current.MainPage as FlyoutPage).IsPresented = false;
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await (Application.Current.MainPage as FlyoutPage).Detail.Navigation.PushAsync(new AboutPage());
        (Application.Current.MainPage as FlyoutPage).IsPresented = false;
    }

    private async void OnGalleryClicked(object sender, EventArgs e)
    {
        await (Application.Current.MainPage as FlyoutPage).Detail.Navigation.PushAsync(new GalleryPage());
        (Application.Current.MainPage as FlyoutPage).IsPresented = false;
    }
}