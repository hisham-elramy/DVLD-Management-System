using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;
using DVLD_Business;

namespace DVLD_Business
{
    public class clsApplicationType
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ApplicationTypeID { get; set; }

        public string ApplicationTypeTitle { get; set; }

        public decimal ApplicationFees { get; set; }

        public clsApplicationType() 
        {
            ApplicationTypeID = -1;
            ApplicationTypeTitle = "";
            ApplicationFees = -1;

            Mode = enMode.AddNew;
        }

        private clsApplicationType(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            ApplicationTypeID = applicationTypeID;
            ApplicationTypeTitle = applicationTypeTitle;
            ApplicationFees = applicationFees;

            Mode = enMode.Update;
        }

        private bool _UpdateApplicationType() 
        {
            return clsApplicationTypesDAL.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }

        private bool _AddNewApplicationType() 
        {
            int ApplicationTypeID = clsApplicationTypesDAL.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationFees);
            
            return (ApplicationTypeID != -1);
        }

        public bool Save() 
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
            
                    return _UpdateApplicationType();
            }
            return false;
        }


        public static DataTable GetAllApplicationTypes() 
        {
            return clsApplicationTypesDAL.GetAllApplicationTypes();
        }

        public static clsApplicationType Find(int applicationTypeID)
        {
            string applicationTypeTitle = "";
            decimal applicationFees = -1;

            if (clsApplicationTypesDAL.GetApplicationTypeByID(applicationTypeID, ref applicationTypeTitle, ref applicationFees))
            {
                return new clsApplicationType(applicationTypeID, applicationTypeTitle, applicationFees);
            }

            return null;
        }


    }
}
