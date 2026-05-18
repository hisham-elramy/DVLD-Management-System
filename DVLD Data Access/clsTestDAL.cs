using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsTestDAL
    {

        public static int AddNewTest(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                                 VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID)

                                 UPDATE TestAppointments
                                        SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID

                                 SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    Command.Parameters.AddWithValue("@TestResult", TestResult);
                   
                    if (!string.IsNullOrEmpty(Notes))
                        Command.Parameters.AddWithValue("@Notes", Notes);
                    else
                        Command.Parameters.AddWithValue("@Notes", DBNull.Value);

                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int TestID))
                    {
                        return TestID;
                    }
                }
            }

            return -1;
        }

        public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE Tests
                                 SET TestAppointmentID = @TestAppointmentID, 
                                     TestResult = @TestResult,
                                     Notes = @Notes, 
                                     CreatedByUserID = @CreatedByUserID

                                 WHERE TestID = @TestID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestID", TestID);
                    Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    Command.Parameters.AddWithValue("@TestResult", TestResult);
                    
                    if (!string.IsNullOrEmpty(Notes))
                        Command.Parameters.AddWithValue("@Notes", Notes);
                    else
                        Command.Parameters.AddWithValue("@Notes", DBNull.Value); Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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

        public static bool GetTestByID(int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Tests
                                 WHERE TestID = @TestID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@TestID", TestID);

                    Connection.Open()
                        ;
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            TestAppointmentID = (int)Reader["TestAppointmentID"];
                            TestResult = (bool)Reader["TestResult"];

                            if (Reader["Notes"] != DBNull.Value)
                                Notes = Reader["Notes"].ToString();
                            else
                                Notes = "";

                            CreatedByUserID = (int)Reader["CreatedByUserID"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }


        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass
            (int PersonID, int TestTypeID, int LicenseClassID, ref int TestID, ref int TestAppointmentID,
             ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT Top 1 T.TestID, T.TestAppointmentID, T.TestResult, T.Notes, T.CreatedByUserID FROM Tests T
                                 INNER JOIN TestAppointments TApp
                                     ON T.TestAppointmentID = TApp.TestAppointmentID
                                 INNER JOIN LocalDrivingLicenseApplications LDLApp
                                     ON TApp.LocalDrivingLicenseApplicationID = LDLApp.LocalDrivingLicenseApplicationID
                                 INNER JOIN Applications App
                                     ON LDLApp.ApplicationID = App.ApplicationID
                                 WHERE App.ApplicantPersonID = @PersonID AND 
                                       TApp.TestTypeID = @TestTypeID AND
                                       LDLApp.LicenseClassID = @LicenseClassID
                                 ORDER BY T.TestID DESC";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            TestID = (int)Reader["TestID"];
                            TestAppointmentID = (int)Reader["TestAppointmentID"];
                            TestResult = (bool)Reader["TestResult"];

                            if (Reader["Notes"] != DBNull.Value)
                                Notes = Reader["Notes"].ToString();
                            else
                                Notes = "";
                                
                            CreatedByUserID = (int)Reader["CreatedByUserID"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static DataTable GetAllTests()
        {
            DataTable dtTests = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM Tests";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows) 
                        {
                            dtTests.Load(Reader);
                        }
                    }
                }
            }

            return dtTests;
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT COUNT(T.TestID) AS PassedTests FROM Tests T
                                 INNER JOIN TestAppointments TApp
                                     ON T.TestAppointmentID = TApp.TestAppointmentID
                                 INNER JOIN LocalDrivingLicenseApplications LDLApp
                                     ON TApp.LocalDrivingLicenseApplicationID = LDLApp.LocalDrivingLicenseApplicationID
                                 WHERE T.TestResult = 1 AND
                                       LDLApp.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && byte.TryParse(Result.ToString(), out byte PassedTests))
                    {
                        return PassedTests;
                    }
                }
            }

            return 0;
        }


    }
}
