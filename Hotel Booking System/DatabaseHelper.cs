using System.Data;
using System.Security.Cryptography;
using System.Text;
using MySqlConnector;

namespace Hotel_Booking_System
{
    public class RoomItem
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomName { get; set; } = "";
        public string RoomType { get; set; } = "";
        public string Destination { get; set; } = "";
        public decimal PricePerNight { get; set; }
        public int MaxAdults { get; set; } = 2;
        public int MaxChildren { get; set; } = 1;
        public string Amenities { get; set; } = "";
        public string ImagePath { get; set; } = "";
        public string Status { get; set; } = "Available";
        public string Description { get; set; } = "";
    }

    public class BookingItem
    {
        public int Id { get; set; }
        public string BookingRef { get; set; } = "";
        public int? UserId { get; set; }
        public int RoomId { get; set; }
        public string RoomName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public string Destination { get; set; } = "";
        public string GuestName { get; set; } = "";
        public string GuestEmail { get; set; } = "";
        public string GuestPhone { get; set; } = "";
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int TotalNights { get; set; }
        public int AdultsCount { get; set; }
        public int ChildrenCount { get; set; }
        public int RoomsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = "Confirmed";
        public DateTime BookingDate { get; set; }
        public string PaymentMethod { get; set; } = "ABA KHQR";
        public string PaymentStatus { get; set; } = "Paid";
    }

    public static class DatabaseHelper
    {
        private static string _connectionString = "";
        public static int ActivePort { get; private set; } = 3307;
        public static string ServerHost { get; set; } = "localhost";
        public static string DatabaseName { get; set; } = "booking_system_db";
        public static string UserId { get; set; } = "root";
        public static string Password { get; set; } = "";
        public static bool IsConnected { get; private set; } = false;

        public static string ConnectionString
        {
            get
            {
                if (!string.IsNullOrEmpty(_connectionString)) return _connectionString;
                return $"Server={ServerHost};Port={ActivePort};Database={DatabaseName};User ID={UserId};Password={Password};AllowPublicKeyRetrieval=True;SslMode=None;";
            }
            set => _connectionString = value;
        }

        private static string GetServerConnectionString(int port)
        {
            return $"Server={ServerHost};Port={port};User ID={UserId};Password={Password};AllowPublicKeyRetrieval=True;SslMode=None;Connection Timeout=2;";
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                errorMessage = "";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static void InitializeDatabase()
        {
            try
            {
                // Auto-detect port (checks 3307 first for local development, then 3306 for standard team XAMPP)
                int[] candidatePorts = { 3307, 3306 };
                bool portFound = false;

                foreach (int port in candidatePorts)
                {
                    try
                    {
                        using var serverConn = new MySqlConnection(GetServerConnectionString(port));
                        serverConn.Open();

                        // Auto-create database if not exists
                        using var cmdDb = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{DatabaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", serverConn);
                        cmdDb.ExecuteNonQuery();

                        ActivePort = port;
                        portFound = true;
                        serverConn.Close();
                        break;
                    }
                    catch
                    {
                        // Try next candidate port
                    }
                }

                if (!portFound)
                {
                    IsConnected = false;
                    System.Diagnostics.Debug.WriteLine("[DatabaseHelper]: MySQL service is not reachable on ports 3307 or 3306. Operating in offline fallback mode.");
                    return;
                }

                using var conn = GetConnection();
                conn.Open();
                IsConnected = true;

                // 1. Create Users Table
                string createUsersTable = @"
                    CREATE TABLE IF NOT EXISTS users (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        full_name VARCHAR(100) NOT NULL,
                        email VARCHAR(120) NOT NULL UNIQUE,
                        password_hash VARCHAR(255) NOT NULL,
                        phone VARCHAR(30) NULL,
                        role VARCHAR(20) NOT NULL DEFAULT 'Customer',
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

                // 2. Create Rooms Table
                string createRoomsTable = @"
                    CREATE TABLE IF NOT EXISTS rooms (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        room_number VARCHAR(20) NOT NULL UNIQUE,
                        room_name VARCHAR(100) NOT NULL,
                        room_type VARCHAR(50) NOT NULL,
                        destination VARCHAR(60) NOT NULL,
                        price_per_night DECIMAL(10,2) NOT NULL,
                        max_adults INT NOT NULL DEFAULT 2,
                        max_children INT NOT NULL DEFAULT 1,
                        amenities TEXT NULL,
                        image_path VARCHAR(255) NULL,
                        status VARCHAR(30) NOT NULL DEFAULT 'Available',
                        description TEXT NULL,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

                // 3. Create Bookings Table
                string createBookingsTable = @"
                    CREATE TABLE IF NOT EXISTS bookings (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        booking_ref VARCHAR(30) NOT NULL UNIQUE,
                        user_id INT NULL,
                        room_id INT NOT NULL,
                        guest_name VARCHAR(100) NOT NULL,
                        guest_email VARCHAR(120) NOT NULL,
                        guest_phone VARCHAR(30) NULL,
                        check_in_date DATE NOT NULL,
                        check_out_date DATE NOT NULL,
                        total_nights INT NOT NULL,
                        adults_count INT NOT NULL DEFAULT 1,
                        children_count INT NOT NULL DEFAULT 0,
                        rooms_count INT NOT NULL DEFAULT 1,
                        total_amount DECIMAL(10,2) NOT NULL,
                        booking_status VARCHAR(30) NOT NULL DEFAULT 'Confirmed',
                        booking_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        INDEX idx_user_id (user_id),
                        INDEX idx_room_id (room_id)
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

                // 4. Create Payments Table
                string createPaymentsTable = @"
                    CREATE TABLE IF NOT EXISTS payments (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        booking_id INT NOT NULL,
                        amount_paid DECIMAL(10,2) NOT NULL,
                        payment_method VARCHAR(50) NOT NULL DEFAULT 'ABA KHQR',
                        payment_status VARCHAR(30) NOT NULL DEFAULT 'Paid',
                        transaction_ref VARCHAR(60) NULL,
                        payment_date DATETIME DEFAULT CURRENT_TIMESTAMP,
                        INDEX idx_booking_id (booking_id)
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

                using (var cmd = new MySqlCommand(createUsersTable, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new MySqlCommand(createRoomsTable, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new MySqlCommand(createBookingsTable, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new MySqlCommand(createPaymentsTable, conn)) cmd.ExecuteNonQuery();

                // Seed Default Users if empty
                SeedUsersIfEmpty(conn);

                // Seed Default Rooms across Cambodia if empty
                SeedRoomsIfEmpty(conn);

                // Seed Initial Bookings if empty
                SeedBookingsIfEmpty(conn);
            }
            catch (Exception ex)
            {
                // In university presentation or local debugging, write to console/log
                System.Diagnostics.Debug.WriteLine($"[DatabaseHelper Error]: {ex.Message}");
            }
        }

        private static void SeedUsersIfEmpty(MySqlConnection conn)
        {
            string checkUsers = "SELECT COUNT(*) FROM users;";
            using var cmdCheck = new MySqlCommand(checkUsers, conn);
            long count = Convert.ToInt64(cmdCheck.ExecuteScalar());

            if (count == 0)
            {
                string insertUsers = @"
                    INSERT INTO users (full_name, email, password_hash, phone, role) VALUES 
                    ('Master Administrator', 'admin@grandstay.com', 'admin123', '+855 23 999 888', 'Admin'),
                    ('John Doe', 'john@example.com', '123456', '+855 12 345 678', 'Customer'),
                    ('Sophea Chan', 'sophea.chan@gmail.com', '123456', '+855 77 123 456', 'Customer');";

                using var cmdInsert = new MySqlCommand(insertUsers, conn);
                cmdInsert.ExecuteNonQuery();
            }
        }

        private static void SeedRoomsIfEmpty(MySqlConnection conn)
        {
            string checkRooms = "SELECT COUNT(*) FROM rooms;";
            using var cmdCheck = new MySqlCommand(checkRooms, conn);
            long count = Convert.ToInt64(cmdCheck.ExecuteScalar());

            if (count == 0)
            {
                string insertRooms = @"
                    INSERT INTO rooms (room_number, room_name, room_type, destination, price_per_night, max_adults, max_children, amenities, status, description) VALUES
                    ('PP-101', 'Premier Mekong Riverview Suite', 'Suite', 'Phnom Penh', 185.00, 2, 1, 'WiFi, Pool, AC, Balcony, River View, Breakfast', 'Available', 'Panoramic views overlooking the Tonle Sap and Mekong rivers with private sunrise balcony.'),
                    ('PP-102', 'Deluxe Urban King Room', 'Deluxe', 'Phnom Penh', 115.00, 2, 0, 'WiFi, AC, City View, Smart TV, Rainfall Shower', 'Available', 'Sophisticated urban sanctuary in the heart of Phnom Penh near the Royal Palace.'),
                    ('PP-103', 'Grand Presidential Penthouse', 'Presidential', 'Phnom Penh', 460.00, 4, 2, 'WiFi, Infinity Pool, Jacuzzi, Private Butler, Lounge', 'Available', 'Ultra-luxurious multi-room penthouse with dedicated concierge and personal bar.'),

                    ('SR-201', 'Angkor Heritage Garden Villa', 'Suite', 'Siem Reap', 230.00, 3, 2, 'WiFi, Private Garden, Pool, AC, Temple Shuttles', 'Available', 'Secluded tropical villa surrounded by lush flora, minutes away from Angkor Wat.'),
                    ('SR-202', 'Khmer Silk Deluxe Suite', 'Deluxe', 'Siem Reap', 135.00, 2, 1, 'WiFi, AC, Silk Bathrobes, Bathtub, Garden View', 'Available', 'Hand-woven Khmer silk decor, oversized marble bathtub, and tranquil pool views.'),
                    ('SR-203', 'Royal Bopha Pool Pavilion', 'Presidential', 'Siem Reap', 380.00, 4, 2, 'WiFi, Private Plunge Pool, Spa Access, Kitchenette', 'Occupied', 'Private walled compound with private plunge pool, outdoor rain shower, and VIP spa package.'),

                    ('SHV-301', 'Oceanfront Sunset Bungalow', 'Suite', 'Sihanoukville', 215.00, 2, 1, 'WiFi, Beachfront Access, Sea View, Balcony, AC', 'Available', 'Steps away from turquoise waves with uninterrupted sunset views over the Gulf of Thailand.'),
                    ('SHV-302', 'Island Azure Deluxe', 'Deluxe', 'Sihanoukville', 125.00, 2, 1, 'WiFi, Swimming Pool, Ocean View, Breakfast Included', 'Available', 'Modern coastal elegance featuring private balcony and salt-water pool access.'),

                    ('KPT-401', 'Riverside Plantation Suite', 'Suite', 'Kampot', 145.00, 2, 1, 'WiFi, Riverfront Deck, AC, Mountain View, Kayak Access', 'Available', 'Perched on the tranquil Praek Tuek Chhu river facing the misty Bokor Mountain ridge.'),
                    ('KPT-402', 'Bokor Mist Chalet', 'Standard', 'Kampot', 90.00, 2, 0, 'WiFi, AC, Balcony, Espresso Machine, Garden View', 'Available', 'Cozy wooden chalet designed for serene mountain retreats and Kampot pepper tours.'),

                    ('BTB-501', 'Colonial Heritage Residence', 'Deluxe', 'Battambang', 110.00, 2, 1, 'WiFi, High Ceilings, Teak Wood, AC, Pool, Breakfast', 'Available', 'Restored 1920s French colonial architecture with high timber ceilings and courtyard pool.'),

                    ('KEP-601', 'Crab Market Oceanview Villa', 'Suite', 'Kep', 165.00, 3, 1, 'WiFi, Ocean View, Sunset Terrace, Seafood Voucher', 'Available', 'Overlooking the Gulf of Thailand and Phu Quoc island with fresh seafood room service.');";

                using var cmdInsert = new MySqlCommand(insertRooms, conn);
                cmdInsert.ExecuteNonQuery();
            }
        }

        private static void SeedBookingsIfEmpty(MySqlConnection conn)
        {
            string checkBookings = "SELECT COUNT(*) FROM bookings;";
            using var cmdCheck = new MySqlCommand(checkBookings, conn);
            long count = Convert.ToInt64(cmdCheck.ExecuteScalar());

            if (count == 0)
            {
                // Retrieve room ID for SR-203 or PP-101
                string getRoomId = "SELECT id FROM rooms WHERE room_number = 'SR-203' LIMIT 1;";
                using var cmdRoom = new MySqlCommand(getRoomId, conn);
                object? objRoomId = cmdRoom.ExecuteScalar();
                int roomId = objRoomId != null ? Convert.ToInt32(objRoomId) : 1;

                string insertBooking = @"
                    INSERT INTO bookings (booking_ref, user_id, room_id, guest_name, guest_email, guest_phone, check_in_date, check_out_date, total_nights, adults_count, children_count, rooms_count, total_amount, booking_status, booking_date) 
                    VALUES 
                    ('GST-2026-8941', 2, @roomId, 'John Doe', 'john@example.com', '+855 12 345 678', CURDATE(), DATE_ADD(CURDATE(), INTERVAL 3 DAY), 3, 2, 0, 1, 1140.00, 'Checked-In', NOW());
                    SELECT LAST_INSERT_ID();";

                int newBookingId;
                using (var cmdInsert = new MySqlCommand(insertBooking, conn))
                {
                    cmdInsert.Parameters.AddWithValue("@roomId", roomId);
                    newBookingId = Convert.ToInt32(cmdInsert.ExecuteScalar());
                }

                string insertPayment = @"
                    INSERT INTO payments (booking_id, amount_paid, payment_method, payment_status, transaction_ref)
                    VALUES (@bookingId, 1140.00, 'ABA KHQR', 'Paid', 'TXN-ABA-982138');";

                using (var cmdPay = new MySqlCommand(insertPayment, conn))
                {
                    cmdPay.Parameters.AddWithValue("@bookingId", newBookingId);
                    cmdPay.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // USER AUTHENTICATION & REGISTRATION
        // ==========================================

        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? ""));
            return Convert.ToHexStringLower(bytes);
        }

        private static bool VerifyPassword(string rawPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;
            return storedHash == HashPassword(rawPassword) || storedHash == rawPassword;
        }

        public static bool AuthenticateUser(string email, string password, string expectedRole, out UserAccount? user, out string errorMessage)
        {
            user = null;
            errorMessage = "";

            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = "SELECT id, full_name, email, phone, password_hash, role FROM users WHERE email = @email LIMIT 1;";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", email);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string dbPassword = reader.GetString("password_hash");
                    string role = reader.GetString("role");

                    if (!VerifyPassword(password, dbPassword))
                    {
                        errorMessage = "Invalid password. Please check your credentials.";
                        return false;
                    }

                    if (!string.IsNullOrEmpty(expectedRole) && !role.Equals(expectedRole, StringComparison.OrdinalIgnoreCase))
                    {
                        errorMessage = $"Access denied. This account does not have {expectedRole} privileges.";
                        return false;
                    }

                    user = new UserAccount
                    {
                        Id = reader.GetInt32("id"),
                        FullName = reader.GetString("full_name"),
                        Email = reader.GetString("email"),
                        Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                        Password = dbPassword,
                        Role = role
                    };

                    return true;
                }
                else
                {
                    errorMessage = "Account not found with this email address.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Database error: {ex.Message}";
                return false;
            }
        }

        public static bool RegisterUser(string fullName, string email, string phone, string password, out int newUserId, out string errorMessage)
        {
            newUserId = 0;
            errorMessage = "";

            try
            {
                using var conn = GetConnection();
                conn.Open();

                // Check if email already registered
                string checkQuery = "SELECT COUNT(*) FROM users WHERE email = @email;";
                using var checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@email", email);
                long exists = Convert.ToInt64(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    errorMessage = "An account with this email address is already registered.";
                    return false;
                }

                string insertQuery = @"
                    INSERT INTO users (full_name, email, password_hash, phone, role) 
                    VALUES (@fullName, @email, @password, @phone, 'Customer');
                    SELECT LAST_INSERT_ID();";

                using var cmd = new MySqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@fullName", fullName);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", HashPassword(password));
                cmd.Parameters.AddWithValue("@phone", phone);

                newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Registration failed: {ex.Message}";
                return false;
            }
        }

        public static UserAccount? GetUserById(int userId)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = "SELECT id, full_name, email, phone, role FROM users WHERE id = @id LIMIT 1;";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new UserAccount
                    {
                        Id = reader.GetInt32("id"),
                        FullName = reader.GetString("full_name"),
                        Email = reader.GetString("email"),
                        Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                        Role = reader.GetString("role")
                    };
                }
            }
            catch { }
            return null;
        }

        public static bool UpdateUserProfile(
            int userId,
            string fullName,
            string phone,
            string? currentPassword,
            string? newPassword,
            out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using var conn = GetConnection();
                conn.Open();

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    string checkSql = "SELECT password_hash FROM users WHERE id = @id LIMIT 1;";
                    using var checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@id", userId);
                    object? hashObj = checkCmd.ExecuteScalar();
                    if (hashObj == null)
                    {
                        errorMessage = "User account not found.";
                        return false;
                    }

                    string stored = hashObj.ToString() ?? "";
                    if (!VerifyPassword(currentPassword ?? "", stored))
                    {
                        errorMessage = "Current password is incorrect.";
                        return false;
                    }

                    string updWithPass = "UPDATE users SET full_name = @name, phone = @phone, password_hash = @pass WHERE id = @id;";
                    using var cmd = new MySqlCommand(updWithPass, conn);
                    cmd.Parameters.AddWithValue("@name", fullName.Trim());
                    cmd.Parameters.AddWithValue("@phone", phone.Trim());
                    cmd.Parameters.AddWithValue("@pass", HashPassword(newPassword));
                    cmd.Parameters.AddWithValue("@id", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
                else
                {
                    string updSql = "UPDATE users SET full_name = @name, phone = @phone WHERE id = @id;";
                    using var cmd = new MySqlCommand(updSql, conn);
                    cmd.Parameters.AddWithValue("@name", fullName.Trim());
                    cmd.Parameters.AddWithValue("@phone", phone.Trim());
                    cmd.Parameters.AddWithValue("@id", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static DataTable GetAllUsersTable()
        {
            var dt = new DataTable();
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = "SELECT id, full_name, email, phone, role, created_at FROM users ORDER BY id DESC;";
                using var adapter = new MySqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            catch { }
            return dt;
        }

        // ==========================================
        // ROOMS QUERIES & CRUD
        // ==========================================

        public static List<RoomItem> GetRooms(string destination = "", string roomType = "")
        {
            var list = new List<RoomItem>();
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = "SELECT id, room_number, room_name, room_type, destination, price_per_night, max_adults, max_children, amenities, status, description FROM rooms WHERE 1=1";

                if (!string.IsNullOrEmpty(destination) && destination != "All Destinations" && destination != "Select Location")
                {
                    query += " AND destination = @destination";
                }

                if (!string.IsNullOrEmpty(roomType) && roomType != "All Types")
                {
                    query += " AND room_type = @roomType";
                }

                query += " ORDER BY price_per_night ASC;";

                using var cmd = new MySqlCommand(query, conn);
                if (!string.IsNullOrEmpty(destination) && destination != "All Destinations" && destination != "Select Location")
                    cmd.Parameters.AddWithValue("@destination", destination);
                if (!string.IsNullOrEmpty(roomType) && roomType != "All Types")
                    cmd.Parameters.AddWithValue("@roomType", roomType);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new RoomItem
                    {
                        Id = reader.GetInt32("id"),
                        RoomNumber = reader.GetString("room_number"),
                        RoomName = reader.GetString("room_name"),
                        RoomType = reader.GetString("room_type"),
                        Destination = reader.GetString("destination"),
                        PricePerNight = reader.GetDecimal("price_per_night"),
                        MaxAdults = reader.GetInt32("max_adults"),
                        MaxChildren = reader.GetInt32("max_children"),
                        Amenities = reader.IsDBNull(reader.GetOrdinal("amenities")) ? "" : reader.GetString("amenities"),
                        Status = reader.GetString("status"),
                        Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description")
                    });
                }
            }
            catch { }
            return list;
        }

        public static List<RoomItem> GetFallbackRooms()
        {
            return new List<RoomItem>
            {
                new RoomItem { Id = 1, RoomNumber = "PP-101", RoomName = "Premier Mekong Riverview Suite", RoomType = "Suite", Destination = "Phnom Penh", PricePerNight = 185m, MaxAdults = 2, MaxChildren = 1, Amenities = "WiFi, Pool, AC, Balcony, River View, Breakfast", Status = "Available", Description = "Panoramic views overlooking the Tonle Sap and Mekong rivers with private sunrise balcony." },
                new RoomItem { Id = 2, RoomNumber = "PP-102", RoomName = "Deluxe Urban King Room", RoomType = "Deluxe", Destination = "Phnom Penh", PricePerNight = 115m, MaxAdults = 2, MaxChildren = 0, Amenities = "WiFi, AC, City View, Smart TV, Rainfall Shower", Status = "Available", Description = "Sophisticated urban sanctuary in the heart of Phnom Penh near the Royal Palace." },
                new RoomItem { Id = 3, RoomNumber = "PP-103", RoomName = "Grand Presidential Penthouse", RoomType = "Presidential", Destination = "Phnom Penh", PricePerNight = 460m, MaxAdults = 4, MaxChildren = 2, Amenities = "WiFi, Infinity Pool, Jacuzzi, Private Butler, Lounge", Status = "Available", Description = "Ultra-luxurious multi-room penthouse with dedicated concierge and personal bar." },
                new RoomItem { Id = 4, RoomNumber = "SR-201", RoomName = "Angkor Heritage Garden Villa", RoomType = "Suite", Destination = "Siem Reap", PricePerNight = 230m, MaxAdults = 3, MaxChildren = 2, Amenities = "WiFi, Private Garden, Pool, AC, Temple Shuttles", Status = "Available", Description = "Secluded tropical villa surrounded by lush flora, minutes away from Angkor Wat." },
                new RoomItem { Id = 5, RoomNumber = "SR-202", RoomName = "Khmer Silk Deluxe Suite", RoomType = "Deluxe", Destination = "Siem Reap", PricePerNight = 135m, MaxAdults = 2, MaxChildren = 1, Amenities = "WiFi, AC, Silk Bathrobes, Bathtub, Garden View", Status = "Available", Description = "Hand-woven Khmer silk decor, oversized marble bathtub, and tranquil pool views." },
                new RoomItem { Id = 7, RoomNumber = "SHV-301", RoomName = "Oceanfront Sunset Bungalow", RoomType = "Suite", Destination = "Sihanoukville", PricePerNight = 215m, MaxAdults = 2, MaxChildren = 1, Amenities = "WiFi, Beachfront Access, Sea View, Balcony, AC", Status = "Available", Description = "Steps away from turquoise waves with uninterrupted sunset views over the Gulf of Thailand." },
                new RoomItem { Id = 8, RoomNumber = "SHV-302", RoomName = "Island Azure Deluxe", RoomType = "Deluxe", Destination = "Sihanoukville", PricePerNight = 125m, MaxAdults = 2, MaxChildren = 1, Amenities = "WiFi, Swimming Pool, Ocean View, Breakfast Included", Status = "Available", Description = "Modern coastal elegance featuring private balcony and salt-water pool access." },
                new RoomItem { Id = 9, RoomNumber = "KPT-401", RoomName = "Riverside Plantation Suite", RoomType = "Suite", Destination = "Kampot", PricePerNight = 145m, MaxAdults = 2, MaxChildren = 1, Amenities = "WiFi, Riverfront Deck, AC, Mountain View, Kayak Access", Status = "Available", Description = "Perched on the tranquil Praek Tuek Chhu river facing the misty Bokor Mountain ridge." },
                new RoomItem { Id = 10, RoomNumber = "KPT-402", RoomName = "Bokor Mist Chalet", RoomType = "Standard", Destination = "Kampot", PricePerNight = 90m, MaxAdults = 2, MaxChildren = 0, Amenities = "WiFi, AC, Balcony, Espresso Machine, Garden View", Status = "Available", Description = "Cozy wooden chalet designed for serene mountain retreats and Kampot pepper tours." },
                new RoomItem { Id = 11, RoomNumber = "BTB-501", RoomName = "Colonial Heritage Residence", RoomType = "Deluxe", Destination = "Battambang", PricePerNight = 110m, MaxAdults = 2, MaxChildren = 1, Amenities = "WiFi, High Ceilings, Teak Wood, AC, Pool, Breakfast", Status = "Available", Description = "Restored 1920s French colonial architecture with high timber ceilings and courtyard pool." },
                new RoomItem { Id = 12, RoomNumber = "KEP-601", RoomName = "Crab Market Oceanview Villa", RoomType = "Suite", Destination = "Kep", PricePerNight = 165m, MaxAdults = 3, MaxChildren = 1, Amenities = "WiFi, Ocean View, Sunset Terrace, Seafood Voucher", Status = "Available", Description = "Overlooking the Gulf of Thailand and Phu Quoc island with fresh seafood room service." }
            };
        }

        public static List<RoomItem> SearchAvailableRooms(
            string destination,
            DateTime? checkIn,
            DateTime? checkOut,
            int adults,
            int children)
        {
            var list = new List<RoomItem>();
            bool filterDest = !string.IsNullOrWhiteSpace(destination)
                && !destination.Equals("Select Location", StringComparison.OrdinalIgnoreCase)
                && !destination.Equals("All Destinations", StringComparison.OrdinalIgnoreCase)
                && !destination.Equals("All Locations", StringComparison.OrdinalIgnoreCase);

            bool hasDateRange = checkIn.HasValue && checkOut.HasValue && checkOut.Value.Date > checkIn.Value.Date;

            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = @"
                    SELECT r.id, r.room_number, r.room_name, r.room_type, r.destination, r.price_per_night,
                           r.max_adults, r.max_children, r.amenities, r.status, r.description
                    FROM rooms r
                    WHERE r.status = 'Available'
                      AND r.max_adults >= @adults
                      AND r.max_children >= @children";

                if (filterDest)
                {
                    query += " AND LOWER(r.destination) LIKE LOWER(@destination)";
                }

                if (hasDateRange)
                {
                    query += @"
                      AND NOT EXISTS (
                          SELECT 1 FROM bookings b
                          WHERE b.room_id = r.id
                            AND b.booking_status IN ('Confirmed', 'Checked In', 'Checked-In')
                            AND b.check_in_date < @checkOut
                            AND b.check_out_date > @checkIn
                      )";
                }

                query += " ORDER BY r.price_per_night ASC;";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@adults", Math.Max(1, adults));
                cmd.Parameters.AddWithValue("@children", Math.Max(0, children));
                if (filterDest)
                {
                    cmd.Parameters.AddWithValue("@destination", $"%{destination.Trim()}%");
                }
                if (hasDateRange)
                {
                    cmd.Parameters.AddWithValue("@checkIn", checkIn!.Value.Date);
                    cmd.Parameters.AddWithValue("@checkOut", checkOut!.Value.Date);
                }

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new RoomItem
                    {
                        Id = reader.GetInt32("id"),
                        RoomNumber = reader.GetString("room_number"),
                        RoomName = reader.GetString("room_name"),
                        RoomType = reader.GetString("room_type"),
                        Destination = reader.GetString("destination"),
                        PricePerNight = reader.GetDecimal("price_per_night"),
                        MaxAdults = reader.GetInt32("max_adults"),
                        MaxChildren = reader.GetInt32("max_children"),
                        Amenities = reader.IsDBNull(reader.GetOrdinal("amenities")) ? "" : reader.GetString("amenities"),
                        Status = reader.GetString("status"),
                        Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description")
                    });
                }

                return list;
            }
            catch
            {
                // Offline fallback filter (including offline date overlap check)
                return GetFallbackRooms()
                    .Where(r => r.Status == "Available")
                    .Where(r => r.MaxAdults >= Math.Max(1, adults) && r.MaxChildren >= Math.Max(0, children))
                    .Where(r => !filterDest || r.Destination.Contains(destination.Trim(), StringComparison.OrdinalIgnoreCase))
                    .Where(r => !hasDateRange || !_offlineBookings.Any(b =>
                        b.RoomId == r.Id &&
                        (b.BookingStatus == "Confirmed" || b.BookingStatus == "Checked In" || b.BookingStatus == "Checked-In") &&
                        b.CheckInDate.Date < checkOut!.Value.Date &&
                        b.CheckOutDate.Date > checkIn!.Value.Date))
                    .OrderBy(r => r.PricePerNight)
                    .ToList();
            }
        }

        public static DataTable GetAllRoomsTable()
        {
            var dt = new DataTable();
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = "SELECT id, room_number, room_name, room_type, destination, price_per_night, max_adults, max_children, status, amenities FROM rooms ORDER BY id ASC;";
                using var adapter = new MySqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            catch { }
            return dt;
        }

        public static bool UpdateRoomStatus(int roomId, string newStatus)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = "UPDATE rooms SET status = @status WHERE id = @id;";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@id", roomId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool AddRoom(RoomItem room, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM rooms WHERE room_number = @roomNum;";
                using (var checkCmd = new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@roomNum", room.RoomNumber.Trim());
                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        errorMessage = $"Room number '{room.RoomNumber}' already exists. Please choose a unique room number.";
                        return false;
                    }
                }

                string insertQuery = @"
                    INSERT INTO rooms 
                    (room_number, room_name, room_type, destination, price_per_night, max_adults, max_children, amenities, image_path, status, description)
                    VALUES 
                    (@roomNumber, @roomName, @roomType, @destination, @price, @adults, @children, @amenities, @imagePath, @status, @description);";

                using var cmd = new MySqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@roomNumber", room.RoomNumber.Trim());
                cmd.Parameters.AddWithValue("@roomName", room.RoomName.Trim());
                cmd.Parameters.AddWithValue("@roomType", room.RoomType.Trim());
                cmd.Parameters.AddWithValue("@destination", room.Destination.Trim());
                cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                cmd.Parameters.AddWithValue("@adults", room.MaxAdults);
                cmd.Parameters.AddWithValue("@children", room.MaxChildren);
                cmd.Parameters.AddWithValue("@amenities", room.Amenities.Trim());
                cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(room.ImagePath) ? (object)DBNull.Value : room.ImagePath);
                cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(room.Status) ? "Available" : room.Status);
                cmd.Parameters.AddWithValue("@description", room.Description.Trim());

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool UpdateRoom(RoomItem room, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM rooms WHERE room_number = @roomNum AND id != @id;";
                using (var checkCmd = new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@roomNum", room.RoomNumber.Trim());
                    checkCmd.Parameters.AddWithValue("@id", room.Id);
                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        errorMessage = $"Room number '{room.RoomNumber}' is already assigned to another room.";
                        return false;
                    }
                }

                string updateQuery = @"
                    UPDATE rooms SET 
                        room_number = @roomNumber,
                        room_name = @roomName,
                        room_type = @roomType,
                        destination = @destination,
                        price_per_night = @price,
                        max_adults = @adults,
                        max_children = @children,
                        amenities = @amenities,
                        image_path = @imagePath,
                        status = @status,
                        description = @description
                    WHERE id = @id;";

                using var cmd = new MySqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@id", room.Id);
                cmd.Parameters.AddWithValue("@roomNumber", room.RoomNumber.Trim());
                cmd.Parameters.AddWithValue("@roomName", room.RoomName.Trim());
                cmd.Parameters.AddWithValue("@roomType", room.RoomType.Trim());
                cmd.Parameters.AddWithValue("@destination", room.Destination.Trim());
                cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                cmd.Parameters.AddWithValue("@adults", room.MaxAdults);
                cmd.Parameters.AddWithValue("@children", room.MaxChildren);
                cmd.Parameters.AddWithValue("@amenities", room.Amenities.Trim());
                cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(room.ImagePath) ? (object)DBNull.Value : room.ImagePath);
                cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(room.Status) ? "Available" : room.Status);
                cmd.Parameters.AddWithValue("@description", room.Description.Trim());

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool DeleteRoom(int roomId, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string checkBookingQuery = "SELECT COUNT(*) FROM bookings WHERE room_id = @id AND booking_status IN ('Confirmed', 'Checked In');";
                using (var checkCmd = new MySqlCommand(checkBookingQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@id", roomId);
                    long activeBookings = Convert.ToInt64(checkCmd.ExecuteScalar());
                    if (activeBookings > 0)
                    {
                        errorMessage = $"Cannot delete this room because it currently has {activeBookings} active reservation(s). Please change its status to 'Maintenance' instead or resolve the bookings first.";
                        return false;
                    }
                }

                string deleteQuery = "DELETE FROM rooms WHERE id = @id;";
                using var cmd = new MySqlCommand(deleteQuery, conn);
                cmd.Parameters.AddWithValue("@id", roomId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static RoomItem? GetRoomById(int roomId)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = "SELECT id, room_number, room_name, room_type, destination, price_per_night, max_adults, max_children, amenities, image_path, status, description FROM rooms WHERE id = @id LIMIT 1;";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", roomId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new RoomItem
                    {
                        Id = reader.GetInt32("id"),
                        RoomNumber = reader.GetString("room_number"),
                        RoomName = reader.GetString("room_name"),
                        RoomType = reader.GetString("room_type"),
                        Destination = reader.GetString("destination"),
                        PricePerNight = reader.GetDecimal("price_per_night"),
                        MaxAdults = reader.GetInt32("max_adults"),
                        MaxChildren = reader.GetInt32("max_children"),
                        Amenities = reader.IsDBNull(reader.GetOrdinal("amenities")) ? "" : reader.GetString("amenities"),
                        ImagePath = reader.IsDBNull(reader.GetOrdinal("image_path")) ? "" : reader.GetString("image_path"),
                        Status = reader.GetString("status"),
                        Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description")
                    };
                }
            }
            catch { }
            return null;
        }

        // ==========================================
        // BOOKINGS QUERIES & CRUD
        // ==========================================

        private static readonly List<BookingItem> _offlineBookings = new List<BookingItem>();

        public static DataTable GetBookingsForUser(int userId, string email, IEnumerable<string>? sessionRefs = null)
        {
            return QueryCustomerBookings(userId > 0 ? userId : null, email, sessionRefs, null);
        }

        public static DataTable SearchGuestBookings(string emailOrRef, IEnumerable<string>? sessionRefs = null)
        {
            return QueryCustomerBookings(null, null, sessionRefs, emailOrRef);
        }

        private static DataTable QueryCustomerBookings(
            int? userId,
            string? email,
            IEnumerable<string>? sessionRefs,
            string? guestLookup)
        {
            var dt = new DataTable();
            var refList = (sessionRefs ?? Enumerable.Empty<string>())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            string lookup = (guestLookup ?? "").Trim();

            try
            {
                using var conn = GetConnection();
                conn.Open();

                var conditions = new List<string>();
                if (userId.HasValue && userId.Value > 0)
                    conditions.Add("b.user_id = @userId");
                if (!string.IsNullOrWhiteSpace(email))
                    conditions.Add("LOWER(b.guest_email) = LOWER(@email)");
                if (!string.IsNullOrWhiteSpace(lookup))
                    conditions.Add("(LOWER(b.booking_ref) = LOWER(@lookup) OR LOWER(b.guest_email) = LOWER(@lookup))");

                if (refList.Count > 0)
                {
                    var refParams = refList.Select((_, i) => $"@ref{i}").ToList();
                    conditions.Add($"b.booking_ref IN ({string.Join(", ", refParams)})");
                }

                if (conditions.Count == 0)
                    return dt;

                string query = $@"
                    SELECT 
                        b.id AS BookingId,
                        b.booking_ref AS 'Booking Ref',
                        b.guest_name AS 'Guest',
                        r.room_name AS 'Room Name',
                        r.destination AS 'Destination',
                        DATE_FORMAT(b.check_in_date, '%b %d, %Y') AS 'Check In',
                        DATE_FORMAT(b.check_out_date, '%b %d, %Y') AS 'Check Out',
                        b.total_nights AS 'Nights',
                        b.total_amount AS 'Total ($)',
                        IFNULL(p.payment_method, 'ABA KHQR') AS 'Payment',
                        b.booking_status AS 'Status',
                        DATE_FORMAT(COALESCE(b.booking_date, NOW()), '%b %d, %Y %H:%i') AS 'Booked On'
                    FROM bookings b
                    JOIN rooms r ON b.room_id = r.id
                    LEFT JOIN payments p ON p.id = (
                        SELECT MAX(p2.id) FROM payments p2 WHERE p2.booking_id = b.id
                    )
                    WHERE {string.Join(" OR ", conditions)}
                    ORDER BY b.id DESC;";

                using var adapter = new MySqlDataAdapter(query, conn);
                if (adapter.SelectCommand != null)
                {
                    if (userId.HasValue && userId.Value > 0)
                        adapter.SelectCommand.Parameters.AddWithValue("@userId", userId.Value);
                    if (!string.IsNullOrWhiteSpace(email))
                        adapter.SelectCommand.Parameters.AddWithValue("@email", email.Trim());
                    if (!string.IsNullOrWhiteSpace(lookup))
                        adapter.SelectCommand.Parameters.AddWithValue("@lookup", lookup);
                    for (int i = 0; i < refList.Count; i++)
                        adapter.SelectCommand.Parameters.AddWithValue($"@ref{i}", refList[i]);
                }

                adapter.Fill(dt);
                return dt;
            }
            catch
            {
                var matched = _offlineBookings.Where(x =>
                    (userId.HasValue && userId.Value > 0 && x.UserId == userId.Value) ||
                    (!string.IsNullOrWhiteSpace(email) && x.GuestEmail.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(lookup) && (x.BookingRef.Equals(lookup, StringComparison.OrdinalIgnoreCase) || x.GuestEmail.Equals(lookup, StringComparison.OrdinalIgnoreCase))) ||
                    refList.Contains(x.BookingRef, StringComparer.OrdinalIgnoreCase)
                ).ToList();

                if (matched.Count > 0)
                {
                    dt.Columns.Add("BookingId", typeof(int));
                    dt.Columns.Add("Booking Ref", typeof(string));
                    dt.Columns.Add("Guest", typeof(string));
                    dt.Columns.Add("Room Name", typeof(string));
                    dt.Columns.Add("Destination", typeof(string));
                    dt.Columns.Add("Check In", typeof(string));
                    dt.Columns.Add("Check Out", typeof(string));
                    dt.Columns.Add("Nights", typeof(int));
                    dt.Columns.Add("Total ($)", typeof(decimal));
                    dt.Columns.Add("Payment", typeof(string));
                    dt.Columns.Add("Status", typeof(string));
                    dt.Columns.Add("Booked On", typeof(string));

                    foreach (var b in matched)
                    {
                        dt.Rows.Add(
                            b.Id,
                            b.BookingRef,
                            b.GuestName,
                            b.RoomName,
                            b.Destination,
                            b.CheckInDate.ToString("MMM dd, yyyy"),
                            b.CheckOutDate.ToString("MMM dd, yyyy"),
                            b.TotalNights,
                            b.TotalAmount,
                            b.PaymentMethod,
                            b.BookingStatus,
                            b.BookingDate.ToString("MMM dd, yyyy HH:mm"));
                    }
                }
            }
            return dt;
        }

        public static BookingItem? GetBookingDetailsById(int bookingId)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = @"
                    SELECT b.*, r.room_name, r.room_number, r.destination,
                           IFNULL(p.payment_method, 'ABA KHQR') AS payment_method,
                           IFNULL(p.payment_status, 'Paid') AS payment_status
                    FROM bookings b
                    JOIN rooms r ON b.room_id = r.id
                    LEFT JOIN payments p ON p.id = (SELECT MAX(p2.id) FROM payments p2 WHERE p2.booking_id = b.id)
                    WHERE b.id = @id LIMIT 1;";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bookingId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new BookingItem
                    {
                        Id = reader.GetInt32("id"),
                        BookingRef = reader.GetString("booking_ref"),
                        UserId = reader.IsDBNull(reader.GetOrdinal("user_id")) ? null : reader.GetInt32("user_id"),
                        RoomId = reader.GetInt32("room_id"),
                        RoomName = reader.GetString("room_name"),
                        RoomNumber = reader.GetString("room_number"),
                        Destination = reader.GetString("destination"),
                        GuestName = reader.GetString("guest_name"),
                        GuestEmail = reader.GetString("guest_email"),
                        GuestPhone = reader.IsDBNull(reader.GetOrdinal("guest_phone")) ? "" : reader.GetString("guest_phone"),
                        CheckInDate = reader.GetDateTime("check_in_date"),
                        CheckOutDate = reader.GetDateTime("check_out_date"),
                        TotalNights = reader.GetInt32("total_nights"),
                        AdultsCount = reader.GetInt32("adults_count"),
                        ChildrenCount = reader.GetInt32("children_count"),
                        RoomsCount = reader.GetInt32("rooms_count"),
                        TotalAmount = reader.GetDecimal("total_amount"),
                        BookingStatus = reader.GetString("booking_status"),
                        BookingDate = reader.IsDBNull(reader.GetOrdinal("booking_date")) ? DateTime.Now : reader.GetDateTime("booking_date"),
                        PaymentMethod = reader.GetString("payment_method"),
                        PaymentStatus = reader.GetString("payment_status")
                    };
                }
            }
            catch
            {
                return _offlineBookings.FirstOrDefault(b => b.Id == bookingId);
            }
            return null;
        }

        public static DataTable GetAllBookingsTable()
        {
            var dt = new DataTable();
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = @"
                    SELECT 
                        b.id AS ID,
                        b.booking_ref AS 'Ref #',
                        b.guest_name AS 'Guest Name',
                        r.room_name AS 'Room',
                        r.room_number AS 'Room #',
                        r.destination AS 'Location',
                        b.check_in_date AS 'Check In',
                        b.check_out_date AS 'Check Out',
                        b.total_nights AS 'Nights',
                        b.total_amount AS 'Total ($)',
                        b.booking_status AS 'Status',
                        IFNULL(p.payment_status, 'Unpaid') AS 'Payment'
                    FROM bookings b
                    JOIN rooms r ON b.room_id = r.id
                    LEFT JOIN payments p ON b.id = p.booking_id
                    ORDER BY b.id DESC;";

                using var adapter = new MySqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            catch { }
            return dt;
        }

        public static bool UpdateBookingStatus(int bookingId, string newStatus)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                string query = "UPDATE bookings SET booking_status = @status WHERE id = @id;";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@id", bookingId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch
            {
                var off = _offlineBookings.FirstOrDefault(b => b.Id == bookingId);
                if (off != null)
                {
                    off.BookingStatus = newStatus;
                    return true;
                }
                return false;
            }
        }

        public static bool CreateBooking(
            int? userId,
            int roomId,
            string guestName,
            string guestEmail,
            string guestPhone,
            DateTime checkIn,
            DateTime checkOut,
            int totalNights,
            int adults,
            int children,
            int roomsCount,
            decimal totalAmount,
            string paymentMethod,
            out string bookingRef,
            out string errorMessage)
        {
            bookingRef = $"GST-{DateTime.Now.Year}-{new Random().Next(1000, 9999)}";
            errorMessage = "";

            try
            {
                using var conn = GetConnection();
                conn.Open();

                using var trans = conn.BeginTransaction();

                // Double-booking overlap guard
                string overlapQuery = @"
                    SELECT COUNT(*) FROM bookings
                    WHERE room_id = @roomId
                      AND booking_status IN ('Confirmed', 'Checked In', 'Checked-In')
                      AND check_in_date < @checkOut
                      AND check_out_date > @checkIn;";

                using (var overlapCmd = new MySqlCommand(overlapQuery, conn, trans))
                {
                    overlapCmd.Parameters.AddWithValue("@roomId", roomId);
                    overlapCmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
                    overlapCmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
                    long conflictCount = Convert.ToInt64(overlapCmd.ExecuteScalar());
                    if (conflictCount > 0)
                    {
                        trans.Rollback();
                        errorMessage = "This room is already booked for some or all of the selected dates. Please choose different dates or select another available suite.";
                        return false;
                    }
                }

                string insertBooking = @"
                    INSERT INTO bookings 
                    (booking_ref, user_id, room_id, guest_name, guest_email, guest_phone, check_in_date, check_out_date, total_nights, adults_count, children_count, rooms_count, total_amount, booking_status, booking_date)
                    VALUES 
                    (@ref, @userId, @roomId, @guestName, @guestEmail, @guestPhone, @checkIn, @checkOut, @nights, @adults, @children, @rooms, @total, 'Confirmed', @bookedOn);
                    SELECT LAST_INSERT_ID();";

                int bookingId;
                using (var cmd = new MySqlCommand(insertBooking, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@ref", bookingRef);
                    cmd.Parameters.AddWithValue("@userId", (object?)userId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.Parameters.AddWithValue("@guestName", guestName);
                    cmd.Parameters.AddWithValue("@guestEmail", guestEmail);
                    cmd.Parameters.AddWithValue("@guestPhone", guestPhone);
                    cmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
                    cmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
                    cmd.Parameters.AddWithValue("@nights", totalNights);
                    cmd.Parameters.AddWithValue("@adults", adults);
                    cmd.Parameters.AddWithValue("@children", children);
                    cmd.Parameters.AddWithValue("@rooms", roomsCount);
                    cmd.Parameters.AddWithValue("@total", totalAmount);
                    cmd.Parameters.AddWithValue("@bookedOn", DateTime.Now);

                    bookingId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Insert payment record
                string insertPayment = @"
                    INSERT INTO payments (booking_id, amount_paid, payment_method, payment_status, transaction_ref)
                    VALUES (@bookingId, @amount, @method, 'Paid', @txnRef);";

                using (var cmdPay = new MySqlCommand(insertPayment, conn, trans))
                {
                    cmdPay.Parameters.AddWithValue("@bookingId", bookingId);
                    cmdPay.Parameters.AddWithValue("@amount", totalAmount);
                    cmdPay.Parameters.AddWithValue("@method", paymentMethod);
                    cmdPay.Parameters.AddWithValue("@txnRef", $"TXN-{paymentMethod.Replace(" ", "")}-{new Random().Next(100000, 999999)}");
                    cmdPay.ExecuteNonQuery();
                }

                trans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                if (!IsConnected)
                {
                    bool hasConflict = _offlineBookings.Any(b =>
                        b.RoomId == roomId &&
                        (b.BookingStatus == "Confirmed" || b.BookingStatus == "Checked In" || b.BookingStatus == "Checked-In") &&
                        b.CheckInDate.Date < checkOut.Date &&
                        b.CheckOutDate.Date > checkIn.Date);

                    if (hasConflict)
                    {
                        errorMessage = "This room is already booked for some or all of the selected dates. Please choose different dates or select another available suite.";
                        return false;
                    }

                    var roomInfo = GetFallbackRooms().FirstOrDefault(r => r.Id == roomId);
                    _offlineBookings.Insert(0, new BookingItem
                    {
                        Id = _offlineBookings.Count + 100,
                        BookingRef = bookingRef,
                        UserId = userId,
                        RoomId = roomId,
                        RoomName = roomInfo?.RoomName ?? "Luxury Suite",
                        RoomNumber = roomInfo?.RoomNumber ?? "GST-101",
                        Destination = roomInfo?.Destination ?? "Cambodia",
                        GuestName = guestName,
                        GuestEmail = guestEmail,
                        GuestPhone = guestPhone,
                        CheckInDate = checkIn.Date,
                        CheckOutDate = checkOut.Date,
                        TotalNights = totalNights,
                        AdultsCount = adults,
                        ChildrenCount = children,
                        RoomsCount = roomsCount,
                        TotalAmount = totalAmount,
                        BookingStatus = "Confirmed",
                        BookingDate = DateTime.Now,
                        PaymentMethod = paymentMethod,
                        PaymentStatus = "Paid"
                    });
                    return true;
                }
                errorMessage = ex.Message;
                return false;
            }
        }

        // ==========================================
        // ADMIN KPI METRICS
        // ==========================================

        public static (decimal revenue, int totalBookings, double occupancyRate, int availableRooms) GetDashboardKpis()
        {
            decimal totalRevenue = 0;
            int totalBookings = 0;
            int totalRooms = 12;
            int availableRooms = 0;

            try
            {
                using var conn = GetConnection();
                conn.Open();

                // 1. Total Revenue
                string revQuery = "SELECT IFNULL(SUM(amount_paid), 0) FROM payments WHERE payment_status = 'Paid';";
                using var revCmd = new MySqlCommand(revQuery, conn);
                totalRevenue = Convert.ToDecimal(revCmd.ExecuteScalar());

                // 2. Total Bookings
                string countQuery = "SELECT COUNT(*) FROM bookings;";
                using var countCmd = new MySqlCommand(countQuery, conn);
                totalBookings = Convert.ToInt32(countCmd.ExecuteScalar());

                // 3. Room Counts
                string roomTotalQuery = "SELECT COUNT(*) FROM rooms;";
                using var totalRoomsCmd = new MySqlCommand(roomTotalQuery, conn);
                totalRooms = Convert.ToInt32(totalRoomsCmd.ExecuteScalar());

                string availQuery = "SELECT COUNT(*) FROM rooms WHERE status = 'Available';";
                using var availCmd = new MySqlCommand(availQuery, conn);
                availableRooms = Convert.ToInt32(availCmd.ExecuteScalar());
            }
            catch { }

            int occupiedRooms = Math.Max(0, totalRooms - availableRooms);
            double occupancyRate = totalRooms > 0 ? Math.Round(((double)occupiedRooms / totalRooms) * 100.0, 1) : 0;

            return (totalRevenue, totalBookings, occupancyRate, availableRooms);
        }
    }
}
