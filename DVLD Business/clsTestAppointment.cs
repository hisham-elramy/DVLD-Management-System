using DVLD_DataAccess;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestAppointment
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public clsTestType.enTestType TestType 
        {
            get 
            {
                return (clsTestType.enTestType)TestTypeID;
            }
            set
            {
                TestTypeID = (int)value;
            }
        }
        public int LocalDrivingLicenseApplicationID { get; set; }

        public clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication 
        {
            get 
            {
                return clsLocalDrivingLicenseApplication.FindByID(LocalDrivingLicenseApplicationID);
            }

            set
            {
                LocalDrivingLicenseApplicationID = value.LocalDrivingLicenseApplicationID;
            }
        }

        public DateTime AppointmentDate { get; set; }

        public decimal PaidFees { get; set; }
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

        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }

        public int TestID { get { return _GetTestID(); } }
        public clsApplication RetakeTestApplication
        {
            get
            {
                return clsApplication.Find(RetakeTestApplicationID);
            }
            set
            {
                RetakeTestApplicationID = value.ApplicationID;
            }
        }

        public clsTestAppointment() 
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = -1;
            TestType = clsTestType.enTestType.VisionTest;
            this.LocalDrivingLicenseApplicationID = -1;
            this.LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.CreatedByUser = new clsUser();
            this.IsLocked = false;
            this.RetakeTestApplicationID = -1;
            this.RetakeTestApplication = new clsApplication();

            Mode = enMode.AddNew;
        }

        private clsTestAppointment(int TestAppointmentID, int TestTypeID,
            int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees,
            int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID) 
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            TestType = (clsTestType.enTestType) TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByID(LocalDrivingLicenseApplicationID);
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUser = clsUser.Find(CreatedByUserID);
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;

            Mode = enMode.Update;
        }

        private bool _AddNewTestAppointment() 
        {
            this.TestAppointmentID = clsTestAppointmentDAL.AddNewTestAppointment(this.TestTypeID,
                this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees,
                this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);

            return (this.TestAppointmentID != -1);
        }

        private bool _UpdateTestAppointment() 
        {
            bool IsUpdated = clsTestAppointmentDAL.UpdateTestAppointment(this.TestAppointmentID,
                this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate,
                this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);

            return (IsUpdated);
        }

        public bool Save() 
        {
            switch (Mode) 
            {
                case enMode.AddNew:

                    if (_AddNewTestAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTestAppointment();
            }

            return false;
        }

        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int TestTypeID = -1;
            int LocalDrivingLicenseApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;
            int RetakeTestApplicationID = -1;

            bool IsFound = clsTestAppointmentDAL.GetTestAppointmentByID(TestAppointmentID, 
                ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate,
                ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID);

            if (IsFound) 
            {
                return new clsTestAppointment(TestAppointmentID,
                TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static clsTestAppointment FindLastTestAppointment(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID) 
        {
            int TestAppointmentID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;
            int RetakeTestApplicationID = -1;

            bool IsFound = clsTestAppointmentDAL.GetLastTestAppointment(ref TestAppointmentID, 
                (int)TestTypeID, LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees,
                ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID);

            if (IsFound)
            {
                return new clsTestAppointment(TestAppointmentID,
                (int)TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static DataTable GetAllTestAppointments() 
        {
            return clsTestAppointment.GetAllTestAppointments();
        }

        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointment.GetApplicationTestAppointmentsPerTestType(this.LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID) 
        {
            return clsTestAppointmentDAL.GetApplicationTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public int _GetTestID() 
        {
            return clsTestAppointmentDAL.GetTestID(this.TestAppointmentID);
        }

    }
}
