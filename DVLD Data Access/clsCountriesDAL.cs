using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsCountriesDAL
    {
        public static bool GetCountryByID(int CountryID, ref string CountryName) 
        {
            bool Exist = false;

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM Countries
                                 WHERE CountryID = @CountryID";

                Connection.Open();

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@CountryID", CountryID);

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.Read()) 
                        {
                            CountryName = Reader["CountryName"].ToString();

                            Exist = true;
                        }
                    }
                }
            }

            return Exist;
        }

        public static bool GetCountryByName(ref int CountryID, string CountryName)
        {
            bool Exist = false;

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Countries
                                 WHERE CountryName = @CountryName";

                Connection.Open();

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@CountryName", CountryName);

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            CountryID = (int)Reader["CountryID"];

                            Exist = true;
                        }
                    }
                }
            }

            return Exist;
        }

        public static DataTable GetAllCountries() 
        {
            DataTable Countries = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Countries";

                Connection.Open();

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows) 
                        {
                            Countries.Load(Reader);
                        }
                    }
                }
            }

            return Countries;
        }

        
    }
}
