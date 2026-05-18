using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLocalDrivingLicenseApplicationDAL
    {

        public static int AddNewLocalDrivingLicenseApplication(int AppID, int LicenseClassID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"INSERT INTO LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
                                 VALUES (@AppID, @LicenseClassID)

                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@AppID", AppID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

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

        public static bool UpdateLocalDrivingLicenseApplication(int LDLAppID, int AppID, int LicenseClassID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"UPDATE LocalDrivingLicenseApplications
                                 SET ApplicationID = @AppID,
                                     LicenseClassID = @LicenseClassID

                                 WHERE LocalDrivingLicenseApplication = @LDLAppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                    Command.Parameters.AddWithValue("@AppID", AppID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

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

        public static bool GetLocalDrivingLicenseApplicationByID(int LDLAppID, ref int AppID, ref int LicenseClassID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM LocalDrivingLicenseApplications
                                 WHERE LocalDrivingLicenseApplicationID = @LDLAppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LDLAppID", LDLAppID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            AppID = (int)Reader["ApplicationID"];
                            LicenseClassID = (int)Reader["LicenseClassID"];
                        }

                        return true;
                    }
                }
            }

            return false;
        }

        public static bool GetLocalDrivingLicenseApplicationByApplicationID(ref int LDLAppID, int AppID, ref int LicenseClassID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM LocalDrivingLicenseApplications
                                 WHERE ApplicationID = @ApplicationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("ApplicationID", AppID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            LDLAppID = (int)Reader["LocalDrivingLicenseApplication"];
                            LicenseClassID = (int)Reader["LicenseClassID"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dtAllLocalDrivingLicenseApplications = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT LDLApps.LocalDrivingLicenseApplicationID,
                        	    LC.ClassName, P.NationalNo, FullName = 
                        	    (
                        	 		 P.FirstName + ' ' + P.SecondName + ' ' + IsNULL(P.ThirdName + ' ', '') + P.LastName
                        	    ),
                        	    Apps.ApplicationDate, PassedTests = 
                        	    (
                        			 SELECT COUNT(*) FROM Tests T
                        			 INNER JOIN TestAppointments TApp
                        				 ON TApp.TestAppointmentID = T.TestAppointmentID
                        			 WHERE (T.TestResult = 1 AND 
                        			 LDLApps.LocalDrivingLicenseApplicationID = TApp.LocalDrivingLicenseApplicationID)
                        	    ), Status = 
                        	    (
                        			 CASE
                        				 WHEN ApplicationStatus = 1 THEN 'New'
                        				 WHEN ApplicationStatus = 2 THEN 'Cancelled'
                        				 WHEN ApplicationStatus = 3 THEN 'Completed'
                        			 END
                        	    )
                             FROM LocalDrivingLicenseApplications LDLApps
                             INNER JOIN LicenseClasses LC
                        	    ON LDLApps.LicenseClassID = LC.LicenseClassID
                             INNER JOIN Applications Apps
                        	    ON Apps.ApplicationID = LDLApps.ApplicationID
                             INNER JOIN People P
                        	    ON P.PersonID = Apps.ApplicantPersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows) 
                        {
                            dtAllLocalDrivingLicenseApplications.Load(Reader);
                        }
                    }
                }
            }

            return dtAllLocalDrivingLicenseApplications;
        }

        public static bool DeleteLocalDrivingLicenseApplication(int LDLAppID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"DELETE FROM LocalDrivingLicenseApplications
                                 WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLAppID);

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

        public static bool DoesPassTestType(int LDLAppID, int TestTypeID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT TOP 1 T.TestResult
                                 FROM LocalDrivingLicenseApplications LDLApp
                                 INNER JOIN TestAppointments TApp
                                     ON LDLApp.LocalDrivingLicenseApplicationID = TApp.LocalDrivingLicenseApplicationID
                                 INNER JOIN Tests T
                                     ON T.TestAppointmentID = TApp.TestAppointmentID
                                 WHERE LDLApp.LocalDrivingLicenseApplicationID = @LDLAppID AND 
                                       TApp.TestTypeID = @TestTypeID
                                       ORDER BY TApp.TestAppointmentID DESC";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && Result != DBNull.Value)
                    {
                        int ID = Convert.ToInt32(Result);
                        return ID == 1;
                    }
                }
            }

            return false;
        }

        public static bool DoesAttendTestType(int LDLAppID, int TestTypeID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT TOP 1 Found = 1 FROM TestAppointments TApp
                                 INNER JOIN LocalDrivingLicenseApplications LDLApp
                                     ON TApp.LocalDrivingLicenseApplicationID = LDLApp.LocalDrivingLicenseApplicationID
                                 INNER JOIN Tests T
                                     ON T.TestAppointmentID = TApp.TestAppointmentID
                                 WHERE TApp.TestTypeID = @TestTypeID AND 
                                       LDLApp.LocalDrivingLicenseApplicationID = @LDLAppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestTypeID" ,TestTypeID);
                    Command.Parameters.AddWithValue("@LDLAppID", LDLAppID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int Attend)) 
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static byte TotalTriesPerTest(int LDLAppID, int TestTypeID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT COUNT(T.TestID) FROM TestAppointments TApp
                                 INNER JOIN Tests T
                                 ON T.TestAppointmentID = TApp.TestAppointmentID
                                 INNER JOIN LocalDrivingLicenseApplications LDLApp
                                 ON TApp.LocalDrivingLicenseApplicationID = LDLApp.LocalDrivingLicenseApplicationID
                                 WHERE LDLApp.LocalDrivingLicenseApplicationID = @LDLAppID AND
                                 	   TApp.TestTypeID = @TestTypeID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("LDLAppID", LDLAppID);
                    Command.Parameters.AddWithValue("TestTypeID", TestTypeID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && byte.TryParse(Result.ToString(), out byte Tries)) 
                    {
                        return Tries;
                    }
                }
            }

            return 0;
        }

        public static bool IsThereAnActiveScheduledTest(int LDLAppID, int TestTypeID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT TOP 1 Found = 1 FROM LocalDrivingLicenseApplications LDLApp
                                 INNER JOIN TestAppointments TApp
                                 ON TApp.LocalDrivingLicenseApplicationID = LDLApp.LocalDrivingLicenseApplicationID
                                 WHERE (LDLApp.LocalDrivingLicenseApplicationID = @LDLAppID 
                                 AND TApp.TestTypeID = @TestTypeID AND TApp.IsLocked = 0)";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int Active)) 
                    {
                        return true;
                    }
                }
            }

            return false;
        }



    }
}
