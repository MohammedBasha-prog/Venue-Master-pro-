using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VenueMasterPro.DAL
{
    public class clsUserData
    {
        public static DataTable GetAllUsers(bool onlyActive = false)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Users_GetAll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@OnlyActive", SqlDbType.Bit).Value = onlyActive;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dt.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(GetAllUsers));
                    throw;
                }
            }

            return dt;
        }

        public static bool GetUserByID(int userID, ref int employeeID, ref string fullName,
            ref string username, ref string passwordHash, ref int roleID, ref string roleName, ref bool isActive)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Users_GetById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            employeeID = Convert.ToInt32(reader["EmployeeID"]);
                            fullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : string.Empty;
                            username = reader["Username"].ToString();
                            passwordHash = reader["PasswordHash"].ToString();
                            roleID = Convert.ToInt32(reader["RoleID"]);
                            roleName = reader["RoleName"] != DBNull.Value ? reader["RoleName"].ToString() : string.Empty;
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(GetUserByID));
                    isFound = false;
                }
            }

            return isFound;
        }

        public static bool GetUserByUsername(string username, ref int userID, ref int employeeID,
            ref string fullName, ref string passwordHash, ref int roleID, ref string roleName, ref bool isActive)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Users_GetByUsername", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username.Trim();

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            userID = Convert.ToInt32(reader["UserID"]);
                            employeeID = Convert.ToInt32(reader["EmployeeID"]);
                            fullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : string.Empty;
                            username = reader["Username"].ToString();
                            passwordHash = reader["PasswordHash"].ToString();
                            roleID = Convert.ToInt32(reader["RoleID"]);
                            roleName = reader["RoleName"] != DBNull.Value ? reader["RoleName"].ToString() : string.Empty;
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(GetUserByUsername));
                    isFound = false;
                }
            }

            return isFound;
        }

        public static int AddNewUser(int employeeID, string username, string passwordHash, int roleID, bool isActive)
        {
            int newUserID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Users_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;
                command.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username.Trim();
                command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255).Value = passwordHash;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                SqlParameter outputIdParam = new SqlParameter("@NewUserID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                try
                {
                    connection.Open();
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);
                    command.ExecuteNonQuery();

                    if (outputIdParam.Value != null && outputIdParam.Value != DBNull.Value)
                        newUserID = Convert.ToInt32(outputIdParam.Value);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(AddNewUser));
                    throw;
                }
            }

            return newUserID;
        }

        public static bool UpdateUser(int userID, int employeeID, string username, string passwordHash, int roleID, bool isActive)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Users_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;
                command.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username.Trim();
                command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255).Value =
                    string.IsNullOrWhiteSpace(passwordHash) ? (object)DBNull.Value : passwordHash;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                try
                {
                    connection.Open();
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(UpdateUser));
                    throw;
                }
            }
        }

        public static bool DeleteUser(int userID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Users_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                try
                {
                    connection.Open();
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(DeleteUser));
                    throw;
                }
            }
        }

       
    }
}