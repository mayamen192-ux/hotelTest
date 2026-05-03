using hotelTest;
using System.Security.Cryptography.X509Certificates;

namespace hotelTest
{
    public class Guest
    {
        private static int totalGuestsCreated = 0;
        private string nationalID;
        private string fullName;




        public string NationalID
        {
            get
            {
                return nationalID;
            }

        }
        public string FullName
        {
            get
            {
                return fullName;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    Console.WriteLine("Name cannot be empty.");
                else

                    fullName = value;

            }
        }
        public Guest(string name, string id)
        {
            FullName = name;
            nationalID = id;
            totalGuestsCreated++;

        }
        public static int GettotalGuestsCreated()
        {
            return totalGuestsCreated;

        }

        public void DisplayIfo()
        {
            Console.WriteLine("Guest:" + FullName);
            Console.WriteLine("National Id:" + nationalID);

        }
    }
    public class Room
    {
        private int roomNumber;
        private string roomType;
        private bool isBooked;



        public int RoomNumber
        {
            get
            {
                return roomNumber;
            }

        }
        public string RoomType
        {
            get
            {
                return roomType;
            }
        }
        public bool IsBooked
        {
            get
            {
                return isBooked;
            }
        }
        public Room(int number, string type)
        {
            roomNumber = number;
            roomType = type;
            isBooked = false;

        }
        public bool Book()
        {
            if (isBooked)
                return false;
            isBooked = true;
            return true;
        }
        public void CancelBooking()
        {
            isBooked = false;
        }
        public void DisplayInfo()
        {
            string status = isBooked ? "Booked" : "Avaiable";
            Console.WriteLine("Room: " + roomNumber + " | Type: " + roomType + " | Status: " + status);

        }
    }
    public class Booking
    {

        private static int nextBookingID = 1001;
        private int bookingID;
        private Guest guest;
        private Room room;


        public int BookingID
        {
            get
            {
                return bookingID;


            }
        }

        public Guest Guest
        {
            get
            {
                return guest;

            }
        }
        public Room Room
        {
            get
            {
                return room;

            }
        }
        public Booking(Guest guest, Room room)
        {
            bookingID = nextBookingID++;
            this.guest = guest;
            this.room = room;

        }
        public void DisplayInfo()
        {
            Console.WriteLine("Booking Id:" + bookingID + " |Guest:" + guest.FullName + 
                " |Room no" + room.RoomNumber + " |Type" + room.RoomType);
        }
    }
    public class Hotel
    {
        public string HotelName { get; private set; }

        private List<Guest> guests;
        private List<Room> rooms;
        private List<Booking> bookings;

        public Hotel(string name)
        {
            HotelName = name;
            guests = new List<Guest>();
            rooms = new List<Room>();
            bookings = new List<Booking>();

        }
        public void AddGuest(string name, string id)
        {
            Guest existing = guests.Find(g => g.NationalID == id);
            if (existing != null)
            {
                Console.WriteLine($"  A guest with ID '{id}' already exists.");
                return;
            }
            guests.Add(new Guest(name, id));
            Console.WriteLine("Guest" + name + " Added successfully");
        }
        public Guest FindGuest(string nationalID)
        {
            return guests.Find(g => g.NationalID == nationalID);
        }

        public void AddRoom(int number, string type)
        {
            Room existing = rooms.Find(r => r.RoomNumber == number);
            if (existing != null)
            {
                Console.WriteLine($"  Room {number} already exists.");
                return;
            }
            rooms.Add(new Room(number, type));
            Console.WriteLine("room" + number+" |" + type + "  addedd successfully");
        }
        public void DisplayAvailableRooms()
        {
            Console.WriteLine("\n  --- Available Rooms ---");
            bool found = false;
            foreach (Room r in rooms)
            {
                if (!r.IsBooked)
                {
                    r.DisplayInfo();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("  No available rooms.");
        }
        public void DisplayBookedRooms()
        {
            Console.WriteLine("\n  --- Booked Rooms ---");
            if (bookings.Count == 0)
            {
                Console.WriteLine("  No active bookings.");
                return;
            }
            foreach (Booking b in bookings)
                b.DisplayInfo();
        }
        public void BookRoom(string nationalID, int roomNumber)
        {
      
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine("Guest not found");
                return;
            }

            Room room = rooms.Find(r => r.RoomNumber == roomNumber);
            if (room == null)
            {
                Console.WriteLine("Room not found");
                return;
            }

            if (!room.Book())
            {
                Console.WriteLine($"Room {roomNumber} is already booked.");
                return;
            }

            Booking booking = new Booking(guest, room);
            bookings.Add(booking);
            Console.WriteLine("Booking confirmed! Booking ID: " + booking.BookingID);
        
        }
        public void CancelBooking(int bookingID)
        {
            Booking booking = bookings.Find(b => b.BookingID == bookingID);

            if (booking == null)
            {
                Console.WriteLine("Booking not found.");
                return;
            }

            booking.Room.CancelBooking();
            bookings.Remove(booking);

            Console.WriteLine($"Booking #{bookingID} cancelled. Room {booking.Room.RoomNumber} is now available.");
        }
        public void SearchGuestBookings(string nationalID)
        {
            Guest guest = FindGuest(nationalID);

            if (guest == null)
            {
                Console.WriteLine("Guest not found.");
                return;
            }

            guest.DisplayIfo();

            Console.WriteLine("Active bookings:");
            bool found = false;

            foreach (Booking b in bookings)
            {
                if (b.Guest.NationalID == nationalID)
                {
                    b.DisplayInfo();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No active bookings for this guest.");
        }
        public void DisplayStatistics()
        {
            int totalRooms = rooms.Count;
            int bookedRooms = bookings.Count;
            int availableRooms = totalRooms - bookedRooms;


            Console.WriteLine("\n  ====== Hotel Statistics ======");
            Console.WriteLine(" Hotel Name       :      " + HotelName);
            Console.WriteLine(" Registered Guests :"+guests.Count);
            Console.WriteLine(" Total Rooms       :"+ totalRooms);
            Console.WriteLine(" Booked Rooms      :"+ bookedRooms);
            Console.WriteLine(" Available Rooms   :"+ availableRooms);
            Console.WriteLine(" Total Guests Ever :"+Guest.GettotalGuestsCreated());
            Console.WriteLine(" ==============================");


        }
        }
    }
internal class Program
{
    static void Main(string[] args)
    {
        Hotel hotel = new Hotel("Grand Azure");
        int choice;
        do
        {
            Console.WriteLine("\n========== Grand Azure Hotel System ==========");
            Console.WriteLine("1. Add Guest");
            Console.WriteLine("2. Add Room");
            Console.WriteLine("3. Book a Room");
            Console.WriteLine("4. Cancel Booking");
            Console.WriteLine("5. Display Available Rooms");
            Console.WriteLine("6. Display Booked Rooms");
            Console.WriteLine("7. Search Guest by National ID");
            Console.WriteLine("8. Show Hotel Statistics");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            // Safe parse – handles non-numeric input
            int.TryParse(Console.ReadLine(), out choice);

            Console.WriteLine();
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter Guest Name:");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter Nantional ID:");
                    string id= Console.ReadLine();
                    hotel.AddGuest(name, id);
                    break;
                case 2:
                    Console.WriteLine("Enter room number:");
                    int number=int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter room type:");
                    string type=Console.ReadLine();
                    hotel.AddRoom(number, type);
                    break;
                case 3:
                    Console.WriteLine(" Enter guest National ID");
                    string guestID= Console.ReadLine();
                    Console.WriteLine("Enter room number");
                    int roomNumber=int.Parse(Console.ReadLine());
                    hotel.BookRoom(guestID, roomNumber);
                    break;
                case 4:
                    Console.WriteLine("Enter Booking ID");
                    int.TryParse(Console.ReadLine(), out int bookingID);
                    hotel.CancelBooking(bookingID);
                    break;
                case 5:
                    hotel.DisplayAvailableRooms();
                    break;
                case 6:
                    hotel.DisplayBookedRooms();
                    break;
                case 7:
                    Console.WriteLine("Enter National ID:");
                    string searchId = Console.ReadLine();
                    hotel.SearchGuestBookings(searchId);
                    break;
                    break;
                case 8:
                    hotel.DisplayStatistics();
                    break;
                case 0:
                    Console.WriteLine("  Goodbye!");
                    break;
                default:
                    Console.WriteLine("  Invalid choice. Please try again.");
                    break;
            }

        }
        while (choice != 0);
    }

}