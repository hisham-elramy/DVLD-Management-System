using DVLD_Business;
using DVLD_DataAccess;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPerson
    {

        public enum enMode { NewPerson = 0, Update = 1 };
        public enMode Mode = enMode.NewPerson;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; } 
        public string LastName { get; set; }

        public string FullName 
        { 
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }
        }
        public DateTime DateOfBirth { get; set; }
        public int Gender { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int CountryID { get; set; }
        private string _ImagePath { get; set; }

        public string ImagePath 
        {
            get { return _ImagePath; } 
            set { _ImagePath = value; } 
        }

        public clsCountry CountryInfo { get; set; }

        public clsPerson()
        {
            Mode = enMode.NewPerson;
            PersonID = -1;
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gender = -1;
            Address = "";
            Phone = "";
            Email = "";
            CountryID = -1;
            ImagePath = "";
        }

        private clsPerson(int personID, string nationalNo, string firstName, string secondName, string thirdName,
                          string lastName, DateTime dateOfBirth, int gender, string address, string phone,
                           string email, int countryID, string imagePath, enMode mode) 
        {
            Mode = mode;
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Address = address;
            Phone = phone;
            Email = email;
            CountryID = countryID;
            ImagePath = imagePath;
            CountryInfo = clsCountry.Find(countryID);
        }

        private bool _AddNewPerson() 
        {
            int PersonID = clsPeopleDAL.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
                                             this.LastName, this.DateOfBirth, this.Gender, this.Address,
                                             this.Phone, this.Email, this.CountryID, this.ImagePath);

            return (PersonID != -1);
        }

        private bool _UpdatePerson() 
        {
            return (clsPeopleDAL.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
                                             this.LastName, this.DateOfBirth, this.Gender, this.Address,
                                             this.Phone, this.Email, this.CountryID, this.ImagePath));
        }

        public static bool DeletePerson(int PersonID) 
        {
            return clsPeopleDAL.DeletePerson(PersonID);
        }

        public bool Save() 
        {
            try
            {

                switch (Mode)
                {
                    case enMode.NewPerson:
                        {
                            if (_AddNewPerson())
                            {
                                Mode = enMode.Update;
                                return true;
                            }
                            else
                            {
                                Console.WriteLine("Error With Adding");
                                return false;
                            }
                        }
                    case enMode.Update:
                        {
                            return _UpdatePerson();
                        }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return false;
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPeopleDAL.IsPersonExist(PersonID);
        }

        public static bool IsPersonExist(string NationalNo) 
        {
            return clsPeopleDAL.IsPersonExist(NationalNo);
        }

        public static clsPerson Find(int PersonID) 
        {
            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gender = -1;
            string Address = "";
            string Phone = "";
            string Email = "";
            int CountryID = -1;
            string ImagePath = "";

            if (clsPeopleDAL.GetPersonByID(PersonID, ref NationalNo, ref FirstName, ref SecondName,
                                                   ref ThirdName, ref LastName, ref DateOfBirth, ref Gender,
                                                   ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                                     DateOfBirth, Gender, Address, Phone, Email, CountryID, ImagePath, enMode.Update);
            }

            return null;
        }

        public static clsPerson Find(string NationalNo)
        {
            int PersonID = -1;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gender = 0;
            string Address = "";
            string Phone = "";
            string Email = "";
            int CountryID = -1;
            string ImagePath = "";

            if (clsPeopleDAL.GetPersonByNationalNo(ref PersonID, NationalNo, ref FirstName, ref SecondName,
                                                   ref ThirdName, ref LastName, ref DateOfBirth, ref Gender,
                                                   ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                                     DateOfBirth, Gender, Address, Phone, Email, CountryID, ImagePath, enMode.Update);
            }

            return null;
        }

 
        public static DataTable GetAllPeople() 
        {
            return clsPeopleDAL.GetAllPeople();
        }


    }
}
