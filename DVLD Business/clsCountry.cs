using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DVLD_Business;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsCountry
    {

        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public clsCountry()
        {
            CountryID = -1;
            CountryName = "";
        }

        private clsCountry(int countryID, string countryName)
        {
            CountryID = countryID;
            CountryName = countryName;
        }

        public static clsCountry Find(int CountryID)
        {
            string CountryName = "";

            if (clsCountriesDAL.GetCountryByID(CountryID, ref CountryName))
            {
                return (new clsCountry(CountryID, CountryName));
            }

            return null;
        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1;

            if (clsCountriesDAL.GetCountryByName(ref CountryID, CountryName))
            {
                return (new clsCountry(CountryID, CountryName));
            }

            return null;
        }

        public static DataTable GetAllCountries() 
        {
            return (clsCountriesDAL.GetAllCountries());
        }


    }
}
