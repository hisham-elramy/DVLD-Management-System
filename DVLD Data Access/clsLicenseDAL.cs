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
    public class clsLicenseDAL
    {

        public static int AddNewLicense(int ApplicationID, int DriverID, 
            int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate, 
            string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO Licenses (ApplicationID, DriverID, 
                                 LicenseClass, IssueDate, ExpirationDate, Notes, 
                                 PaidFees, IsActive, IssueReason, CreatedByUserID)

                                 VALUES(@ApplicationID, @DriverID, 
                                 @LicenseClass, @IssueDate, @ExpirationDate, @Notes, 
                                 @PaidFees, @IsActive, @IssueReason, @CreatedByUserID)

                                 SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@DriverID", DriverID);
                    Command.Parameters.AddWithValue("@LicenseClass", LicenseClassID);
                    Command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

                    if (!string.IsNullOrEmpty(Notes))
                        Command.Parameters.AddWithValue("@Notes", Notes);
                    else
                        Command.Parameters.AddWithValue("@Notes", DBNull.Value);

                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@IsActive", IsActive);
                    Command.Parameters.AddWithValue("@IssueReason", IssueReason);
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

        public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID,
            int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate,
            string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"Update Licenses
                                 SET ApplicationID = @ApplicationID,
                                     DriverID = @DriverID, 
                                     LicenseClassID = @LicenseClassID,
                                     IssueDate = @IssueDate, 
                                     ExpirationDate = @ExpirationDate, 
                                     Notes = @Notes, 
                                     PaidFees = @PaidFees, 
                                     IsActive = @IsActive, 
                                     IssueReason = @IssueReason, 
                                     CreatedByUserID = @CreatedByUserID

                                 WHERE LicenseID = @LicenseID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                    Command.Parameters.AddWithValue("@DriverID", DriverID);
                    Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                    Command.Parameters.AddWithValue("@IssueDate", IssueDate);
                    Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

                    if (!string.IsNullOrEmpty(Notes))
                        Command.Parameters.AddWithValue("@Notes", Notes);
                    else
                        Command.Parameters.AddWithValue("@Notes", DBNull.Value);

                    Command.Parameters.AddWithValue("@PaidFees", PaidFees);
                    Command.Parameters.AddWithValue("@IsActive", IsActive);
                    Command.Parameters.AddWithValue("@IssueReason", IssueReason);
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

           
        public static bool GetLicenseByID(int LicenseID, ref int ApplicationID, ref int DriverID,
            ref int LicenseClassID, ref DateTime IssueDate, ref DateTime ExpirationDate,
            ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Licenses
                                 WHERE LicenseID = @LicenseID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read()) 
                        {
                            ApplicationID = (int)Reader["ApplicationID"];
                            DriverID = (int)Reader["DriverID"];
                            LicenseClassID = (int)Reader["LicenseClassID"];
                            IssueDate = (DateTime)Reader["IssueDate"];
                            ExpirationDate = (DateTime)Reader["ExpirationDate"];

                            if (Reader["Notes"] == DBNull.Value)
                            {
                                Notes = "";
                            }
                            else
                            {
                                Notes = Reader["Notes"].ToString();
                            }

                            PaidFees = (decimal)Reader["PaidFees"];
                            IsActive = (bool)Reader["IsActive"];
                            IssueReason = (byte)Reader["IssueReason"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static DataTable GetAllLicenses() 
        {
            DataTable dtLicenses = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Licenses";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows) 
                        {
                            dtLicenses.Load(Reader);
                        }
                    }
                }
            }

            return dtLicenses;
        }

        public static DataTable GetDriverLicenses(int DriverID) 
        {
            DataTable dtLicenses = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT L.LicenseID, L.ApplicationID, LC.ClassName, 
                                        L.IssueDate, L.ExpirationDate, L.IsActive
                                 FROM Licenses L
                                 INNER JOIN LicenseClasses LC
                                     ON L.LicenseClass = LC.LicenseClassID
                                 WHERE L.DriverID = @DriverID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@DriverID", DriverID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows) 
                        {
                            dtLicenses.Load(Reader);
                        }
                    }
                }
            }

            return dtLicenses;
        }

        public static int GetActiveLicenseIDByPerson(int PersonID, int LicenseClassID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT L.LicenseID FROM Licenses L
                                 INNER JOIN Drivers D
                                     ON L.DriverID = D.DriverID
                                 WHERE D.PersonID = @PersonID AND 
                                       L.LicenseClass = @LicenseClassID AND 
                                       L.IsActive = 1";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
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

        public static bool DeactivateLicense(int LicenseID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE Licenses
                                 SET IsActive = 0
                                 WHERE LicenseID = @LicenseID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);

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
