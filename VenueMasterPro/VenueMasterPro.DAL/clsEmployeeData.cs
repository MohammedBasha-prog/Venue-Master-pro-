using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VenueMasterPro.DAL
{
    public class clsEmployeeData
    {
        public static DataTable GetAllEmployees(bool onlyActive = false)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Employees_GetAll", connection))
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
                    clsEventLogger.LogError(ex, nameof(GetAllEmployees));
                    throw;
                }
            }

            return dt;
        }

        public static bool GetEmployeeByID(int employeeID, ref string firstName, ref string secondName,
            ref string thirdName, ref string lastName, ref string jobTitle, ref string department,
            ref string phone, ref decimal baseSalary, ref DateTime hireDate, ref bool isActive)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Employees_GetById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;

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
                            jobTitle = reader["JobTitle"].ToString();
                            department = reader["Department"].ToString();
                            phone = reader["Phone"].ToString();
                            baseSalary = Convert.ToDecimal(reader["BaseSalary"]);
                            hireDate = Convert.ToDateTime(reader["HireDate"]);
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(GetEmployeeByID));
                    isFound = false;
                }
            }

            return isFound;
        }

        public static int AddNewEmployee(string firstName, string secondName, string thirdName, string lastName,
            string jobTitle, string department, string phone, decimal baseSalary, DateTime hireDate, bool isActive)
        {
            int newEmployeeID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Employees_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName.Trim();
                command.Parameters.Add("@SecondName", SqlDbType.NVarChar, 50).Value = secondName.Trim();
                command.Parameters.Add("@ThirdName", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(thirdName) ? (object)DBNull.Value : thirdName.Trim();
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName.Trim();
                command.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100).Value = jobTitle.Trim();
                command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = department.Trim();
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = phone.Trim();
                command.Parameters.Add("@BaseSalary", SqlDbType.Decimal).Value = baseSalary;
                command.Parameters.Add("@HireDate", SqlDbType.Date).Value = hireDate.Date;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                SqlParameter outputIdParam = new SqlParameter("@NewEmployeeID", SqlDbType.Int)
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
                        newEmployeeID = Convert.ToInt32(outputIdParam.Value);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(AddNewEmployee));
                    throw;
                }
            }

            return newEmployeeID;
        }

        public static bool UpdateEmployee(int employeeID, string firstName, string secondName, string thirdName,
            string lastName, string jobTitle, string department, string phone, decimal baseSalary,
            DateTime hireDate, bool isActive)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Employees_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName.Trim();
                command.Parameters.Add("@SecondName", SqlDbType.NVarChar, 50).Value = secondName.Trim();
                command.Parameters.Add("@ThirdName", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(thirdName) ? (object)DBNull.Value : thirdName.Trim();
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName.Trim();
                command.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100).Value = jobTitle.Trim();
                command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = department.Trim();
                command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = phone.Trim();
                command.Parameters.Add("@BaseSalary", SqlDbType.Decimal).Value = baseSalary;
                command.Parameters.Add("@HireDate", SqlDbType.Date).Value = hireDate.Date;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                try
                {
                    connection.Open();

                    //الخاص بالمستخدم iD  هذا لا ارسال ال
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);
                    
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(UpdateEmployee));
                    throw;
                }
            }
        }

        // --مثل داله اضافه موظف جديد output ولبيس  select  لانه في السترود بروسيجر ترجع  ExecuteScalar هنا اخذنا البيانات من ال
        public static bool DeleteEmployee(int employeeID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Employees_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeID;

                try
                {
                    connection.Open();

                    //الخاص بالمستخدم iD  هذا لا ارسال ال
                    clsDbSessionHelper.ApplyCurrentUserContext(connection);
                   
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        rowsAffected = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(DeleteEmployee));
                    throw;
                }
            }

            return rowsAffected > 0;
        }


        public static DataTable GetAvailableEmployeesForUser(int includeEmployeeID = -1)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Employees_GetAvailableForUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IncludeEmployeeID", SqlDbType.Int).Value = includeEmployeeID;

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
                    clsEventLogger.LogError(ex, nameof(GetAvailableEmployeesForUser));
                    throw;
                }
            }

            return dt;
        }
    }
}