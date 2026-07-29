using HotelManagementSystem;
using System;
using System.Linq;

public class Program
{
    public static List<Room> rooms = new List<Room>();
    public static List<Guest> guests = new List<Guest>();

    private static void Main(string[] args)
    {


        Room room1 = new Room(1, "Single", 10);
        Room room2 = new Room(2, "Double", 15);
        Room room3 = new Room(3, "Suite", 22);
        Room room4 = new Room(4, "Suite", 12.5);
        Room room5 = new Room(101, "Double", 24.7);

        rooms.Add(room1);
        rooms.Add(room2);
        rooms.Add(room3);
        rooms.Add(room4);
        rooms.Add(room5);
        rooms.Add(new Room(201, "Single", 8));




        bool running = true;

        while (running)
        {
            Console.WriteLine("================================================");
            Console.WriteLine(" GRAND VISTA HOTEL — MANAGEMENT SYSTEM");
            Console.WriteLine("================================================");
            Console.WriteLine("1.  Add New Room");
            Console.WriteLine("2.  Register New Guest");
            Console.WriteLine("3.  Book a Room for a Guest");
            Console.WriteLine("4.  View All Rooms");
            Console.WriteLine("5.  View All Guests");
            Console.WriteLine("6.  Search & Filter Rooms");
            Console.WriteLine("7.  Guest & Booking Statistics");
            Console.WriteLine("8.  Update Room Price");
            Console.WriteLine("9.  Guest Lookup by Name");
            Console.WriteLine("10. Room Type Breakdown Report");
            Console.WriteLine("11. Check Out a Guest");
            Console.WriteLine("12. Remove Unavailable Rooms");
            Console.WriteLine("13. Extend Guest Stay");
            Console.WriteLine("14. Highest Revenue Booking");
            Console.WriteLine("15. Guest Pagination Viewer");
            Console.WriteLine("0.  Exit");
            Console.WriteLine("================================================");
            Console.Write("Enter your choice: ");
            string input = Console.ReadLine() ?? "";

            

            switch (input)
            {
                case "1":
                    AddNewRoom();
                    break;
                case "2":
                    RegisterNewGuest();
                    break;
                case "3":
                    BookRoomForGuest();
                    break;
                case "4":
                    ViewAllRooms();
                    break;
                case "5":
                    ViewAllGuests();
                    break;
                case "6":
                    SearchAndFilterRooms();
                    break;
                case "7":
                    GuestAndBookingStatistics();
                    break;
                case "8":
                    UpdateRoomPrice();
                    break;
                case "9":
                    GuestLookupByName();
                    break;
                case "10":
                    RoomTypeBreakdownReport();
                    break;
                case "11":
                    CheckOutGuest();
                    break;
                case "12":
                    RemoveUnavailableRooms();
                    break;
                case "13":
                    ExtendGuestStay();
                    break;
                case "14":
                    HighestRevenueBooking();
                    break;
                case "15":
                    GuestPaginationViewer();
                    break;
                case "Exit":
                    running = false;
                    Console.WriteLine("Exiting... Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.\n");
                    break;
            }
        }
    }

    // 1. Add New Room

    public static void AddNewRoom()
    {
        Console.Write("Enter room number: ");
        if (!int.TryParse(Console.ReadLine(), out int roomNumber) || roomNumber <= 0)
        {
            Console.WriteLine("Invalid room number. Must be a positive number.\n");
            return;
        }


        // LINQ duplicate check - no manual loop

        if (rooms.Any(r => r.roomNumber == roomNumber))
        {
            Console.WriteLine($"Error: A room with number {roomNumber} already exists.\n");
            return;
        }
        else
        {
            Console.Write("Enter room type (Single/Double/Suite): ");
            string roomType = Console.ReadLine() ?? "";

            Console.Write("Enter price per night: ");
            if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
            {
                Console.WriteLine("Invalid price. Must be a positive number.\n");
                return;
            }

            // Room is always available when first added
            rooms.Add(new Room(roomNumber, roomType, price));

            Console.WriteLine("\nRoom added successfully!");
            Console.WriteLine($"Room Number: {rooms[rooms.Count - 1].roomNumber}");
            Console.WriteLine($"Room Type:   {rooms[rooms.Count - 1].roomType}");
            Console.WriteLine($"Price/Night: {rooms[rooms.Count - 1].pricePerNight}");
            Console.WriteLine($"Available:   {rooms[rooms.Count - 1].isAvailable}");
            Console.WriteLine($"Total Rooms: {rooms.Count}\n");
        }
    }



    // 2. Register New Guest
    public static void RegisterNewGuest()
    {
        Console.Write("Enter guest name: ");
        string guestName = Console.ReadLine() ?? "";

        Console.Write("Enter check-in date (e.g. 2026-07-28): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime checkInDate))
        {
            Console.WriteLine("Invalid date format.\n");
            return;
        }

        Console.Write("Enter number of nights: ");
        if (!int.TryParse(Console.ReadLine(), out int totalNights) || totalNights <= 0)
        {
            Console.WriteLine("Invalid number of nights. Must be a positive integer.\n");
            return;
        }

        

        // Auto-generate guest ID from current list size
        int guestId = guests.Count + 1;

        // roomNumber is a double field with no string option, so 0 marks "not assigned"
        // Case 03 (booking) will overwrite this with the real room number
        
        Guest guest = new Guest(guestId, guestName, 0, checkInDate, totalNights);
        guests.Add(guest);

        Console.WriteLine("\nGuest registered successfully!");
        Console.WriteLine($"Guest ID:      G{guestId:D3}");
        Console.WriteLine($"Name:          {guest.guestName}");
        Console.WriteLine($"Check-in Date: {guest.checkInDate:d}");
        Console.WriteLine($"Nights:        {guest.totalNights}");
        Console.WriteLine($"Room:          Not Assigned\n");
    }

    // 3. Book a Room for a Guest

    public static void BookRoomForGuest()
    {
        Console.Write("Enter guest ID: ");
        if (!int.TryParse(Console.ReadLine(), out int guestId))
        {
            Console.WriteLine("Invalid guest ID.\n");
            return;
        }

        Console.Write("Enter room number: ");
        if (!int.TryParse(Console.ReadLine(), out int roomNumber))
        {
            Console.WriteLine("Invalid room number.\n");
            return;

        }
        Guest? guest = guests.FirstOrDefault(g => g.guestId == guestId);
        if (guest == null)
        {
            Console.WriteLine("Guest not found.\n");
            return;
        }

        Room? room = rooms.FirstOrDefault(r => r.roomNumber == roomNumber);
        if (room == null)
        {
            Console.WriteLine("Room not found.\n");
            return;
        }

        if (!room.isAvailable)
        {
            Console.WriteLine("Room is already booked.\n");
            return;
        }

        guest.roomNumber = room.roomNumber;
        room.isAvailable = false;

        double totalCost = CalculateTotalCost(room.pricePerNight, guest.totalNights);

        Console.WriteLine("\nBooking confirmed!");
        Console.WriteLine($"Guest Name:   {guest.guestName}");
        Console.WriteLine($"Room Number:  {room.roomNumber}");
        Console.WriteLine($"Room Type:    {room.roomType}");
        Console.WriteLine($"Price/Night:  {room.pricePerNight}");
        Console.WriteLine($"Total Nights: {guest.totalNights}");
        Console.WriteLine($"Total Cost:   {totalCost}\n");
    }

    public static double CalculateTotalCost(double pricePerNight, int totalNights)
    {
        return pricePerNight * totalNights;
    }

   

    // 4. View All Rooms
    public static void ViewAllRooms()
    {
        if (rooms.Count == 0)
        {
            Console.WriteLine("No rooms have been added yet.\n");
            return;
        }

        Console.WriteLine($"\nTotal Rooms: {rooms.Count()}");
        Console.WriteLine("-- Room Listing --");

        // OrderBy() for the sort - no manual loop-based sorting
        var sortedRooms = rooms.OrderBy(r => r.roomNumber);

        foreach (var r in sortedRooms)
        {
            string status = r.isAvailable ? "Available" : "Booked";
            Console.WriteLine($"Room {r.roomNumber} | {r.roomType} | {r.pricePerNight:C} | {status}");
        }
        Console.WriteLine();


    }
    

    // 5. View All Guests
    public static void ViewAllGuests()
    {
        if (guests.Count == 0)
        {
            Console.WriteLine("No guests have been registered yet.\n");
            return;
        }

        Console.WriteLine($"\nTotal Guests: {guests.Count()}");
        Console.WriteLine("-- Guest Directory --");

        // OrderBy() for the sort - no manual loop-based sorting

        var sortedGuests = guests.OrderBy(g => g.guestName);

        foreach (var g in sortedGuests)
        {
            string roomDisplay = g.roomNumber == 0 ? "Not Assigned" : g.roomNumber.ToString();
            Console.WriteLine($"G{g.guestId:D3} | {g.guestName} | Room: {roomDisplay} | Check-in: {g.checkInDate:d} | Nights: {g.totalNights}");
        }
        Console.WriteLine();

    }


    // 6. Search & Filter Rooms
    public static void SearchAndFilterRooms()
    {
        bool inSubMenu = true;

        while (inSubMenu)
        {
            Console.WriteLine("\n-- Search & Filter Rooms --");
            Console.WriteLine("1. Show all available rooms");
            Console.WriteLine("2. Filter by room type");
            Console.WriteLine("3. Filter by max price");
            Console.WriteLine("4. Room price statistics");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            string subChoice = Console.ReadLine() ?? "";

            switch (subChoice)
            {
                case "1":
                    ShowAvailableRooms();
                    break;
                case "2":
                    FilterByRoomType();
                    break;
                case "3":
                    FilterByMaxPrice();
                    break;
                case "4":
                    RoomPriceStatistics();
                    break;
                case "0":
                    inSubMenu = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.\n");
                    break;
            }
        }
    }

    // Option 1: available rooms, sorted by price ascending
    private static void ShowAvailableRooms()
    {
        var available = rooms.Where(r => r.isAvailable)
                              .OrderBy(r => r.pricePerNight)
                              .ToList();

        if (available.Count == 0)
        {
            Console.WriteLine("No rooms found for the selected criteria.\n");
            return;
        }

        Console.WriteLine($"\nAvailable Rooms: {available.Count()}");
        foreach (var r in available)
            Console.WriteLine($"Room {r.roomNumber} | {r.roomType} | {r.pricePerNight:F2}");
        Console.WriteLine();
    }

    // Option 2: filter by room type, regardless of availability
    private static void FilterByRoomType()
    {
        Console.Write("Enter room type: ");
        string type = Console.ReadLine() ?? "";

        var matches = rooms.Where(r => r.roomType.Equals(type, StringComparison.OrdinalIgnoreCase)).ToList();

        if (matches.Count == 0)
        {
            Console.WriteLine("No rooms found for the selected criteria.\n");
            return;
        }

        Console.WriteLine($"\nMatching Rooms: {matches.Count()}");
        foreach (var r in matches)
            Console.WriteLine($"Room {r.roomNumber} | {r.roomType} | {r.pricePerNight:F2} | {(r.isAvailable ? "Available" : "Booked")}");
        Console.WriteLine();
    }

    // Option 3: available rooms at or below a max price, sorted ascending
    private static void FilterByMaxPrice()
    {
        Console.Write("Enter maximum price: ");
        if (!double.TryParse(Console.ReadLine(), out double maxPrice))
        {
            Console.WriteLine("Invalid price.\n");
            return;
        }

        var matches = rooms.Where(r => r.isAvailable && r.pricePerNight <= maxPrice)
                            .OrderBy(r => r.pricePerNight)
                            .ToList();

        if (matches.Count == 0)
        {
            Console.WriteLine("No rooms found for the selected criteria.\n");
            return;
        }

        Console.WriteLine($"\nMatching Rooms: {matches.Count()}");
        foreach (var r in matches)
            Console.WriteLine($"Room {r.roomNumber} | {r.roomType} | {r.pricePerNight:F2}");
        Console.WriteLine();
    }

    // Option 4: LINQ aggregation stats
    private static void RoomPriceStatistics()
    {
        if (rooms.Count == 0)
        {
            Console.WriteLine("No rooms found for the selected criteria.\n");
            return;
        }

        int totalRooms = rooms.Count();
        int availableRooms = rooms.Count(r => r.isAvailable);
        double averagePrice = rooms.Average(r => r.pricePerNight);
        double cheapest = rooms.Min(r => r.pricePerNight);
        double mostExpensive = rooms.Max(r => r.pricePerNight);

        Console.WriteLine("\n-- Room Price Statistics --");
        Console.WriteLine($"Total Rooms:      {totalRooms}");
        Console.WriteLine($"Available Rooms:  {availableRooms}");
        Console.WriteLine($"Average Price:    {averagePrice:F2}");
        Console.WriteLine($"Cheapest Price:   {cheapest:F2}");
        Console.WriteLine($"Highest Price:    {mostExpensive:F2}\n");

    }

    // 7. Guest & Booking Statistics
    public static void GuestAndBookingStatistics()
    
    {
        // 1. Total guests, and guests with an active booking
        int totalGuests = guests.Count();
        int guestsWithRoom = guests.Where(g => g.roomNumber != 0).Count();

        // 2. Total rooms, and rooms currently booked
        int totalRooms = rooms.Count();
        int bookedRooms = rooms.Count(r => !r.isAvailable);

        Console.WriteLine("\n-- Guest & Booking Statistics --");
        Console.WriteLine($"Total Guests:        {totalGuests}");
        Console.WriteLine($"Guests with a Room:  {guestsWithRoom}");
        Console.WriteLine($"Total Rooms:         {totalRooms}");
        Console.WriteLine($"Booked Rooms:        {bookedRooms}");

        // Guests with an active booking (roomNumber assigned)
        var activeGuests = guests.Where(g => g.roomNumber != 0).ToList();

        if (!activeGuests.Any())
        {
            Console.WriteLine("No active bookings recorded.\n");
            return;
        }

        // 3. Average nights across guests with an active booking
        double avgNights = guests.Where(g => g.roomNumber != 0)
                                  .Average(g => g.totalNights);
        Console.WriteLine($"Average Nights (active bookings): {avgNights:F2}");

        // 4. Top 3 highest-spending guests, cost computed via CalculateTotalCost()
        var topSpenders = guests.Where(g => g.roomNumber != 0)
            .OrderByDescending(g => CalculateTotalCost(
                rooms.FirstOrDefault(r => r.roomNumber == g.roomNumber)?.pricePerNight ?? 0,
                g.totalNights))
            .Take(3)
            .ToList();

        Console.WriteLine("\n-- Top 3 Highest-Spending Guests --");
        foreach (var g in topSpenders)
        {
            double cost = CalculateTotalCost(
                rooms.FirstOrDefault(r => r.roomNumber == g.roomNumber)?.pricePerNight ?? 0,
                g.totalNights);
            Console.WriteLine($"{g.guestName} | Room {g.roomNumber} | OMR {cost:F2}");
        }

        // 5. Summary line per booked guest via Select
        var summaries = guests.Where(g => g.roomNumber != 0)
            .Select(g => $"{g.guestName} — Room {g.roomNumber} — {g.totalNights} nights — OMR " +
                $"{CalculateTotalCost(rooms.FirstOrDefault(r => r.roomNumber == g.roomNumber)?.pricePerNight ?? 0, g.totalNights):F2}");

        Console.WriteLine("\n-- Booking Summary --");
        foreach (var line in summaries)
            Console.WriteLine(line);
        Console.WriteLine();
    }

    // 8. Update Room Price
    public static void UpdateRoomPrice()
    {
        Console.Write("Enter room number: ");
        if (!int.TryParse(Console.ReadLine(), out int roomNumber))
        {
            Console.WriteLine("Invalid room number.\n");
            return;
        }

        // FirstOrDefault() for the lookup - no manual loop
        Room? room = rooms.FirstOrDefault(r => r.roomNumber == roomNumber);
        if (room == null)
        {
            Console.WriteLine("Room not found.\n");
            return;
        }

        Console.Write("Enter new price per night: ");
        if (!double.TryParse(Console.ReadLine(), out double newPrice) || newPrice <= 0)
        {
            Console.WriteLine("Invalid price. Must be a positive number. No change made.\n");
            return;
        }

        double oldPrice = room.pricePerNight;
        room.pricePerNight = newPrice;   // updated in place - rooms list reflects it automatically

        Console.WriteLine("\nPrice updated successfully!");
        Console.WriteLine($"Room Number: {room.roomNumber}");
        Console.WriteLine($"Old Price:   {oldPrice:F2}");
        Console.WriteLine($"New Price:   {room.pricePerNight:F2}\n");
    }
    // 9. Guest Lookup by Name
    public static void GuestLookupByName()
    {
        Console.Write("Enter name or partial name to search: ");
        string search = Console.ReadLine() ?? "";

        var matches = guests.Where(g => g.guestName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

        if (matches.Count == 0)
        {
            Console.WriteLine("No guests matched that search.\n");
            return;
        }

        Console.WriteLine($"\nMatches Found: {matches.Count()}");
        foreach (var g in matches)
        {
            string roomDisplay = g.roomNumber == 0 ? "Not Assigned" : g.roomNumber.ToString();
            Console.WriteLine($"G{g.guestId:D3} | {g.guestName} | Room: {roomDisplay}");
        }
        Console.WriteLine();
    }
    // 10. Room Type Breakdown Report
    public static void RoomTypeBreakdownReport()
    {
        string[] types = { "Single", "Double", "Suite" };

        Console.WriteLine("\n-- Room Type Breakdown --");
        foreach (var type in types)
        {
            int count = rooms.Count(r => r.roomType.Equals(type, StringComparison.OrdinalIgnoreCase));
            string avgDisplay = count == 0
                ? "N/A"
                : rooms.Where(r => r.roomType.Equals(type, StringComparison.OrdinalIgnoreCase))
                       .Average(r => r.pricePerNight).ToString("F2");
            Console.WriteLine($"{type}: {count} room(s), Avg Price: {avgDisplay}");
        }

        string overallDisplay = rooms.Count == 0 ? "N/A" : rooms.Average(r => r.pricePerNight).ToString("F2");
        Console.WriteLine($"Overall Average Price: {overallDisplay}\n");
    }
    // 11. Check Out a Guest
    public static void CheckOutGuest()
    {
        Console.Write("Enter guest ID to check out: ");
        if (!int.TryParse(Console.ReadLine(), out int guestId))
        {
            Console.WriteLine("Invalid guest ID.\n");
            return;
        }

        Guest? guest = guests.FirstOrDefault(g => g.guestId == guestId);
        if (guest == null)
        {
            Console.WriteLine("Guest not found.\n");
            return;
        }

        if (guest.roomNumber == 0)
        {
            Console.WriteLine("This guest has no active booking.\n");
            return;
        }

        Room? room = rooms.FirstOrDefault(r => r.roomNumber == guest.roomNumber);
        if (room == null)
        {
            Console.WriteLine("Linked room not found - data inconsistency.\n");
            return;
        }

        double totalCost = CalculateTotalCost(room.pricePerNight, guest.totalNights);

        Console.WriteLine("\n-- Final Bill --");
        Console.WriteLine($"Guest Name:    {guest.guestName}");
        Console.WriteLine($"Room Number:   {room.roomNumber}");
        Console.WriteLine($"Room Type:     {room.roomType}");
        Console.WriteLine($"Check-in Date: {guest.checkInDate:d}");
        Console.WriteLine($"Total Nights:  {guest.totalNights}");
        Console.WriteLine($"Price/Night:   {room.pricePerNight:F2}");
        Console.WriteLine($"Total Cost:    {totalCost:F2}");

        Console.Write("\nConfirm checkout? (Y/N): ");
        string confirm = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (confirm != "Y")
        {
            Console.WriteLine("Checkout cancelled. No changes made.\n");
            return;
        }

        // Free the room BEFORE removing the guest
        room.isAvailable = true;
        guests.Remove(guest);

        Console.WriteLine("\nCheckout complete!");
        Console.WriteLine($"Remaining Guests: {guests.Count}");
        Console.WriteLine($"Total Rooms:      {rooms.Count}");
        Console.WriteLine($"Room {room.roomNumber} now available: {rooms.Any(r => r.roomNumber == room.roomNumber && r.isAvailable)}\n");
    }

    // 12. Remove Unavailable Rooms
    public static void RemoveUnavailableRooms()
    {
        var removable = rooms.Where(r => !r.isAvailable && !guests.Any(g => g.roomNumber == r.roomNumber))
                              .OrderBy(r => r.roomNumber)
                              .ToList();

        if (removable.Count == 0)
        {
            Console.WriteLine("All unavailable rooms are currently occupied. No rooms can be decommissioned.\n");
            return;
        }

        Console.WriteLine($"\nRemovable Rooms: {removable.Count()}");
        foreach (var r in removable)
            Console.WriteLine($"Room {r.roomNumber} | {r.roomType} | {r.pricePerNight:F2}");

        Console.Write("\nConfirm removal? (Y/N): ");
        string confirm = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (confirm != "Y")
        {
            Console.WriteLine("No rooms removed.\n");
            return;
        }

        rooms.RemoveAll(r => !r.isAvailable && !guests.Any(g => g.roomNumber == r.roomNumber));

        Console.WriteLine($"\nTotal Rooms Remaining: {rooms.Count}");
        var remaining = rooms.Select(r => new { r.roomNumber, r.roomType });
        foreach (var r in remaining)
            Console.WriteLine($"Room {r.roomNumber} | {r.roomType}");
        Console.WriteLine();
    }

    // 13. Extend Guest Stay
    public static void ExtendGuestStay()
    {
        Console.Write("Enter guest ID: ");
        if (!int.TryParse(Console.ReadLine(), out int guestId))
        {
            Console.WriteLine("Invalid guest ID.\n");
            return;
        }

        Guest? guest = guests.FirstOrDefault(g => g.guestId == guestId);
        if (guest == null)
        {
            Console.WriteLine("Guest not found.\n");
            return;
        }

        if (guest.roomNumber == 0)
        {
            Console.WriteLine("This guest has no active booking to extend.\n");
            return;
        }

        Console.Write("Enter additional nights: ");
        if (!int.TryParse(Console.ReadLine(), out int extraNights) || extraNights <= 0)
        {
            Console.WriteLine("Invalid number of nights. No change made.\n");
            return;
        }

        guest.totalNights += extraNights;

        Room? room = rooms.FirstOrDefault(r => r.roomNumber == guest.roomNumber);
        double totalCost = CalculateTotalCost(room?.pricePerNight ?? 0, guest.totalNights);

        Console.WriteLine("\nStay extended successfully!");
        Console.WriteLine($"Guest Name:       {guest.guestName}");
        Console.WriteLine($"New Total Nights: {guest.totalNights}");
        Console.WriteLine($"New Total Cost:   {totalCost:F2}\n");
    }

    // 14. Highest Revenue Booking
    public static void HighestRevenueBooking()
    {
        var activeGuests = guests.Where(g => g.roomNumber != 0).ToList();

        if (!activeGuests.Any())
        {
            Console.WriteLine("No active bookings recorded.\n");
            return;
        }

        var topBooking = activeGuests
            .Select(g => new
            {
                g.guestName,
                g.roomNumber,
                TotalCost = CalculateTotalCost(rooms.FirstOrDefault(r => r.roomNumber == g.roomNumber)?.pricePerNight ?? 0, g.totalNights)
            })
            .OrderByDescending(x => x.TotalCost)
            .Take(1)
            .First();

        Console.WriteLine("\n-- Highest Revenue Booking --");
        Console.WriteLine($"Guest Name:  {topBooking.guestName}");
        Console.WriteLine($"Room Number: {topBooking.roomNumber}");
        Console.WriteLine($"Total Cost:  {topBooking.TotalCost:F2}\n");
    }

    // 15. Guest Pagination Viewer
    public static void GuestPaginationViewer()
    {
        Console.Write("Enter page number: ");
        if (!int.TryParse(Console.ReadLine(), out int pageNumber) || pageNumber <= 0)
        {
            Console.WriteLine("Invalid page number.\n");
            return;
        }

        int pageSize = 3;
        int totalPages = (int)Math.Ceiling(guests.Count / (double)pageSize);

        if (totalPages == 0 || pageNumber > totalPages)
        {
            Console.WriteLine("That page does not exist.\n");
            return;
        }

        var pageGuests = guests.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        Console.WriteLine($"\n-- Guests (Page {pageNumber}/{totalPages}) --");
        foreach (var g in pageGuests)
        {
            string roomDisplay = g.roomNumber == 0 ? "Not Assigned" : g.roomNumber.ToString();
            Console.WriteLine($"G{g.guestId:D3} | {g.guestName} | Room: {roomDisplay}");
        }
        Console.WriteLine();
    }
}