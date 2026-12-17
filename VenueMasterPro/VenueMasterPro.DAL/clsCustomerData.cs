using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VenueMasterPro.DAL
{
    public class clsCustomerData
    {
        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Customers_GetAll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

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
                    clsEventLogger.LogError(ex, nameof(GetAllCustomers));
                    throw;
                }
            }

            return dt;
        }

        public static bool GetCustomerByID(int customerID, ref string firstName, ref string secondName,
            ref string thirdName, ref string lastName, ref string identityNumber,
            ref string phone, ref string address, ref DateTime createdDate)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Customers_GetByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            firstName = reader["FirstName"].ToString();
                            secondName = reader["SecondName"].ToString();
                            thirdName = reader["ThirdName"] != DBNull.Value ? reader["ThirdName"].ToString() : string.Empty;
                            lastName = reader["LastName"].ToString();
                            identityNumber = reader["IdentityNumber"] != DBNull.Value ? reader["IdentityNumber"].ToString() : string.Empty;
                            phone = reader["Phone"].ToString();
                            address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : string.Empty;
                            createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(GetCustomerByID));
                    isFound = false;
                }
            }

            return isFound;
        }

        public static int AddNewCustomer(string firstName, string secondName, string thirdName,
            string lastName, string identityNumber, string phone, string address)
        {
            int newCustomerID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Customers_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName.Trim();
                command.Parameters.Add("@SecondName", SqlDbType.NVarChar, 50).Value = secondName.Trim();
                command.Parameters.Add("@ThirdName", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(thirdName) ? (object)DBNull.Value : thirdName.Trim();
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName.Trim();
                command.Parameters.Add("@IdentityNumber", SqlDbType.VarChar, 50).Value =
                    string.IsNullOrWhiteSpace(identityNumber) ? (object)DBNull.Value : identityNumber.Trim();
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = phone.Trim();
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value =
                    string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address.Trim();

                SqlParameter outputIdParam = new SqlParameter("@NewCustomerID", SqlDbType.Int)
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
                        newCustomerID = Convert.ToInt32(outputIdParam.Value);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(AddNewCustomer));
                    throw;
                }
            }

            return newCustomerID;
        }

        public static bool UpdateCustomer(int customerID, string firstName, string secondName,
            string thirdName, string lastName, string identityNumber, string phone, string address)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Customers_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName.Trim();
                command.Parameters.Add("@SecondName", SqlDbType.NVarChar, 50).Value = secondName.Trim();
                command.Parameters.Add("@ThirdName", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(thirdName) ? (object)DBNull.Value : thirdName.Trim();
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName.Trim();
                command.Parameters.Add("@IdentityNumber", SqlDbType.VarChar, 50).Value =
                    string.IsNullOrWhiteSpace(identityNumber) ? (object)DBNull.Value : identityNumber.Trim();
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = phone.Trim();
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value =
                    string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address.Trim();

                try
                {
                    connection.Open();
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(UpdateCustomer));
                    throw;
                }
            }
        }

        public static bool DeleteCustomer(int customerID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Customers_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

                try
                {
                    connection.Open();
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);

                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        rowsAffected = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(DeleteCustomer));
                    throw;
                }
            }

            return rowsAffected > 0;
        }
    }
}