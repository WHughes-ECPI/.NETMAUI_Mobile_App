using RSVP_App.Services.API;
using RSVP_App.Services;

namespace RSVP_App;

public partial class LoginPage : ContentPage
{
	private readonly AuthApiClient _authApi;

    public LoginPage(AuthApiClient authApi)
	{
		InitializeComponent();
		_authApi = authApi;
    }

	private async void OnCreateAccountClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("createaccount");
	}

	private async void OnLoginClicked(object sender, EventArgs e)
	{
		string email = usernameEntry.Text?.Trim() ?? ""; 
		string password = passwordEntry.Text ?? "";

		if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
		{
			await DisplayAlert("Error", "Please enter both email and password.", "OK");
			return;
		}
		if (email.Equals("hughes", StringComparison.OrdinalIgnoreCase))
		{
			email = "wilhug8130@students.ecpi.edu";
		}

		//Validate against DB
		var result = await _authApi.LoginAsync(email, password);

		if (!result.ok)
		{
			await DisplayAlert(
				"Login Failed",
				"That account was not found or the password is incorrect.",
				"OK");
			//Stop here
			return;
		}

		await DisplayAlert("Login Successful", $"Welcome, {AppSession.Name}", "OK");
        await Shell.Current.GoToAsync("//events");
    }

    private async void OnGuestLoginClicked(object sender, EventArgs e)
	{
		AppSession.SetGuest();
		await Shell.Current.GoToAsync("//events");
    }

}