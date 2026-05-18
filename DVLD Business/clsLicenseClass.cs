using DVLD_DataAccess;
using DVLD_Business;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicenseClass
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int LicenseClassID { get; set; }

        public string ClassName { get; set; }

        public string ClassDescription { get; set; }

        public byte MinimumAllowedAge { get; set; }

        public byte DefaultValidityLength { get; set; }

        public decimal ClassFees { get; set; }

        public clsLicenseClass() 
        {
            LicenseClassID = -1;
            ClassName = "";
            ClassDescription = "";
            MinimumAllowedAge = 0;
            DefaultValidityLength = 0;
            ClassFees = -1;

            Mode = enMode.AddNew;
        }

        private clsLicenseClass(int licenseClassID, string className, 
            string classDescription, byte minimumAllowedAge, byte defaultValidityLength, decimal classFees) 
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFees = classFees;

            Mode = enMode.Update;
        }


        private bool _AddNewLicenseClass() 
        {
            int ClassID = clsLicenseClassesDAL.AddNewLicenseClass(this.ClassName, this.ClassDescription,
                this.MinimumAllowedAge, this.DefaultValidityLength, this.ClassFees);

            return (ClassID != -1);
        }

        private bool _UpdateLicenseClass() 
        {
            return clsLicenseClassesDAL.UpdateLicenseClass(this.LicenseClassID, this.ClassName, this.ClassName,
                this.MinimumAllowedAge, this.DefaultValidityLength, this.ClassFees);
        }

        public bool Save() 
        {
            switch (Mode) 
            {
                case enMode.AddNew:

                    if (_AddNewLicenseClass())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicenseClass();
            }

            return false;
        }

        public static clsLicenseClass Find(int ClassID) 
        {
            string ClassName = "";
            string ClassDescription = "";
            byte MinimumAllowedAge = 0;
            byte DefaultValidityLength = 0;
            decimal ClassFees = -1;

            if (clsLicenseClassesDAL.GetLicenseClassByID(ClassID, ref ClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees)) 
            {
                return new clsLicenseClass(ClassID, ClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFees);
            }

            return null;
        }

        public static clsLicenseClass Find(string ClassName)
        {
            int ClassID = -1;
            string ClassDescription = "";
            byte MinimumAllowedAge = 0;
            byte DefaultValidityLength = 0;
            decimal ClassFees = -1;

            if (clsLicenseClassesDAL.GetLicenseClassByName(ref ClassID, ClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
            {
                return new clsLicenseClass(ClassID, ClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFees);
            }

            return null;
        }

        public static DataTable GetAllLicenseClasses() 
        {
            return clsLicenseClassesDAL.GetAllLicenseClasses();
        }


    }
}
