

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
    public class clsApplication
    {

        public enum enApplicationType 
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5,
            NewInternationalLicense = 6, RetakeTest = 7
        }

        public enum enApplicationStatus 
        {
            New = 1, Cancelled = 2, Completed = 3
        }

        public enum enMode 
        {
            AddNew = 1, Update = 2 
        
        }
        public enMode Mode = enMode.AddNew;

        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public clsPerson PersonInfo 
        {
            get 
            {
                return clsPerson.Find(ApplicantPersonID);
            }

            set 
            {
                ApplicantPersonID = value.PersonID;
            } 
        }

        public DateTime ApplicationDate { get; set; }

        public string ApplicantFullName
        {
            get
            {
                return clsPerson.Find(ApplicantPersonID).FullName;
            }
        }

        public int ApplicationTypeID { get; set; }
        public clsApplicationType ApplicationTypeInfo 
        {
            get
            {
                return clsApplicationType.Find(ApplicationTypeID);
            }

            set 
            {
                ApplicationTypeID = value.ApplicationTypeID;
            }
        }

        public enApplicationStatus ApplicationStatus { get; set; }
        public string StatusText 
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }
        }

        public DateTime LastStatusDate { get; set; }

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

        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        private clsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
           int ApplicaitionTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
           decimal PaidFees, int CreatedByUserID) 
        {
            
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.PersonInfo = clsPerson.Find(ApplicantPersonID);
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicaitionTypeID;
            this.ApplicationTypeInfo = clsApplicationType.Find(ApplicaitionTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUser = clsUser.Find(CreatedByUserID);

            Mode = enMode.Update;
        }

        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationDAL.AddNewApplication(
                this.ApplicantPersonID, this.ApplicationDate,
                this.ApplicationTypeID, 
                (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, 
                this.CreatedByUserID);

            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplication() 
        {
            return (clsApplicationDAL.UpdateApplication(
                this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate,
                this.ApplicationTypeID, (byte)this.ApplicationStatus, 
                this.LastStatusDate, this.PaidFees, this.CreatedByUserID));
        }

        public bool Save()
        {
            switch (Mode) 
            {
                case enMode.AddNew:

                    if (_AddNewApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplication();
            }

            return false;
        }


        public static clsApplication Find(int ApplicationID) 
        {
            int ApplicationPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = -1;
            byte ApplicationStatus = 0;
            DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = 0;
            int CreatedByUserID = -1;

            if (clsApplicationDAL.GetApplicationByID(ApplicationID, ref ApplicationPersonID, 
                ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate,
                ref PaidFees, ref CreatedByUserID))
            {
                return (new clsApplication(ApplicationID, ApplicationPersonID, ApplicationDate,
                    ApplicationTypeID, (enApplicationStatus)ApplicationStatus,
                    LastStatusDate, PaidFees, CreatedByUserID));
            }

            return null;
        }

        public bool Cancel() 
        {
            return clsApplicationDAL.UpdateStatus(this.ApplicationID, 2);
        }

        public bool SetComplete() 
        {
            return clsApplicationDAL.UpdateStatus(this.ApplicantPersonID, 3);
        }

        public bool Delete()
        {
            return clsApplicationDAL.DeleteApplication(this.ApplicationID);
        }

        public static bool IsApplicationExist(int ApplicationID)
        {
            return clsApplicationDAL.IsApplicationExist(ApplicationID);
        }
        
        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID) 
        {
            return clsApplicationDAL.IsPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }
        
        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID) 
        {
            return clsApplicationDAL.IsPersonHaveActiveApplication(this.ApplicationID, ApplicationTypeID);
        }
        
        public int GetActiveApplicationID(clsApplication.enApplicationType ApplicationTypeID)
        {
            return clsApplicationDAL.GetActiveApplicationID(this.ApplicationID, (int)ApplicationTypeID);
        }
        
        public static int GetActiveApplicationID(int PersonID, clsApplication.enApplicationType ApplicationTypeID)
        {
            return clsApplicationDAL.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }
        
        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplication.enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationDAL.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }
        
    }
}
