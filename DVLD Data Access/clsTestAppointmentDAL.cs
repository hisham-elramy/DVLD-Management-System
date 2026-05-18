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
    public class clsTestAppointmentDAL
    {

        public static int AddNewTestAppointment(int TestTypeID,
            int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
            decimal PaidFees, int CreatedByUserID, bool IsLocked, 
            int RetakeTestApplicationID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO TestAppointments(TestTypeID, LocalDrivingLicenseApplicationID, 
                                              AppointmentDate, PaidFees, CreatedByUserID,
                                              IsLocked, RetakeTestApplicationID)
                                 VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, 
                                              @AppointmentDate, @PaidFees, @CreatedByUserID,
                                              @IsLocked, @RetakeTestApplicationID)

                                 SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    Command.Parameters.AddWithValue("@IsLocked", IsLocked);

                    if (RetakeTestApplicationID != -1)
                        Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
                    else
                        Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);


                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int TestAppointmentID))
                    {
                        return TestAppointmentID;
                    }
                }
            }

            return -1;
        }

        public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID,
            int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
            decimal PaidFees, int CreatedByUserID, bool IsLocked,
            int RetakeTestApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE TestAppointments
                                 SET TestTypeID = @TestTypeID,
                                     LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID, 
                                     AppointmentDate = @AppointmentDate,
                                     PaidFees = @PaidFees, 
                                     CreatedByUserID = @CreatedByUserID,
                                     IsLocked = @IsLocked,
                                     RetakeTestApplicationID = @RetakeTestApplicationID

                                 WHERE TestAppointmentID = @TestAppointmentID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    Command.Parameters.AddWithValue("@IsLocked", IsLocked);

                    if (RetakeTestApplicationID != -1)
                        Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
                    else
                        Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);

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

        public static bool GetLastTestAppointment(ref int TestAppointmentID, 
            int TestTypeID, int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate,
            ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked,
            ref int RetakeTestApplicationID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT TOP 1 * FROM TestAppointments 
                                 WHERE TestTypeID = @TestTypeID AND 
                                       LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                                 ORDER BY TestAppointmentID DESC";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            TestAppointmentID = (int)Reader["TestAppointmentID"];
                            AppointmentDate = (DateTime)Reader["AppointmentDate"];
                            PaidFees = (decimal)Reader["PaidFees"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                            IsLocked = (bool)Reader["IsLocked"];
                            if (Reader["RetakeTestApplicationID"] != DBNull.Value)
                                RetakeTestApplicationID = (int)Reader["RetakeTestApplicationID"];
                            else
                                RetakeTestApplicationID = -1;

                            return true;
                        }
                    }
                }
            }

            return false;
        }


        public static bool GetTestAppointmentByID(int TestAppointmentID, ref int TestTypeID,
            ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate,
            ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked,
            ref int RetakeTestApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM TestAppointments
                                 WHERE TestAppointmentID = @TestAppointmentID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            TestTypeID = (int)Reader["TestTypeID"];
                            LocalDrivingLicenseApplicationID = (int)Reader["LocalDrivingLicenseApplicationID"];
                            AppointmentDate = (DateTime)Reader["AppointmentDate"];
                            PaidFees = (decimal)Reader["PaidFees"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                            IsLocked = (bool)Reader["IsLocked"];

                            if (Reader["RetakeTestApplicationID"] != DBNull.Value)
                                RetakeTestApplicationID = (int)Reader["RetakeTestApplicationID"];
                            else
                                RetakeTestApplicationID = -1;
                                
                            return true;
                        }
                    }
                }
            }

            return false;
        }


        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID) 
        {
            DataTable dtAppointments = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT TestAppointmentID, AppointmentDate, PaidFees, IsLocked FROM TestAppointments
                                 WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID AND
                                       TestTypeID = @TestTypeID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                    Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows) 
                        {
                            dtAppointments.Load(Reader);
                        }
                    }
                }
            }

            return dtAppointments;
        }

        public static DataTable GetAllTestAppointments() 
        {
            DataTable dtTestAppointments = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM TestAppointments";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows) 
                        {
                            dtTestAppointments.Load(Reader);
                        }
                    }
                }
            }

            return dtTestAppointments;
        }


        public static int GetTestID(int TestAppointmentID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT TestID FROM Tests
                                 WHERE TestAppointmentID = @TestAppointmentID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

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





    }
}
