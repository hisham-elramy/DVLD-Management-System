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
    public class clsApplicationDAL
    {

        public static bool GetApplicationByID(int AppID, ref int AppPersonID,
            ref DateTime AppDate, ref int AppTypeID, ref byte AppStatus, 
            ref DateTime LastStatusDate, ref decimal PaidFees, ref int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM Applications
                                 WHERE ApplicationID = @AppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@AppID", AppID);

                    Connection.Open();

                    SqlDataReader Reader = Command.ExecuteReader();

                    if (Reader.Read())
                    {
                        AppPersonID = (int)Reader["ApplicantPersonID"];
                        AppDate = (DateTime)Reader["ApplicationDate"];
                        AppTypeID = (int)Reader["ApplicationTypeID"];
                        AppStatus = (byte)Reader["ApplicationStatus"];
                        LastStatusDate = (DateTime)Reader["LastStatusDate"];
                        PaidFees = (decimal)Reader["PaidFees"];
                        CreatedByUserID = (int)Reader["CreatedByUserID"];

                        return true;
                    }
                }
            }

            return false;
        }


        public static int AddNewApplication(int AppPersonID,
            DateTime AppDate, int AppTypeID, byte AppStatus,
            DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"INSERT INTO Applications (ApplicantPersonID, ApplicationDate, 
                                 ApplicationTypeID, ApplicationStatus, LastStatusDate, 
                                 PaidFees, CreatedByUserID)
    
                                 VALUES (@ApplicationPersonID, @ApplicationDate, 
                                 @ApplicationTypeID, @ApplicationStatus, @LastStatusDate, 
                                 @PaidFees, @CreatedByUserID)

                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationPersonID", AppPersonID);
                    Command.Parameters.AddWithValue("@ApplicationDate", AppDate);
                    Command.Parameters.AddWithValue("@ApplicationTypeID", AppTypeID);
                    Command.Parameters.AddWithValue("@ApplicationStatus", AppStatus);
                    Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int AppID)) 
                    {
                        return AppID;
                    }
                }
            }

            return -1;
        }

        public static bool UpdateApplication(int AppID, int AppPersonID,
            DateTime AppDate, int AppTypeID, byte AppStatus,
            DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"UPDATE Applications
                                 SET ApplicantPersonID = @AppPersonID,
                                     ApplicationDate = @AppDate,
                                     ApplicationTypeID = @AppTypeID,
                                     ApplicationStatus = @AppStatus,
                                     LastStatusDate = @LastStatusDate,
                                     PaidFees = @PaidFees,
                                     CreatedByUserID = @CreatedByUserID

                                 WHERE ApplicationID = @AppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@AppID", AppID);
                    Command.Parameters.AddWithValue("@AppPersonID", AppPersonID);
                    Command.Parameters.AddWithValue("@AppDate", AppDate);
                    Command.Parameters.AddWithValue("@AppTypeID", AppTypeID);
                    Command.Parameters.AddWithValue("@AppStatus", AppStatus);
                    Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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


        public static DataTable GetAllApplications() 
        {
            DataTable dtAllApplications = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Applications";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows)
                        {
                            dtAllApplications.Load(Reader);
                        }
                    }
                }
            }

            return dtAllApplications;
        }

        public static bool DeleteApplication(int AppID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"DELETE FROM Applications WHERE ApplicationID = @AppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@AppID", AppID);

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

        public static bool IsApplicationExist(int AppID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT Found = 1 FROM Applications 
                                 WHERE ApplicationID = @AppID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@AppID", AppID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static int GetActiveApplicationID(int PersonID, int ApplicationTypeID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT ApplicationID FROM Applications
                                 WHERE ApplicantPersonID = @ApplicationPersonID AND
                                       ApplicationTypeID = @ApplicationTypeID AND
                                       ApplicationStatus = 1";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationPersonID", PersonID);
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int AppID))
                    {
                        return AppID;
                    }
                }
            }

            return -1;
        }

        public static bool IsPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT Found = 1 FROM Applications 
                                 WHERE ApplicantPersonID = @ApplicationPersonID AND
                                       ApplicationTypeID = @ApplicationTypeID AND
                                       ApplicationStatus = 1";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationPersonID", PersonID);
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int AppID)) 
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, int ApplicationTypeID, int LicenseClassID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT ActiveApplicationID = Applications.ApplicationID FROM Applications
                                 INNER JOIN LocalDrivingLicenseApplications LDLApp
                                     ON Applications.ApplicationID = LDLApp.ApplicationID
                                 WHERE ApplicantPersonID = @ApplicationPersonID AND
                                       ApplicationTypeID = @ApplicationTypeID AND
                                       LDLApp.LicenseClassID = @LicenseClassID AND
                                       ApplicationStatus = 1";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationPersonID", PersonID);
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int AppID))
                    {
                        return AppID;
                    }
                }
            }

            return -1;
        }

        public static bool UpdateStatus(int ApplicationID, short NewStatus) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE Applications 
                                     SET ApplicationStatus = @ApplicationStatus
                                 WHERE ApplicationID = @ApplicationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@ApplicationStatus", NewStatus);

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


    }
}
