namespace CloudEventEase.Models
{
    public class Venue
    {
        public int VenueId { get; set; }

        public string VenueName { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public int Capacity { get; set; }

        // Stores the Blob URL after upload
        public string? ImageUrl { get; set; }

        // Navigation
        public ICollection<Booking>? Bookings { get; set; }

    }
}
