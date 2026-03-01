using RSVP_App.Models;
using RSVP_App.Services;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace RSVP_App;

public partial class AddEventPage : ContentPage
{
	private bool _defaultsApplied = false;

	public string TitleText { get; set; } = string.Empty;
	public string LocationText { get; set; } = string.Empty;
	public string DescriptionText { get; set; } = string.Empty;

	public string MaxGuestsText { get; set; } = "20"; // default max guests

	private DateTime _startDate = DateTime.Now;
	public DateTime StartDate
	{
		get => _startDate;
		set
		{
			_startDate = value;
			OnPropertyChanged(nameof(StartDate));
		}
    }
	
    public TimeSpan StartTime { get; set; }

	public DateTime EndDate { get; set; }
	public TimeSpan EndTime { get; set; }

	public DateTime RsvpDeadlineDateLocal { get; set; } 
	public TimeSpan RsvpDeadlineTimeLocal { get; set; } 

    public AddEventPage()
	{
		InitializeComponent();
		if (AppSession.isLoggedIn && !AppSession.isGuest)
		{
			HostName.Text = AppSession.Name;
		}
			BindingContext = this;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		//Only set default times on first load, not when returning from event details page after adjusting times there
		if (_defaultsApplied) return;
		_defaultsApplied = true;

        // default start time next day at 8am local time
        var startLocal = DateTime.Now.Date.AddDays(1).AddHours(8);

        //default RSVP deadline 1 hour before event start, can be adjusted later in event details page
		var deadlineLocal = DateTime.Now.Date.AddDays(1).AddHours(7);

        // default end time 2 hours later
		var endLocal = startLocal.AddHours(2);
        
		StartDate = startLocal.Date;
		StartTime = startLocal.TimeOfDay;

		EndDate = endLocal.Date;
		EndTime = endLocal.TimeOfDay;

		RsvpDeadlineDateLocal = deadlineLocal.Date;
		RsvpDeadlineTimeLocal = deadlineLocal.TimeOfDay;

		OnPropertyChanged(nameof(StartDate));
		OnPropertyChanged(nameof(StartTime));
		OnPropertyChanged(nameof(EndDate));
		OnPropertyChanged(nameof(EndTime));
		OnPropertyChanged(nameof(RsvpDeadlineDateLocal));
		OnPropertyChanged(nameof(RsvpDeadlineTimeLocal));

    }

    private async void OnCancelClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//events");
	}

	private static DateTime CombineDateAndTime(DateTime date, TimeSpan time)
	{
		return date.Date + time;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
	{
		//must be logged in to host an event
		if (!AppSession.isLoggedIn || AppSession.isGuest || AppSession.UserId <= 0)
		{
			await DisplayAlert("Access Denied", "You must be logged in to add an event.", "OK");
            return;
		}

		var title = (TitleText ?? "").Trim();
		var location = (LocationText ?? "").Trim();
		var description = (DescriptionText ?? "").Trim();

		if(string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(location) || string.IsNullOrWhiteSpace(description))
		{
			await DisplayAlert("Validation Error", "Please fill in all fields.", "OK");
			return;
        }

		//MaxGuests
		if(!int.TryParse((MaxGuestsText ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int maxGuests))
		{
			await DisplayAlert("Validation Error", "Max guests must be a valid integer.", "OK");
			return;
        }
		if(maxGuests <= 0)
		{
			await DisplayAlert("Validation Error", "Max guests must be greater than zero.", "OK");
			return;
        }

        //Build local DateTimes from date and time pickers
		var startLocal = CombineDateAndTime(StartDate, StartTime);
		var endLocal = CombineDateAndTime(EndDate, EndTime);
		var rsvpDeadlineLocal = CombineDateAndTime(RsvpDeadlineDateLocal, RsvpDeadlineTimeLocal);

        if (endLocal <= startLocal)
		{
			await DisplayAlert("Validation Error", "End time must be after start time.", "OK");
			return;
        }

		if(startLocal < DateTime.UtcNow.AddMinutes(-1))
		{
			await DisplayAlert("Validation Error", "Start time cannot be in the past.", "OK");
			return;
        }

		//Save
		try
		{
			await App.Db.InitAsync(); // ensure DB is initialized before adding event, in case user came here before going to events list page

            var newEvent = new EventItem
            {
                HostUserId = AppSession.UserId,	//AuthAPI user ID
                HostName = AppSession.Name ?? "", //store host name

                Title = title,
                Location = location,
                Description = description,
				MaxGuests = maxGuests,

                StartUtc = startLocal,
                EndUtc = endLocal,
				RsvpDeadlineDate = rsvpDeadlineLocal.Date,
            };

			await App.Db.AddEventAsync(newEvent);

			await DisplayAlert("Event Created", "Your event has been created successfully.", "OK");
			await Shell.Current.GoToAsync("..");
        }
		catch
		{
			await DisplayAlert("Error", "An error occurred while creating the event. Please try again.", "OK");
			return;
        }
	    
    }
}