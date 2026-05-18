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
    public class clsDetainedLicenseDAL
    {
        
        public static int AddNewDetainedLicense(int LicenseID, DateTime DetainDate,
            decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate,
            int ReleasedByUserID, int ReleaseApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO DetainedLicenses (LicenseID, DetainDate, FineFees,
                                 CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID)

                                 VALUES (@LicenseID, @DetainDate, @FineFees, @CreatedByUserID, 
                                 @IsReleased, @ReleaseDate, @ReleasedByUserID, @ReleaseApplicationID)

                                 SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    Command.Parameters.AddWithValue("@DetainDate", DetainDate);
                    Command.Parameters.AddWithValue("@FineFees", FineFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    Command.Parameters.AddWithValue("@IsReleased", IsReleased);

                    if (ReleaseDate != null)
                        Command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                    else
                        Command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);

                    if (ReleasedByUserID != -1)
                        Command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                    else
                        Command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);

                    if (ReleaseApplicationID != -1)
                        Command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                    else
                        Command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);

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

        public static bool UpdateDetainedLicens(int DetainID, int LicenseID, DateTime DetainDate,
            decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate,
            int ReleasedByUserID, int ReleaseApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE DetainedLicenses 
                                 SET LicenseID = @LicenseID, 
                                     DetainDate = @DetainDate, 
                                     FineFees = @FineFees, 
                                     CreatedByUserID = @CreatedByUserID, 
                                     IsReleased = @IsReleased,
                                     ReleaseDate = @ReleaseDate,
                                     ReleaseByUserID = @ReleaseByUserID,    
                                     ReleaseApplicationID = @ReleaseApplicationID

                                 WHERE DetainID = @DetainID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@DetainID", DetainID);
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    Command.Parameters.AddWithValue("@DetainDate", DetainDate);
                    Command.Parameters.AddWithValue("@FineFees", FineFees);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    Command.Parameters.AddWithValue("@IsReleased", IsReleased);

                    if (ReleaseDate != null)
                        Command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                    else
                        Command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);

                    if (ReleasedByUserID != -1)
                        Command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                    else
                        Command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);

                    if (ReleaseApplicationID != -1)
                        Command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                    else
                        Command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);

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

        public static bool GetDetainedLicenseByID(int DetainID, ref int LicenseID, ref DateTime DetainDate,
            ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate,
            ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM DetainedLicenses
                                 WHERE DetainID = @DetainID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@DetainID", DetainID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            LicenseID = (int)Reader["LicenseID"];
                            DetainDate = (DateTime)Reader["DetainDate"];
                            FineFees = (decimal)Reader["FineFees"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                            IsReleased = (bool)Reader["IsReleased"];

                            if (Reader["ReleaseDate"] != DBNull.Value)
                                ReleaseDate = (DateTime)Reader["ReleaseDate"];
                            else
                                ReleaseDate = DateTime.Now;

                            if (Reader["ReleasedByUserID"] != DBNull.Value)
                                ReleasedByUserID = (int)Reader["ReleasedByUserID"];
                            else
                                ReleasedByUserID = -1;

                            if (Reader["ReleaseApplicationID"] != DBNull.Value)
                                ReleaseApplicationID = (int)Reader["ReleaseApplicationID"];
                            else
                                ReleaseApplicationID = -1;

                            return true;

                        }
                    }
                }

                return false;
            }
        }

        public static bool GetDetainedLicenseByLicenseID(ref int DetainID, int LicenseID, ref DateTime DetainDate,
            ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate,
            ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM DetainedLicenses
                                 WHERE LicenseID = @LicenseID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DetainID = (int)Reader["DetainID"];
                            DetainDate = (DateTime)Reader["DetainDate"];
                            FineFees = (decimal)Reader["FineFees"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                            IsReleased = (bool)Reader["IsReleased"];

                            if (Reader["ReleaseDate"] != DBNull.Value)
                                ReleaseDate = (DateTime)Reader["ReleaseDate"];
                            else
                                ReleaseDate = DateTime.Now;

                            if (Reader["ReleasedByUserID"] != DBNull.Value)
                                ReleasedByUserID = (int)Reader["ReleasedByUserID"];
                            else
                                ReleasedByUserID = -1;

                            if (Reader["ReleaseApplicationID"] != DBNull.Value)
                                ReleaseApplicationID = (int)Reader["ReleaseApplicationID"];
                            else
                                ReleaseApplicationID = -1;

                            return true;

                        }
                    }
                }

                return false;
            }
        }

        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dtDetainedLicenses = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM DetainedLicenses";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows)
                        {
                            dtDetainedLicenses.Load(Reader);
                        }
                    }
                }
            }

            return dtDetainedLicenses;
        }

        public static bool ReleaseDetainedLicense(int DetainID,
            int ReleasedByUserID, int ReleaseApplicationID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE DetainedLicenses
                                 SET ReleasedByUserID = @ReleasedByUserID,
                                     ReleaseApplicationID = @ReleaseApplicationID,
                                     IsReleased = 1

                                 WHERE DetainID = @DetainID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                    Command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                    Command.Parameters.AddWithValue("@DetainID", DetainID);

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

        public static bool IsLicenseDetained(int LicenseID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT 1 FROM DetainedLicenses
                                 WHERE LicenseID = @LicenseID AND
                                       IsReleased = 0";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null) 
                    {
                        int IsDetained = Convert.ToInt32(Result);

                        return IsDetained == 1;
                    }
                }
            }

            return false;
        }


    }
}
