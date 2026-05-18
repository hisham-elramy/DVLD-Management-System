using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsUsersDAL
    {
        public static bool GetUserByID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Users 
                                 WHERE UserID = @UserID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            PersonID = int.Parse(Reader["PersonID"].ToString());
                            UserName = Reader["UserName"].ToString();
                            Password = Reader["Password"].ToString();
                            IsActive = Convert.ToBoolean(Reader["IsActive"]);

                            return true;
                        }
                    }
                }
                return false;
            }
        }

        public static bool GetUserByPersonID(ref int UserID, int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"Select * FROM Users
                                 WHERE PersonID = @PersonID";
                
                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read()) 
                        {
                            UserID = (int)Reader["UserID"];
                            UserName = Reader["UserName"].ToString();
                            Password = Reader["Password"].ToString();
                            IsActive = (bool)Reader["IsActive"];

                            return true;
                        }
                    }
                }
            }
            return false;
        }
       
        public static bool GetUserByUserNameAndPassword(ref int UserID, ref int PersonID, string UserName, string Password, ref bool IsActive)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM Users
                                 WHERE UserName = @UserName AND
                                       Password = @Password";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserName", UserName);
                    Command.Parameters.AddWithValue("@Password", Password);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            UserID = int.Parse(Reader["UserID"].ToString());
                            PersonID = int.Parse(Reader["PersonID"].ToString());
                            IsActive = Convert.ToBoolean(Reader["IsActive"].ToString());

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int UserID = -1;

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive)
                                 VALUES (@PersonID, @UserName, @Password, @IsActive)
                        
                                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@UserName", UserName);
                    Command.Parameters.AddWithValue("@Password", Password);
                    Command.Parameters.AddWithValue("@IsActive", IsActive);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out UserID))
                    {
                        return UserID;
                    }
                }
            }

            return UserID;
        }

        public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE Users
                                 SET PersonID = @PersonID,
                                     UserName = @UserName,
                                     Password = @Password,
                                     IsActive = @IsActive

                                 WHERE UserID = @UserID;";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@UserName", UserName);
                    Command.Parameters.AddWithValue("@Password", Password);
                    Command.Parameters.AddWithValue("@IsActive", IsActive);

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

        public static bool DeleteUser(int UserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"DELETE FROM Users 
                                 WHERE UserID = @UserID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserID", UserID);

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

        public static bool IsUserPerson(int PersonID) 
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT 1 FROM Users 
                                 WHERE PersonID = @PersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("PersonID", PersonID);

                    Connection.Open();
                    object Result = Command.ExecuteScalar();

                    if (Result != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsUserExist(int UserID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT 1 FROM Users 
                                 WHERE UserID = @UserID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();
                    if (Result != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool IsUserExist(string UserName)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT 1 FROM Users
                                 WHERE UserName = @UserName";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserName", UserName);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();
                    if (Result != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"UPDATE Users
                                 SET Password = @Password
                                 WHERE UserID = @UserID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@Password", NewPassword);

                    int RowsAffected = Command.ExecuteNonQuery();
                    
                    if (RowsAffected > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
 
        public static DataTable GetSecretUsers() 
        {
            DataTable Users = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection)) 
            {
                string Query = @"SELECT U.UserID, U.PersonID, FullName = 
                                 (	
                                 	P.FirstName + ' ' +
                                 	P.SecondName + ' ' +
                                 	CASE
                                 		WHEN P.ThirdName Is Not NULL THEN P.ThirdName + ' '
                                 		ELSE ''
                                 	END
                                 	+ P.LastName
                                 ), U.UserName, U.IsActive
                                 FROM Users U INNER JOIN People P
                                 ON U.PersonID = P.PersonID;";

                using (SqlCommand Command = new SqlCommand(Query, Connection)) 
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        Users.Load(Reader);
                    }
                }
            }
            return Users;
        }

    }
}
