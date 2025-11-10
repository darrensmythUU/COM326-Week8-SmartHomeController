using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeController
{
    public class User
    {
        // Private Fields
        private int userID;
        private string userName;
        private string password;
        private string contactInfo;
        private bool isLoggedIn;

        // Public Get/Sets
        public int UserID
        {
            get {  return userID; }
            set { userID = value; }
        }

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string ContactInfo
        {
            get { return contactInfo; }
            set { contactInfo = value; }
        }

        public bool IsLoggedIn
        {
            get { return isLoggedIn; }
            set { isLoggedIn = value; }
        }

        // Constructors
        public User(int userID, string userName, string password, string contactInfo)
        {
            this.userID = userID;
            this.userName = userName;
            this.password = password;
            this.isLoggedIn = false;
        }

        // Methods
        public bool Login(string userName, string password)
        {
            if (UserName == userName && Password == password)
            {
                // Username and password are authenticated. Advise user that their login is successful
                isLoggedIn = true;
                Console.WriteLine("Login successful");
            }
            else
            {
                // Username and/or password are incorrect. Advise user that their login details are incorrect.
                isLoggedIn = false;
                Console.WriteLine($"Login failed. Username {userName} or password {password} is incorrect.");
            }
            return isLoggedIn;
        }

        public void Logout()
        {
            if (isLoggedIn == true)
            {
                isLoggedIn = false;
                Console.WriteLine("User is logged out successfully.");
            }
            else
            {
                Console.WriteLine("User is not logged in.");
            }
        }

        public void ControlDevice(int deviceID, string deviceName, string deviceAction)
        {
            if (isLoggedIn == true)
            {
                Console.WriteLine($"Performing action {deviceAction} on {deviceName}.");
                // Add logic to control the smartDevice here
            }
            else
            {
                Console.WriteLine("Please login to control the device.");
            }
        }
    }
}
