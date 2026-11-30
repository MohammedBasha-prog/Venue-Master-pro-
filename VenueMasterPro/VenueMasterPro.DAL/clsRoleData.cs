using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VenueMasterPro.DAL
{
    public class clsRoleData
    {
        public static DataTable GetAllRoles(bool onlyActive = false)
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Roles_GetAll", connection))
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
                    clsEventLogger.LogError(ex, nameof(GetAllRoles));
                    throw;
                }
            }
            return dt;
        }

        public static bool GetRoleByID(int roleID, ref string roleName, ref string description, ref bool isActive)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Roles_GetById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            roleName = reader["RoleName"].ToString();
                            description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : string.Empty;
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(GetRoleByID));
                    isFound = false;
                }
            }
            return isFound;
        }

        public static int AddNewRole(string roleName, string description, bool isActive)
        {
            int newRoleID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Roles_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@RoleName", SqlDbType.NVarChar, 100).Value = roleName;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value =
                    string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim();
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                SqlParameter outputIdParam = new SqlParameter("@NewRoleID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();

                    if (outputIdParam.Value != null && outputIdParam.Value != DBNull.Value)
                        newRoleID = Convert.ToInt32(outputIdParam.Value);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(AddNewRole));
                    throw;
                }
            }
            return newRoleID;
        }

        public static bool UpdateRole(int roleID, string roleName, string description, bool isActive)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Roles_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;
                command.Parameters.Add("@RoleName", SqlDbType.NVarChar, 100).Value = roleName;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value =
                    string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim();
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(UpdateRole));
                    throw;
                }
            }
        }

        public static bool DeleteRole(int roleID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_Roles_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                try
                {
                    connection.Open();
                    // sp_Roles_Delete يرجع SELECT @Affected AS RowsAffected
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        rowsAffected = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(DeleteRole));
                    throw;
                }
            }
            return rowsAffected > 0;
        }

        // ================= صلاحيات الدور (RolePermissions) =================

        /// <summary>
        /// يجلب مصفوفة الصلاحيات الخاصة بدور محدد (RoleID) عبر الإجراء المخزن sp_RolePermissions_GetByRoleID،
        /// غالباً لتعبئة جدول أو قائمة CheckBox توضح الصلاحيات الممنوحة وغير الممنوحة لهذا الدور.
        /// </summary>
        /// <param name="roleID">معرّف الدور الوظيفي المطلوب جلب صلاحياته.</param>
        /// <returns>جدول بيانات DataTable يحتوي على صفوف الصلاحيات وحالة ارتباطها بالدور.</returns>
        public static DataTable GetPermissionsMatrixForRole(int roleID)
        {
            DataTable dt = new DataTable();

            // إنشاء الاتصال والأمر داخل using لضمان تحرير الموارد تلقائياً حتى في حال حدوث استثناء
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_RolePermissions_GetByRoleID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // تمرير معامل RoleID بنوع صريح SqlDbType.Int لتجنب مشاكل تحويل الأنواع
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                try
                {
                    connection.Open();

                    // قراءة النتائج عبر SqlDataReader وتحميلها إلى DataTable إذا وُجدت صفوف
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dt.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    // تسجيل الخطأ في سجل الأحداث ثم إعادة رميه ليتم التعامل معه في الطبقات الأعلى
                    clsEventLogger.LogError(ex, nameof(GetPermissionsMatrixForRole));
                    throw;
                }
            }

            return dt;
        }

        /// <summary>
        /// يزامن (يحفظ/يحدّث/يحذف) كامل صلاحيات دور معين دفعة واحدة عبر الإجراء المخزن sp_RolePermissions_SyncForRole،
        /// وذلك بإرسال أرقام الصلاحيات المختارة كنص مفصول بفواصل (مثل "1,3,5").
        /// </summary>
        /// <param name="roleID">معرّف الدور الوظيفي المراد مزامنة صلاحياته.</param>
        /// <param name="commaSeparatedPermissionIDs">سلسلة أرقام الصلاحيات المفصولة بفاصلة، أو فارغة/Null لإزالة جميع الصلاحيات عن الدور.</param>
        /// <returns>يرجع true عند نجاح تنفيذ المزامنة في قاعدة البيانات.</returns>
        public static bool SyncRolePermissions(int roleID, string commaSeparatedPermissionIDs)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_RolePermissions_SyncForRole", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                // إذا كانت القائمة فارغة أو مسافات فقط نرسل DBNull.Value ليعرف الـ Stored Procedure أنه لا توجد صلاحيات محددة
                command.Parameters.Add("@PermissionIDs", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrWhiteSpace(commaSeparatedPermissionIDs)
                        ? (object)DBNull.Value
                        : commaSeparatedPermissionIDs.Trim();

                try
                {
                    connection.Open();

                    // تنفيذ الإجراء المخزن دون توقع إرجاع جدول بيانات
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(SyncRolePermissions));
                    throw;
                }
            }
        }

        /// <summary>
        /// يتحقق مما إذا كان دور معين يمتلك صلاحية برمجية محددة (مثل "USERS_ADD")
        /// عبر استدعاء الدالة القياسية في SQL Server: dbo.fn_RoleHasPermission.
        /// </summary>
        /// <param name="roleID">معرّف الدور الوظيفي.</param>
        /// <param name="permissionCode">الكود البرمجي الفريد للصلاحية.</param>
        /// <returns>يرجع true إذا كان الدور يملك الصلاحية، وfalse خلاف ذلك.</returns>
        public static bool RoleHasPermission(int roleID, string permissionCode)
        {
            bool hasPermission = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            // استدعاء Scalar Function في SQL Server يتطلب CommandType.Text مع SELECT dbo.اسم_الدالة(...)
            using (SqlCommand command = new SqlCommand("SELECT dbo.fn_RoleHasPermission(@RoleID, @PermissionCode)", connection))
            {
                command.CommandType = CommandType.Text;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;
                command.Parameters.Add("@PermissionCode", SqlDbType.NVarChar, 100).Value = permissionCode;

                try
                {
                    connection.Open();

                    // ExecuteScalar يُرجع قيمة واحدة (العمود الأول في الصف الأول)
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        hasPermission = Convert.ToBoolean(result);
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, nameof(RoleHasPermission));
                    throw;
                }
            }

            return hasPermission;
        }
    }
}