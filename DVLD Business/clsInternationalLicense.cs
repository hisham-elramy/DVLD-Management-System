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
    public class clsInternationalLicense : clsApplication
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public clsDriver Driver
        {
            get
            { 
                return clsDriver.FindByID(DriverID);
            }
            set
            { 
                DriverID = value.DriverID;
            }
        }
        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }

        public clsInternationalLicense() 
        {
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        private clsInternationalLicense(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
           int ApplicaitionTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
           decimal PaidFees, int CreatedByUserID, int InternationalLicenseID, int DriverID, 
           int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive)
        {
            base.ApplicationID = ApplicationID;
            base.ApplicantPersonID = ApplicantPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = ApplicationStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees = PaidFees;
            base.CreatedByUserID = CreatedByUserID;

            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;


            Mode = enMode.Update;
        }


        private bool _AddNewInternationalLicense() 
        {
            this.InternationalLicenseID = clsInternationalLicenseDAL.AddNewInternationalLicense(this.ApplicationID, 
                this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, 
                this.IsActive, this.CreatedByUserID);

            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateInternationalLicense()
        {
            return clsInternationalLicenseDAL.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID,
                this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, 
                this.ExpirationDate, this.IsActive, this.CreatedByUserID);
        }

        public bool Save() 
        {
            base.Mode = (clsApplication.enMode)Mode;
            
            if (!base.Save())
            { 
                return false;
            }

            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateInternationalLicense();
            }

            return false;
        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int IssuedUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;

            if (clsInternationalLicenseDAL.GetInternationalLicenseByID(InternationalLicenseID,
                ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, 
                ref ExpirationDate, ref IsActive, ref CreatedByUserID))
            {

                clsApplication Application = clsApplication.Find(ApplicationID);

                return new clsInternationalLicense(Application.ApplicationID,
                Application.ApplicantPersonID, Application.ApplicationDate, 
                Application.ApplicationTypeID, Application.ApplicationStatus,
                Application.LastStatusDate, Application.PaidFees, Application.CreatedByUserID,
                InternationalLicenseID, DriverID, IssuedUsingLocalLicenseID, IssueDate, 
                ExpirationDate, IsActive);
            }

            return null;
        }

        public static DataTable GetAllInternationalLicenses() 
        {
            return clsInternationalLicenseDAL.GetAllInternationalLicenses();
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseDAL.GetDriverInternationalLicenses(DriverID);
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseDAL.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }



    }
}
