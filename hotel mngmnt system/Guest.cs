namespace HotelManagementSystem
{
    public class Guest
    {
        public int guestId;
        public string guestName;
        public double roomNumber;
        public DateTime checkInDate;
        public int totalNights;


        public Guest(int guestId, string guestName, double roomNumber, DateTime checkInDate, int totalNights)
        {
            this.guestId = guestId;
            this.guestName = guestName;
            this.roomNumber = roomNumber;
            this.checkInDate = checkInDate;
            this.totalNights = totalNights;
        }

        public void displayGuest()
        {
            Console.WriteLine($"guest Id: {guestId}" +
                $"guest Name: {guestName}" +
                $"room Number: {roomNumber}" +
                $"check In Date: {checkInDate}" +
                $"total Nights: {totalNights}");
        }


        public double calculateTotalCost(Room room)
        {
            double totalCost = room.pricePerNight * totalNights;
            return totalCost;
        }
    }
}