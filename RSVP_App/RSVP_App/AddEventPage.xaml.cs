using RSVP_App.Models;
using RSVP_App.Services;
using System.Runtime.CompilerServices;

namespace RSVP_App;

public partial class AddEventPage : ContentPage
{
	public AddEventPage()
	{
		InitializeComponent();
		if (AppSession.isLoggedIn && !AppSession.isGuest)
		{
			HostName.Text = AppSession.Name;
		}
			BindingContext = this;
	}

	private async void OnCancelClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//events");
	}

	private async void OnSaveClicked(object sender, EventArgs e)
	{
		//must be logged in to host an event
		if (!AppSession.isLoggedIn || AppSession.isGuest || AppSession.UserId <= 0)
		{
			await DisplayAlert("Access Denied", "You must be logged in to add an event.", "OK");
            return;
		}

		var title = TitleText.Text?.Trim();
		var location = LocationText.Text?.Trim();
		var description = DescriptionText.Text?.Trim();

		if(string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(location) || string.IsNullOrWhiteSpace(description))
		{
			await DisplayAlert("Validation Error", "Please fill in all fields.", "OK");
			return;
        }

		var StartUtc = StartDate.Date.Add(StartTime.Time).ToUniversalTime();
		var EndUtc = EndDate.Date.Add(EndTime.Time).ToUniversalTime();

        if (EndUtc <= StartUtc)
		{
			await DisplayAlert("Validation Error", "End time must be after start time.", "OK");
			return;
        }

		if(StartUtc < DateTime.UtcNow.AddMinutes(-1))
		{
			await DisplayAlert("Validation Error", "Start time cannot be in the past.", "OK");
			return;
        }

		var newEvent = new EventItem
		{
			HostUserId = AppSession.UserId,
			HostName = AppSession.Name,

			Title = title,
			Location = location,
			Description = description,

			StartUtc = StartUtc,

			EndUtc = EndUtc,
		};

		await App.Db.AddEventAsync(newEvent);

		await DisplayAlert("Event Created", "Your event has been created successfully.", "OK");
		await Shell.Current.GoToAsync("..");

    }
}