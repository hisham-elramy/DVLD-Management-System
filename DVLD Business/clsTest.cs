using DVLD_DataAccess;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTest
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointmentInfo 
        {
            get
            {
                return clsTestAppointment.Find(TestAppointmentID);
            }
            set
            {
                TestAppointmentID = value.TestAppointmentID;
            }
        }

        public bool TestResult { get; set; }
        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUser 
        {
            get
            {
                return clsUser.Find(CreatedByUserID);
            }
            set
            {
                CreatedByUserID = value.UserID;
            }
        }

        public clsTest() 
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestAppointmentInfo = new clsTestAppointment();
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;
            this.CreatedByUser = new clsUser();

            Mode = enMode.AddNew;
        }

        private clsTest(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID) 
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestAppointmentInfo = clsTestAppointment.Find(TestAppointmentID);
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUser = clsUser.Find(CreatedByUserID);

            Mode = enMode.Update;
        }

        private bool _AddNewTest() 
        {
            this.TestID = clsTestDAL.AddNewTest(this.TestAppointmentID, this.TestResult,
                this.Notes, this.CreatedByUserID);

            return (this.TestID != -1);
        }

        private bool _UpdateNewTest() 
        {
            bool IsFound = clsTestDAL.UpdateTest(this.TestID, this.TestAppointmentID,
                this.TestResult, this.Notes, this.CreatedByUserID);

            return (IsFound);
        }

        public bool Save() 
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateNewTest();
            }

            return false;
        }

        public static clsTest Find(int TestID)
        {
            int TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;

            bool IsFound = clsTestDAL.GetTestByID(TestID, ref TestAppointmentID, ref TestResult,
                ref Notes, ref CreatedByUserID);

            if (IsFound) 
            {
                return new clsTest(TestID,TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }

            return null;
        }

        public static clsTest GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonID, clsTestType.enTestType TestTypeID, int LicenseClassID) 
        {
            int TestID = -1;
            int TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;

            bool IsFound = clsTestDAL.GetLastTestByPersonAndTestTypeAndLicenseClass(PersonID, (int)TestTypeID,
                LicenseClassID, ref TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID);

            if (IsFound) 
            {
                return new clsTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }

            return null;
        }

        public static DataTable GetAllTests()
        {
            return clsTestDAL.GetAllTests();
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID) 
        {
            return clsTestDAL.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            return (GetPassedTestCount(LocalDrivingLicenseApplicationID) == 3);
        }
    }
}
