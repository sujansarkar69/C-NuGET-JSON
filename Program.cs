using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    public class User
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? City { get; set; }
        public string? UserType { get; set; }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");

            if (!string.IsNullOrEmpty(UserType))
            {
                Console.WriteLine($"User Type: {UserType}");
            }
        }
    }

    public class AdminUser : User
    {
        public string? Permissions { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Permissions: {Permissions}");
        }
    }

    public class RegularUser : User
    {
        public string? MembershipLevel { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Membership Level: {MembershipLevel}");
        }
    }

    public class ModeratorUser : User
    {
        public string? ModerationArea { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Moderation Area: {ModerationArea}");
        }
    }

    static void Main(string[] args)
    {
        ReadBasicUsers();
        Console.WriteLine();
        ReadUserTypes();
    }

    static void ReadBasicUsers()
    {
        string filePath = "users.json";

        string jsonData = File.ReadAllText(filePath);

        List<User> users = JsonConvert.DeserializeObject<List<User>>(jsonData) ?? new List<User>();

        Console.WriteLine("Basic Users from users.json:");
        Console.WriteLine("----------------------------");

        foreach (User user in users)
        {
            user.DisplayInfo();
            Console.WriteLine();
        }
    }

    static void ReadUserTypes()
    {
        string filePath = "user_types.json";

        string jsonData = File.ReadAllText(filePath);

        List<dynamic> userData = JsonConvert.DeserializeObject<List<dynamic>>(jsonData) ?? new List<dynamic>();

        Console.WriteLine("Specialized Users from user_types.json:");
        Console.WriteLine("---------------------------------------");

        foreach (dynamic item in userData)
        {
            if (item == null)
            {
                continue;
            }

            string userType = item.UserType ?? string.Empty;

            if (userType == "Admin")
            {
                AdminUser? admin = JsonConvert.DeserializeObject<AdminUser>(item.ToString());
                admin?.DisplayInfo();
            }
            else if (userType == "Regular User")
            {
                RegularUser? regularUser = JsonConvert.DeserializeObject<RegularUser>(item.ToString());
                regularUser?.DisplayInfo();
            }
            else if (userType == "Moderator")
            {
                ModeratorUser? moderator = JsonConvert.DeserializeObject<ModeratorUser>(item.ToString());
                moderator?.DisplayInfo();
            }

            Console.WriteLine();
        }
    }
}