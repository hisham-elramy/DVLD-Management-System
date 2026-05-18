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
    public class clsDetainedLicense
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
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
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public clsUser ReleasedByUser 
        {
            get 
            {
                return clsUser.Find(ReleasedByUserID);
            }
            set
            { 
                ReleasedByUserID = value.UserID;
            }
        }
        public int ReleaseApplicationID { get; set; }

        public clsDetainedLicense()
        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = DateTime.Now;
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;

            Mode = enMode.AddNew;
        }

        private clsDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate, 
            decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate,
            int ReleasedByUserID ,int ReleaseApplicationID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;

            Mode = enMode.Update;
        }

        private bool _AddNewDetainedLicense() 
        {
            this.DetainID = clsDetainedLicenseDAL.AddNewDetainedLicense(this.LicenseID, 
                this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased,
                this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);

            return (this.DetainID != -1);
        }

        private bool _UpdateDetainedLicense() 
        {
            return clsDetainedLicenseDAL.UpdateDetainedLicens(this.DetainID, this.LicenseID,
                this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased,
                this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
        }

        public bool Save() 
        {
            switch (Mode) 
            {
                case enMode.AddNew:

                    if (_AddNewDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateDetainedLicense();
            }

            return false;
        }

        public static clsDetainedLicense FindByID(int DetainID) 
        {
            int LicenseID = -1;
            DateTime DetainDate = DateTime.Now;
            decimal FineFees = 0;
            int CreatedByUserID = -1;
            bool IsReleased = false;
            DateTime ReleaseDate = DateTime.Now;
            int ReleasedByUserID = -1;
            int ReleaseApplicationID = -1;

            if (clsDetainedLicenseDAL.GetDetainedLicenseByID(DetainID, ref LicenseID,
                ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate,
                ref ReleasedByUserID, ref ReleaseApplicationID)) 
            {
                return new clsDetainedLicense(DetainID, LicenseID,
                DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate,
                ReleasedByUserID, ReleaseApplicationID);
            }

            return null;
        }

        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {
            int DetainID = -1;
            DateTime DetainDate = DateTime.Now;
            decimal FineFees = 0;
            int CreatedByUserID = -1;
            bool IsReleased = false;
            DateTime ReleaseDate = DateTime.Now;
            int ReleasedByUserID = -1;
            int ReleaseApplicationID = -1;

            if (clsDetainedLicenseDAL.GetDetainedLicenseByLicenseID(ref DetainID, LicenseID,
                ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate,
                ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainID, LicenseID,
                DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate,
                ReleasedByUserID, ReleaseApplicationID);
            }

            return null;
        }

        public static DataTable GetAllDetainedLicenses() 
        {
            return clsDetainedLicenseDAL.GetAllDetainedLicenses();
        }

        public bool ReleaseDetailedLicense(int ReleasedByUserID,
            int ReleaseApplicationID) 
        {
            return clsDetainedLicenseDAL.ReleaseDetainedLicense(this.DetainID, ReleasedByUserID, ReleaseApplicationID);
        }

        public static bool IsLicenseDetained(int LicenseID) 
        {
            return clsDetainedLicenseDAL.IsLicenseDetained(LicenseID);
        }

    }
}
