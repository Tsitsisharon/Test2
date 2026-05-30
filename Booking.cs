namespace CloudEventEase.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int VenueId { get; set; }

        public int EventId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }
        public DateTime BookingDate { get; set; }

        // Navigation
        public Venue? Venue { get; set; }
        public Event? Event { get; set; }
    }
}
