using RSVP_App.Models;
using RSVP_App.Services.API;

namespace RSVP_App;

public partial class CreateAccountPage : ContentPage
{
	private readonly AuthApiClient _authApi;
    public CreateAccountPage()
	{
		InitializeComponent();
		_authApi = App.AuthApi; //using the global instance
	}

	//In case of need for manual injection
	public CreateAccountPage(AuthApiClient authApi) : this()
	{
		_authApi = authApi;
	}

	private async void OnCreateAccountClicked(object sender, EventArgs e)
	{
		string name = nameEntry.Text;
		string password = passwordEntry.Text;
		string email = emailEntry.Text;
		string phone = phoneEntry.Text;
		string confirmPassword = confirmEntry.Text;

		if (string.IsNullOrWhiteSpace(name) ||
			string.IsNullOrWhiteSpace(password) ||
			string.IsNullOrWhiteSpace(email) ||
			string.IsNullOrWhiteSpace(password))
		{
			await DisplayAlert("Error", "Please fill in all fields.", "OK");
			return;
		}

		var result = await _authApi.RegisterAsync(name, email, phone, password);

		if(!result.ok)
		{
			await DisplayAlert("Registration Failed", result.message, "OK");
			return;
        }

		await DisplayAlert("Success", "Your account has been created. Please log in.", "OK");
		await Shell.Current.GoToAsync("..");

    }

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}