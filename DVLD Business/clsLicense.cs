using DVLD_DataAccess;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicense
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
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClass LicenseClass
        {
            get
            {
                return clsLicenseClass.Find(LicenseClassID);
            }
            set
            {
                LicenseClassID = value.LicenseClassID;
            }
        }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get
            { 
                return GetIssuedReasonText(IssueReason);
            }
        }
        public clsDetainedLicense DetainedLicense { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsDetained
        {
            get
            {
                return clsDetainedLicense.IsLicenseDetained(this.LicenseID);
            }
            set
            { 
                clsDetainedLicense.FindByLicenseID(this.LicenseID);
            }
        }




        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = false;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID,
            DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees,
            bool IsActive, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClassID = LicenseClassID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            Mode = enMode.Update;
        }


        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseDAL.AddNewLicense(this.ApplicationID, this.DriverID,
                this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicenseDAL.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID,
                this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicense();
            }

            return false;
        }

        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool IsActive = false;
            byte IssueReason = 0;
            int CreatedByUserID = -1;

            if (clsLicenseDAL.GetLicenseByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClassID,
                ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason,
                ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID,
                IssueDate, ExpirationDate, Notes, PaidFees, IsActive, (enIssueReason)IssueReason,
                CreatedByUserID);
            }

            return null;
        }

        public static DataTable GetAllLicenses()
        {
            return clsLicenseDAL.GetAllLicenses();
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            return clsLicenseDAL.GetDriverLicenses(DriverID);
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return clsLicenseDAL.GetActiveLicenseIDByPerson(PersonID, LicenseClassID);
        }
 
        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClassID)
        {
            return (clsLicenseDAL.GetActiveLicenseIDByPerson(PersonID, LicenseClassID) != -1);
        }

        public bool DeactiveLicense()
        {
            return clsLicenseDAL.DeactivateLicense(this.LicenseID);
        }

        public bool IsLicenseExpired()
        {
            return this.ExpirationDate < DateTime.Now;
        }

        public static string GetIssuedReasonText(enIssueReason IssueReason)
        {
            switch (IssueReason) 
            {
                case enIssueReason.FirstTime:
                    return "First Time";

                case enIssueReason.LostReplacement:
                    return "Lost Replacement";

                case enIssueReason.DamagedReplacement:
                    return "DamagedReplacement";

                case enIssueReason.Renew:
                    return "Renew";
            }

            return "Unknown";
        }

        public int Detain(decimal FineFees, int CreatedByUserID)
        {
            clsDetainedLicense DetainedLicense = new clsDetainedLicense();
            DetainedLicense.LicenseID = this.LicenseID;
            DetainedLicense.DetainDate = DateTime.Now;
            DetainedLicense.FineFees = FineFees;
            DetainedLicense.CreatedByUserID = CreatedByUserID;

            if (DetainedLicense.Save())
            {
                return DetainedLicense.DetainID;
            }

            return -1;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            clsApplication Application = new clsApplication();
            Application.ApplicantPersonID = this.Driver.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.New;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = PaidFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (Application.Save())
            {
                ApplicationID = -1;
                return true;
            }

            ApplicationID = Application.ApplicationID;

            return this.DetainedLicense.ReleaseDetailedLicense(ReleasedByUserID, ApplicationID);
        }

        public clsLicense RenewLicense(string Notes, int CreatedByUserID) 
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.Driver.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = PaidFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense License = new clsLicense();
            License.ApplicationID = Application.ApplicationID;
            License.DriverID = this.DriverID;
            License.LicenseClassID = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClass.DefaultValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClass.ClassFees;
            License.IsActive = true;
            License.IssueReason = enIssueReason.Renew;
            License.CreatedByUserID = CreatedByUserID;

            if (!License.Save()) 
            {
                return null;
            }

            this.DeactiveLicense();

            return License;
        }

        public clsLicense Replace(enIssueReason IssueReason, int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.Driver.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (IssueReason == enIssueReason.DamagedReplacement) ?
                (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense :
                (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find(Application.ApplicationTypeID).ApplicationFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense License = new clsLicense();
            License.ApplicationID = Application.ApplicationID;
            License.DriverID = this.DriverID;
            License.LicenseClassID = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = this.ExpirationDate;
            License.Notes = this.Notes;
            License.PaidFees = 0;
            License.IsActive = true;
            License.IssueReason = IssueReason;
            License.CreatedByUserID = CreatedByUserID;

            if (!License.Save())
            {
                return null;
            }

            this.DeactiveLicense();

            return License;
        }

    }
}
