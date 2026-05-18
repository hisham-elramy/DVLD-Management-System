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
    public class clsInternationalLicenseDAL
    {

        public static int AddNewInternationalLicense(int ApplicationID, int DriverID,
            int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, 
            bool IsActive, int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO InternationalLicenses (ApplicationID, DriverID,
                                 IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)

                                 VALUES (@ApplicationID, @DriverID, @IssuedUsingLocalLicenseID,
                                 @IssueDate, @ExpirationDate, @IsActive, @CreatedByUserID)

                                 SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@DriverID", DriverID);
                    Command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                    Command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    Command.Parameters.AddWithValue("@IsActive", IsActive);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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

        public static bool UpdateInternationalLicense(int InternationalLicenseID, int ApplicationID, 
            int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, 
            DateTime ExpirationDate, bool IsActive, int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"UPDATE InternationalLicenses
                                 SET ApplicationID = @ApplicationID, 
                                     DriverID = @DriverID,
                                     IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,
                                     IssueDate = @IssueDate,
                                     ExpirationDate = @ExpirationDate,
                                     IsActive = @IsActive,
                                     CreatedByUserID = @CreatedByUserID

                                 WHERE InternationalLicenseID = @InternationalLicenseID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@DriverID", DriverID);
                    Command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                    Command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                    Command.Parameters.AddWithValue("@IsActive", IsActive);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    int AffectedRows = Command.ExecuteNonQuery();

                    if (AffectedRows > 0) 
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool GetInternationalLicenseByID(int InternationalLicenseID, ref int ApplicationID,
            ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate,
            ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM InternationalLicenses
                                 WHERE InternationalLicenseID = @InternationalLicenseID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            ApplicationID = (int)Reader["ApplicationID"];
                            DriverID = (int)Reader["DriverID"];
                            IssuedUsingLocalLicenseID = (int)Reader["IssuedUsingLocalLicenseID"];
                            IssueDate = (DateTime)Reader["IssueDate"];
                            ExpirationDate = (DateTime)Reader["ExpirationDate"];
                            IsActive = (bool)Reader["IsActive"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static DataTable GetAllInternationalLicenses() 
        {
            DataTable dtInternationalLicenses = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM InternationalLicenses";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows)
                        { 
                            dtInternationalLicenses.Load(Reader);
                        }
                    }
                }
            }

            return dtInternationalLicenses;
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID) 
        {
            DataTable dtDriverLicenses = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM InternationalLicenses
                                 WHERE DriverID = @DriverID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@DriverID", DriverID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows)
                        {
                            dtDriverLicenses.Load(Reader);
                        }
                    }
                }
            }

            return dtDriverLicenses;
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT TOP 1 InternationalLicenseID FROM InternationalLicenses
                                 WHERE DriverID = @DriverID AND
                                       GetDate() between IssueDate and ExpirationDate AND
                                       IsActive = 1
                                 order by ExpirationDate Desc";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@DriverID", DriverID);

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

    }
}
