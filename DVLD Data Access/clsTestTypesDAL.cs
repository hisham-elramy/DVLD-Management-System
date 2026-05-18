using DVLD_DataAccess;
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
    public class clsTestTypesDAL
    {

        public static bool GetTestTypeByID(int TestTypeID, ref string TestTypeTitle, ref string TestTypeDescription, ref decimal TestTypeFees)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM TestTypes
                                 WHERE TestTypeID = @TestTypeID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.Read()) 
                        {
                            TestTypeTitle = Reader["TestTypeTitle"].ToString();
                            TestTypeDescription = Reader["TestTypeDescription"].ToString();
                            TestTypeFees = Convert.ToDecimal(Reader["TestTypeFees"]);

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static int AddNewTestType(string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO TestTypes (TestTypeTitle, TestTypeDescription, TestTypeFees)
                                 VALUES (@TestTypeTitle, @TestTypeDescription, @TestTypeFees)

                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
                    Command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
                    Command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int ID))
                    {
                        return ID;
                    }
                }
            }

            return -1;
        }

        public static bool UpdateTestType(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE TestTypes 
                                 SET TestTypeTitle = @TestTypeTitle,
                                     TestTypeDescription = @TestTypeDescription, 
                                     TestTypeFees = @TestTypeFees
                                 
                                 WHERE TestTypeID = @TestTypeID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    Command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
                    Command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
                    Command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);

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

        public static DataTable  GetAllTestTypes() 
        {
            DataTable dtAllTestTypes = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM TestTypes";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows)
                        {
                            dtAllTestTypes.Load(Reader);
                        }
                    } 
                }
            }

            return dtAllTestTypes;
        }

    }
}
