namespace mcv_project2024.Module.DAL
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int PassengerID { get; set; }
        public int FlightId { get; set; }

        public Booking(int passengerId, int flightId)
        {
            PassengerID = passengerId;
            FlightId = flightId;
        }
        public Booking() { }
    }
}
