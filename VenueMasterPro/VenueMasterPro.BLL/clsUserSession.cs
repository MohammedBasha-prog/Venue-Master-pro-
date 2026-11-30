using VenueMasterPro.DAL;

namespace VenueMasterPro.BLL
{
    // كلاس الجلسة لإدارة المستخدم المسجل حالياً، ربط رقمه بقاعدة البيانات، والتحقق من الصلاحيات
    public static class clsUserSession
    {
        // 1. المستخدم الحالي (قراءة فقط من الخارج، والتعديل يتم فقط من داخل هذا الكلاس)
        public static clsUser CurrentUser { get; private set; }

        // 2. رقم المستخدم الحالي (يُرجع UserID للمستخدم المسجل، أو 1 كقيمة افتراضية عند عدم وجود مستخدم)
        public static int CurrentUserID
        {
            get
            {
                if (CurrentUser != null)
                    return CurrentUser.UserID;
                else
                    return 1;
            }
        }

        // 3. هل يوجد مستخدم مسجل دخوله حالياً؟ (يُرجع true إذا كان موجوداً، وfalse إذا كان فارغاً)
        public static bool IsLoggedIn
        {
            get
            {
                if (CurrentUser != null)
                    return true;
                else
                    return false;
            }
        }

        // 4. اسم الدور الوظيفي للمستخدم الحالي (أو نص فارغ إذا لم يسجل أحد الدخول)
        public static string RoleName
        {
            get
            {
                if (CurrentUser != null && CurrentUser.RoleName != null)
                    return CurrentUser.RoleName;
                else
                    return string.Empty;
            }
        }

        // دالة تسجيل الدخول: تحفظ المستخدم الحالي وتمرر رقمه إلى clsDbSessionHelper لتحديث SESSION_CONTEXT
        public static void Login(clsUser user)
        {
            CurrentUser = user;

            if (user != null && user.UserID > 0)
                clsDbSessionHelper.CurrentUserID = user.UserID;
            else
                clsDbSessionHelper.CurrentUserID = 1;
        }

        // دالة تسجيل الخروج: تفرغ المستخدم الحالي وتعيد رقم الجلسة الافتراضي إلى 1
        public static void Logout()
        {
            CurrentUser = null;
            clsDbSessionHelper.CurrentUserID = 1;
        }

        // دالة التحقق من الصلاحيات: تتحقق من حالة الحساب، ثم من دور مدير النظام، ثم من صلاحيات الدور في قاعدة البيانات
        public static bool HasPermission(string permissionCode)
        {
            // إذا لم يكن هناك مستخدم مسجل أو حسابه غير نشط فلا يملك أي صلاحية
            if (!IsLoggedIn || CurrentUser == null || !CurrentUser.IsActive)
                return false;

            // مدير النظام يُمنح جميع الصلاحيات تلقائياً
            if (string.Equals(RoleName, "Admin", System.StringComparison.OrdinalIgnoreCase) ||
                string.Equals(RoleName, "مدير النظام", System.StringComparison.OrdinalIgnoreCase))
                return true;

            // التحقق من الصلاحية المحددة عبر دالة HasPermission في clsUser
            return CurrentUser.HasPermission(permissionCode);
        }
    }
}