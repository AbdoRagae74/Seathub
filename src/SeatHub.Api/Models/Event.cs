namespace SeatHub.Api.Models
{
    public class Event
    {
        public Guid Id { get; set; }

        //Used Required to force caller initialize prop user to add these values 
        public required string Name { get; set; }
        public required string Venue { get; set; }
        public required string City { get; set; }
        public DateTimeOffset StartsAt { get; set; }
        public int Capacity { get; set; }
       
        public EventStatus Status { get; set; }
    }
}
