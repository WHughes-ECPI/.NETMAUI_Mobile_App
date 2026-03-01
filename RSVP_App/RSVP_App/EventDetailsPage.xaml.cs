using Microsoft.Extensions.Logging;
using RSVP_App.Models;
using RSVP_App.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace RSVP_App;

[QueryProperty(nameof(EventId), "EventId")]
public partial class EventDetailsPage : ContentPage
{
	private EventItem? _event;
    private int _eventId;
	public string WhenText { get; set; } = "When: Loading...";

    public string TitleText { get; set; } = "Loading....";
	public string StartUtc { get; set; } = "";
	public string Location { get; set; } = "";
	public string HostName { get; set; } = "";
    public string Description { get; set; } = "";
	public string MaxGuestsDisplay { get; set; } = "";
	public string GuestCountDisplay { get; set; } = "";
	public bool CanRsvp { get; set; } = false;

	public ObservableCollection<RsvpItem> Attendees { get; set; } = new();

    public string EventId
	{
		set
		{
			if (int.TryParse(value, out var id))
			{
				_eventId = id;
				_ = LoadFromDbAsync(_eventId);
			}
        }
	}

    public EventDetailsPage()
	{
		InitializeComponent();
		BindingContext = this;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await LoadFromDbAsync(_eventId);
		
    }

    private async Task LoadFromDbAsync(int eventId)
	{	
        try
		{
			await App.Db.InitAsync();

			EventItem? ev = await App.Db.GetEventByIdAsync(eventId);
            _event = await App.Db.GetEventByIdAsync(eventId);
            if (ev == null)
			{
				TitleText="Event not found";
				Description="No event found with the specified ID.";
				RefreshAll();
				return;
            }

			TitleText = ev.Title;
			Location = $"{ev.Location}";
			Description = ev.Description;

            //Guest Limit Display Logic: Show "Max Guests: 20" if MaxGuests is 0 or negative, otherwise show the actual MaxGuests value
            MaxGuestsDisplay = $"{(ev.MaxGuests > 0 ? ev.MaxGuests.ToString() : "20")}";

			//Guests Accepted
			GuestCountDisplay = ev.MaxGuests > 0 ? $"{ev.AcceptCount} / {ev.MaxGuests}" : ev.AcceptCount.ToString();

            //Formatting Time
            DateTime? start = ev.StartUtc.ToLocalTime();
			DateTime? end = ev.EndUtc.ToLocalTime();
			WhenText = (start.HasValue && end.HasValue) ? $"{start.Value:ddd, MMM d yyyy h:mm tt} - {end.Value:h:mm tt}" : "Time Unavailable";

			//Disable RSVP button if Max Guest limit is reached
			CanRsvp = ev.MaxGuests == 0 || ev.AcceptCount < ev.MaxGuests;

			var accepted = await App.Db.GetRsvpsForEventAsync(ev.EventId);

			Attendees.Clear();
			foreach (var r in accepted)
				Attendees.Add(r);

            OnPropertyChanged(nameof(WhenText));
			HostName = $"{ev.HostName}";
            RefreshAll();
        }
		catch (Exception ex)
		{
			TitleText = "Error loading event";
			Description = $"An error occurred while loading the event details: {ex.Message}";
			RefreshAll();
        }
    }

    private void RefreshAll()
	{
		OnPropertyChanged(nameof(WhenText));
        OnPropertyChanged(nameof(TitleText));
		OnPropertyChanged(nameof(StartUtc));
		OnPropertyChanged(nameof(Location));
		OnPropertyChanged(nameof(HostName));
		OnPropertyChanged(nameof(Description));
		OnPropertyChanged(nameof(MaxGuestsDisplay));
		OnPropertyChanged(nameof(GuestCountDisplay));
		OnPropertyChanged(nameof(Attendees));
        OnPropertyChanged(nameof(CanRsvp));
        OnPropertyChanged(nameof(CanDeleteEvent));
    }
	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//events");
    }

	private async void OnRsvpClicked(object sender, EventArgs e)
	{

		await Shell.Current.GoToAsync($"rsvp?EventId={_eventId}");
    }

    public bool CanDeleteEvent => AppSession.isLoggedIn && !AppSession.isGuest && AppSession.UserId > 0 && _event != null && _event.HostUserId == AppSession.UserId;
	private async void OnDeleteEventClicked(object sender, EventArgs e)
	{

        if (_event == null)
            return;

        if (!AppSession.isLoggedIn || AppSession.isGuest || AppSession.UserId <= 0 || _event == null || _event.HostUserId != AppSession.UserId)
		{
			await DisplayAlert("Unauthorized", "You do not have permission to delete this event.", "OK");
			return;
        }

		//Catch in case delete button is displayed to non-host user
		bool isHost = _event.HostUserId == AppSession.UserId;
		if (!isHost)
		{
			await DisplayAlert("Unauthorized", "Only the host can delete this event.", "OK");
			return;
        }

		bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this event?", "Yes", "No");

		if (!confirm)
			return;

		await App.Db.DeleteEventAsync(_event.EventId);
		await DisplayAlert("Event Deleted", "The event has been deleted successfully.", "OK");

        //Return to event list after deletion
		await Shell.Current.GoToAsync("..");
    }
    private class EventDetailsModel
	{
		public int EventId { get; set; }
		public string Title { get; set; } = string.Empty;
		public string WhenWhere { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string HostName { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
    }

}