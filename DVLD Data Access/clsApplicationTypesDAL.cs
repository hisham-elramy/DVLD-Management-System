using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Deployment.Internal;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsApplicationTypesDAL
    {

        public static bool UpdateApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, decimal ApplicationFees)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"UPDATE ApplicationTypes
                                 SET ApplicationTypeTitle = @ApplicationTypeTitle,
                                     ApplicationFees = @ApllicationFees
                                 WHERE ApplicationTypeID = @ApplicationTypeID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                    Command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
                    Command.Parameters.AddWithValue("@ApllicationFees", ApplicationFees);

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

        public static int AddNewApplicationType(string ApplicationTypeTitle, decimal ApplicationFees)
        {
            int ApplicationTypeID = -1;

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {

                string Query = @"Insert Into ApplicationTypes (ApplicationTypeTitle,ApplicationFees)
                            Values (@ApplicationTypeTitle,@ApplicationFees)
                            
                            SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(Query, Connection))
                {

                    command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
                    command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

                    Connection.Open();

                    object Result = command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int ID))
                    {
                        ApplicationTypeID = ID;
                    }
                }
            }

            return ApplicationTypeID;
        }

        public static bool GetApplicationTypeByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref decimal ApplicationFees) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT * FROM ApplicationTypes
                                 WHERE ApplicationTypeID = @ApplicationTypeID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.Read())
                        {
                            ApplicationTypeTitle = Reader["ApplicationTypeTitle"].ToString();
                            ApplicationFees = (decimal)Reader["ApplicationFees"];

                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static DataTable GetAllApplicationTypes() 
        {
            DataTable ApplicationTypes = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM ApplicationTypes";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader()) 
                    {
                        if (Reader.HasRows)
                        {
                            ApplicationTypes.Load(Reader);
                        }
                    }
                }
            }
            return ApplicationTypes;
        }
    }
}
