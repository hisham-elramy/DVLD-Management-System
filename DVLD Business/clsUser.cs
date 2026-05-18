using DVLD_Business;
using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsUser
    {
        public enum enMode { AddUser = 0, Update = 1 }
        public enMode Mode = enMode.AddUser;

        public int UserID { get; set; }

        public int PersonID { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool IsActive { get; set; }

        private clsPerson _Person;

        public clsPerson Person
        {
            get { return _Person; }
            set { _Person = value; }
        }

        public clsUser()
        {
            Mode = enMode.AddUser;
            UserID = -1;
            PersonID = -1;
            UserName = string.Empty;
            Password = string.Empty;
            IsActive = false;
        }

        private clsUser(int userID, int personID, string username, string password, bool isActive)
        {
            UserID = userID;
            PersonID = personID;
            UserName = username;
            Password = password;
            IsActive = isActive;
            Person = clsPerson.Find(PersonID);

            Mode = enMode.Update;
        }

        private bool _AddNewUser()
        {
            int UserID = clsUsersDAL.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);

            return (UserID != -1);
        }

        private bool _UpdateUser()
        {
            return (clsUsersDAL.UpdateUser(this.UserID, this.PersonID,
                                                       this.UserName, this.Password,
                                                       this.IsActive));
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddUser:
                    {
                        if (_AddNewUser())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else 
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        return _UpdateUser();
                    }
            }

            return false;
        }

        public static bool DeleteUser(int UserID) 
        {
            return clsUsersDAL.DeleteUser(UserID);
        }

        public static bool IsUserPerson(int PersonID)
        {
            return clsUsersDAL.IsUserPerson(PersonID);
        }

        public static bool IsUserExist(int UserID) 
        {
            return clsUsersDAL.IsUserExist(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUsersDAL.IsUserExist(UserName);
        }

        public static clsUser Find(int UserID)
        {
            int PersonID = -1;
            string UserName = string.Empty;
            string Password = string.Empty;
            bool IsActive = false;

            if (clsUsersDAL.GetUserByID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive)) 
            {
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            }

            return null;
        }

        public static clsUser Find(string UserName, string Password)
        {
            int UserID = -1;
            int PersonID = -1;
            bool IsActive = false;

            if (clsUsersDAL.GetUserByUserNameAndPassword(ref UserID, ref PersonID, UserName, Password, ref IsActive))
            {
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            }

            return null;
        }

        public static clsUser FindByPersonID(int PersonID) 
        {
            int UserID = -1;
            string UserName = "";
            string Password = "";
            bool IsActive = false;

            bool IsFound = clsUsersDAL.GetUserByPersonID(ref UserID, PersonID, ref UserName, ref Password, ref IsActive);

            if (IsFound)
            {
                return new clsUser(UserID, UserID, UserName, Password, IsActive);
            }
            else
            { 
                return null;
            }
        }

        public static DataTable GetSecretUsers() 
        {
            return clsUsersDAL.GetSecretUsers();
        }
    }
}
