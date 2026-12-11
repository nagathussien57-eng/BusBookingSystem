using System.IO;
using System.Collections.Generic;

namespace BusBookingSystem2
{
    public class User
    {
        public string ID { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public bool IsAdmin { get; set; }
    }
    public class Route
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Time { get; set; }
        public int TotalSeats { get; set; }
    }

    public static class DataStore
    {
        // Part 2 - Dictionary بيحفظ اليوزرز بالـ ID
        public static Dictionary<string, User> Users = new Dictionary<string, User>()
        {
            { "admin", new User { ID = "admin", Password = "123", Name = "Admin", IsAdmin = true } },
            { "2024001", new User { ID = "2024001", Password = "123", Name = "Noga", IsAdmin = false } },
            { "2024002", new User { ID = "2024002", Password = "123", Name = "Sara", IsAdmin = false } },
        };

        public static List<Route> Routes = new List<Route>();
        // حجوزات كل طالب
        public static Dictionary<string, List<string>> Bookings = new Dictionary<string, List<string>>();

        public static bool CheckLogin(string id, string pass, out User user)
        {
            user = null;
            if (Users.ContainsKey(id) && Users[id].Password == pass)
            {
                user = Users[id];
                return true;
            }
            return false;
        }

        public static bool SignUp(string id, string pass, string name)
        {
            if (Users.ContainsKey(id)) return false;
            Users.Add(id, new User { ID = id, Password = pass, Name = name, IsAdmin = false });
            return true;
        }

        public static bool BookSeat(string studentID, string route)
        {
            if (!Bookings.ContainsKey(studentID))
                Bookings[studentID] = new List<string>();

            if (Bookings[studentID].Contains(route)) return false;

            Bookings[studentID].Add(route);
            return true;
        }
        public static void SaveData()
        {
            var lines = new List<string>();
            foreach (var r in Routes)
                lines.Add(r.From + "|" + r.To + "|" + r.Time + "|" + r.TotalSeats);
            File.WriteAllLines("routes.txt", lines);

            var bLines = new List<string>();
            foreach (var kv in Bookings)
                bLines.Add(kv.Key + "|" + string.Join(",", kv.Value));
            File.WriteAllLines("bookings.txt", bLines);
        }

        public static void LoadData()
        {
            if (File.Exists("routes.txt"))
            {
                Routes.Clear();
                foreach (var line in File.ReadAllLines("routes.txt"))
                {
                    var p = line.Split('|');
                    if (p.Length == 4)
                        Routes.Add(new Route { From = p[0], To = p[1], Time = p[2], TotalSeats = int.Parse(p[3]) });
                }
            }
            if (File.Exists("bookings.txt"))
            {
                Bookings.Clear();
                foreach (var line in File.ReadAllLines("bookings.txt"))
                {
                    var p = line.Split('|');
                    if (p.Length == 2)
                        Bookings[p[0]] = new List<string>(p[1].Split(',', System.StringSplitOptions.RemoveEmptyEntries));
                }
            }
        }
    }
}

