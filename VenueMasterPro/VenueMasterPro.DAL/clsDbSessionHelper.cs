using Microsoft.Data.SqlClient;

namespace VenueMasterPro.DAL
{
    // هذا الكلاس لا ارسال الايدي الخاص بالمستخدم للقاعده البينات لنخزنه في جدول التغيرات لوق 
    public static class clsDbSessionHelper
    {
        // نحدّث هذا الرقم عند تسجيل الدخول من شاشة Login
        public static int CurrentUserID { get; set; } = 1;

        public static void ApplyCurrentUserContext(SqlConnection connection)
        {
            if (connection == null || connection.State != System.Data.ConnectionState.Open)
                return;

            using (SqlCommand cmd = new SqlCommand("EXEC sys.sp_set_session_context @key, @value;", connection))
            {
                cmd.Parameters.AddWithValue("@key", "CurrentUserID");
                cmd.Parameters.AddWithValue("@value", CurrentUserID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}