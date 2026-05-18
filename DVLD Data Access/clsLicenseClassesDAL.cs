using DVLD_DataAccess;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLicenseClassesDAL
    {

        public static bool GetLicenseClassByID(int ClassID, ref string ClassName, 
            ref string ClassDescription, ref byte MinimumAllowedAge, 
            ref byte DefaultValidityLength, ref decimal ClassFees) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM LicenseClasses WHERE LicenseClassID = @ClassID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@ClassID", ClassID);
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.Read())
                        {
                            ClassName = Reader["ClassName"].ToString();
                            ClassDescription = Reader["ClassDescription"].ToString();
                            MinimumAllowedAge = (byte)Reader["MinimumAllowedAge"];
                            DefaultValidityLength = (byte)Reader["DefaultValidityLength"];
                            ClassFees = (decimal)Reader["ClassFees"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static bool GetLicenseClassByName(ref int ClassID, string ClassName,
            ref string ClassDescription, ref byte MinimumAllowedAge,
            ref byte DefaultValidityLength, ref decimal ClassFees)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM LicenseClasses WHERE ClassName = @ClassName";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ClassName", ClassName);
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            ClassID = (int)Reader["LicenseClassID"];
                            ClassDescription = Reader["ClassDescription"].ToString();
                            MinimumAllowedAge = (byte)Reader["MinimumAllowedAge"];
                            DefaultValidityLength = (byte)Reader["DefaultValidityLength"];
                            ClassFees = (decimal)Reader["ClassFees"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }


        public static int AddNewLicenseClass(string ClassName,
            string ClassDescription, byte MinimumAllowedAge,
            byte DefaultValidityLength, decimal ClassFees)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO LicenseClasses (ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees)
                                 VALUES (@ClassName, @ClassDescription, @MinimumAllowedAge, @DefaultValidityLength, @ClassFees)
    
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@ClassName", ClassName);
                    Command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
                    Command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
                    Command.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
                    Command.Parameters.AddWithValue("@ClassFees", ClassFees);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int ClassID)) 
                    {
                        return ClassID;
                    }
                }
            }

            return -1;
        }


        public static bool UpdateLicenseClass(int ClassID, string ClassName,
            string ClassDescription, byte MinimumAllowedAge,
            byte DefaultValidityLength, decimal ClassFees)
        {

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE LicenseClasses
                                 SET ClassName = @ClassName,
                                     ClassDescription = @ClassDescription,
                                     MinimumAllowedAge = @MinimumAllowedAge,
                                     DefaultValidityLength = @DefaultValidityLength,
                                     ClassFees = @ClassFees
            
                                 WHERE LicenseClassID = @ClassID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ClassID", ClassID);
                    Command.Parameters.AddWithValue("@ClassName", ClassName);
                    Command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
                    Command.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
                    Command.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
                    Command.Parameters.AddWithValue("@ClassFees", ClassFees);

                    Connection.Open();

                    int AffectedRows = Command.ExecuteNonQuery();

                    if (AffectedRows > 0) 
                    {
                        return true;
                    }
                }
            }

            return false;
        
        }

        public static DataTable GetAllLicenseClasses() 
        {
            DataTable dtAllLicenseClasses = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM LicenseClasses";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows)
                        {
                            dtAllLicenseClasses.Load(Reader);
                        }
                    }
                }
            }

            return dtAllLicenseClasses;
        }
    }
}
