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
    public class clsDriverDAL
    {

        public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"INSERT INTO Drivers (PersonID, CreatedByUserID, CreatedDate)
                                             VALUES (@PersonID, @CreatedByUserID, @CreatedDate)

                                 SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    Command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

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

        public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"UPDATE Drivers
                                 SET PersonID = @PersonID,
                                     CreatedByUserID = @CreatedByUserID,
                                     CreatedDate = @CreatedDate
            
                                 WHERE DriverID = @DriverID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    Command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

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

        public static bool GetDriverByID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Drivers
                                 WHERE DriverID = @DriverID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@DriverID", DriverID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.Read())
                        {
                            PersonID = (int)Reader["PersonID"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                            CreatedDate = (DateTime)Reader["CreatedDate"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static bool GetDriverByPersonID(ref int DriverID, int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Drivers
                                 WHERE PersonID = @PersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.Read())
                        {
                            DriverID = (int)Reader["DriverID"];
                            CreatedByUserID = (int)Reader["CreatedByUserID"];
                            CreatedDate = (DateTime)Reader["CreatedDate"];

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static DataTable GetAllDrivers()
        {
            DataTable dtDrivers = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM Drivers";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows) 
                        {
                            dtDrivers.Load(Reader);
                        }
                    }
                }
            }

            return dtDrivers;
        }


    }
}
