using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DVLD_DataAccess
{
    public class clsPeopleDAL
    {

        public static int AddNewPerson(string NationalNo, string FirstName,
                          string SecondName, string ThirdName, string LastName,
                          DateTime DateOfBirth, int Gender, string Address,
                          string Phone, string Email, int CountryID, string ImagePath)
        {

            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {

                string Query = @"INSERT INTO People (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
                             VALUES (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gender, @Address, @Phone, @Email, @CountryID, @ImagePath)
                                
                             SELECT SCOPE_IDENTITY()";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    Command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    Command.Parameters.AddWithValue("@FirstName", FirstName);
                    Command.Parameters.AddWithValue("@SecondName", SecondName);
                    Command.Parameters.AddWithValue("@LastName", LastName);
                    Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    Command.Parameters.AddWithValue("@Gender", Gender);
                    Command.Parameters.AddWithValue("@Address", Address);
                    Command.Parameters.AddWithValue("@Phone", Phone);
                    Command.Parameters.AddWithValue("@CountryID", CountryID);

                    if (!string.IsNullOrEmpty(ThirdName))
                        Command.Parameters.AddWithValue("@ThirdName", ThirdName);
                    else
                        Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

                    if (!string.IsNullOrEmpty(Email))
                        Command.Parameters.AddWithValue("@Email", Email);
                    else
                        Command.Parameters.AddWithValue("@Email", DBNull.Value);

                    if (!string.IsNullOrEmpty(ImagePath))
                        Command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    else
                        Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    Connection.Open();

                    object Result = Command.ExecuteScalar();

                    if (Result != null && int.TryParse(Result.ToString(), out int PersonID))
                    {
                        return PersonID;
                    }
                }

            }
            return -1;
        }


        public static bool UpdatePerson(int PersonID, string NationalNo, string FirstName,
                                  string SecondName, string ThirdName, string LastName,
                                  DateTime DateOfBirth, int Gender, string Address,
                                  string Phone, string Email, int CountryID, string ImagePath)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {

                string Query = @"UPDATE People 
                                SET NationalNo  = @NationalNo,
                                FirstName   = @FirstName,
                                SecondName  = @SecondName,
                                ThirdName   = @ThirdName,
                                LastName    = @LastName,
                                DateOfBirth = @DateOfBirth,
                                Gendor      = @Gender, 
                                Address     = @Address, 
                                Phone       = @Phone, 
                                Email       = @Email, 
                                NationalityCountryID = @CountryID,
                                ImagePath   = @ImagePath
                             WHERE PersonID = @PersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    Command.Parameters.AddWithValue("@FirstName", FirstName);
                    Command.Parameters.AddWithValue("@SecondName", SecondName);
                    Command.Parameters.AddWithValue("@LastName", LastName);
                    Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    Command.Parameters.AddWithValue("@Gender", Gender);
                    Command.Parameters.AddWithValue("@Address", Address);
                    Command.Parameters.AddWithValue("@Phone", Phone);
                    Command.Parameters.AddWithValue("@CountryID", CountryID);

                    if (!string.IsNullOrEmpty(ThirdName))
                        Command.Parameters.AddWithValue("@ThirdName", ThirdName);
                    else
                        Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

                    if (!string.IsNullOrEmpty(Email))
                        Command.Parameters.AddWithValue("@Email", Email);
                    else
                        Command.Parameters.AddWithValue("@Email", DBNull.Value);

                    if (!string.IsNullOrEmpty(ImagePath))
                        Command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    else
                        Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    Connection.Open();

                    int AffectedRows = Command.ExecuteNonQuery();

                    if (AffectedRows > 0)
                        return true;
                   
                }
            }
            return false;
        }

        public static bool DeletePerson(int PersonID)
        {
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {

                string Query = @"DELETE FROM People
                                 WHERE PersonID = @PersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Connection.Open();

                    int AffectedRows = Command.ExecuteNonQuery();

                    if (AffectedRows > 0)
                        return true;
                }
            }
            return false;
        }

        public static bool IsPersonExist(int PersonID)
        {
            bool Exist = false;
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {

                string Query = @"SELECT 1 FROM People 
                                 WHERE PersonID = @PersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows)
                        {
                            Exist = true;
                        }
                    }
                }
            }
            return Exist;
        }

        public static bool IsPersonExist(string NationalNo) 
        {
            bool Exist = false;
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT 1 FROM People 
                                 WHERE NationalNo = @NationalNo";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@NationalNo", NationalNo);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.HasRows)
                            Exist = true;
                    }
                }
    
            }
            return Exist;
        }

        public static bool GetPersonByID(int PersonID, ref string NationalNo, ref string FirstName,
                                  ref string SecondName, ref string ThirdName, ref string LastName,
                                  ref DateTime DateOfBirth, ref int Gender, ref string Address,
                                  ref string Phone, ref string Email, ref int CountryID, ref string ImagePath) 
        {
            bool Exist = false;
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT * FROM People
                                 WHERE PersonID = @PersonID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            NationalNo = Reader["NationalNo"].ToString();
                            FirstName = Reader["FirstName"].ToString();
                            SecondName = Reader["SecondName"].ToString();
                            LastName = Reader["LastName"].ToString();
                            DateOfBirth = (DateTime)Reader["DateOfBirth"];
                            Gender = int.Parse( Reader["Gendor"].ToString());
                            Address = Reader["Address"].ToString();
                            Phone = Reader["Phone"].ToString();
                            CountryID = (int)Reader["NationalityCountryID"];

                            if (!string.IsNullOrEmpty(Reader["ThirdName"].ToString()))
                                ThirdName = Reader["ThirdName"].ToString();
                            else
                                ThirdName = null;

                            if (!string.IsNullOrEmpty(Reader["Email"].ToString()))
                                Email = Reader["Email"].ToString();
                            else
                                Email = null;
                            
                            if (!string.IsNullOrEmpty(Reader["ImagePath"].ToString()))
                                ImagePath = Reader["ImagePath"].ToString();
                            else
                                ImagePath = null;

                                Exist = true;
                        }
                    }
                }

            }
            return Exist;
        }

        public static bool GetPersonByNationalNo(ref int PersonID, string NationalNo, ref string FirstName,
                                  ref string SecondName, ref string ThirdName, ref string LastName,
                                  ref DateTime DateOfBirth, ref int Gender, ref string Address,
                                  ref string Phone, ref string Email, ref int CountryID, ref string ImagePath)
        {
            bool Exist = false;
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {

                string Query = @"SELECT * FROM People
                                 WHERE NationalNo = @NationalNo";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@NationalNo", NationalNo);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            PersonID = (int)Reader["PersonID"];
                            FirstName = Reader["FirstName"].ToString();
                            SecondName = Reader["SecondName"].ToString();
                            LastName = Reader["LastName"].ToString();
                            DateOfBirth = (DateTime)Reader["DateOfBirth"];
                            Gender = (byte)Reader["Gendor"];
                            Address = Reader["Address"].ToString();
                            Phone = Reader["Phone"].ToString();
                            CountryID = (int)Reader["NationalityCountryID"];

                            if (!string.IsNullOrEmpty(Reader["ThirdName"].ToString()))
                                ThirdName = Reader["ThirdName"].ToString();
                            else
                                ThirdName = null;

                            if (!string.IsNullOrEmpty(Reader["Email"].ToString()))
                                Email = Reader["Email"].ToString();
                            else
                                Email = null;

                            if (!string.IsNullOrEmpty(Reader["ImagePath"].ToString()))
                                ImagePath = Reader["ImagePath"].ToString();
                            else
                                ImagePath = null;


                            Exist = true;
                        }
                    }
                }
        
            }
            return Exist;
        }


        public static DataTable GetAllPeople() 
        {
            DataTable People = new DataTable();
            using (SqlConnection Connection = new SqlConnection(clsConnectionSettings.Connection))
            {
                string Query = @"SELECT PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender = 
                                 CASE 
                                    WHEN Gendor = 0 THEN 'Male'
                                    WHEN Gendor = 1 THEN 'Female'
                                 END, Address, Phone, Email, Countries.CountryName, ImagePath
                                 FROM People INNER JOIN Countries
                                 ON People.NationalityCountryID = Countries.CountryID;";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    { 

                        if (Reader.HasRows)
                        {
                            People.Load(Reader);
                        }
                    }
                }
                
            }
            return People;
        }


    }
}
