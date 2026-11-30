using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using VenueMasterPro.DAL;

namespace VenueMasterPro.BLL
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 }

        private enMode _mode;

        public int UserID { get; private set; }
        public int EmployeeID { get; set; }
        public string FullName { get; private set; }
        public string Username { get; set; }
        public string PasswordHash { get; private set; }
        public int RoleID { get; set; }
        public string RoleName { get; private set; }
        public bool IsActive { get; set; }

        public clsUser()
        {
            UserID = -1;
            EmployeeID = -1;
            FullName = string.Empty;
            Username = string.Empty;
            PasswordHash = string.Empty;
            RoleID = -1;
            RoleName = string.Empty;
            IsActive = true;
            _mode = enMode.AddNew;
        }

        private clsUser(int userID, int employeeID, string fullName, string username,
            string passwordHash, int roleID, string roleName, bool isActive)
        {
            UserID = userID;
            EmployeeID = employeeID;
            FullName = fullName;
            Username = username;
            PasswordHash = passwordHash;
            RoleID = roleID;
            RoleName = roleName;
            IsActive = isActive;
            _mode = enMode.Update;
        }

        public void SetPlainPassword(string plainPassword)
        {
            if (!string.IsNullOrWhiteSpace(plainPassword))
            {
                PasswordHash = ComputeSha256(plainPassword);
            }
        }

        public static string ComputeSha256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public static DataTable GetAllUsers(bool onlyActive = false)
        {
            return clsUserData.GetAllUsers(onlyActive);
        }

        public static clsUser Find(int userID)
        {
            int employeeID = -1;
            string fullName = string.Empty;
            string username = string.Empty;
            string passwordHash = string.Empty;
            int roleID = -1;
            string roleName = string.Empty;
            bool isActive = false;

            if (clsUserData.GetUserByID(userID, ref employeeID, ref fullName, ref username,
                ref passwordHash, ref roleID, ref roleName, ref isActive))
            {
                return new clsUser(userID, employeeID, fullName, username, passwordHash, roleID, roleName, isActive);
            }

            return null;
        }
        //المصادقة / التحقق من الهوية
        public static clsUser GetAuthenticatedUser(string username, string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(plainPassword))
                return null;

            int userID = -1;
            int employeeID = -1;
            string fullName = string.Empty;
            string cleanUsername = username.Trim();
            string storedHash = string.Empty;
            int roleID = -1;
            string roleName = string.Empty;
            bool isActive = false;

            if (!clsUserData.GetUserByUsername(cleanUsername, ref userID, ref employeeID, ref fullName,
                ref storedHash, ref roleID, ref roleName, ref isActive))
                return null;

            if (!isActive)
                return null;

            string enteredHash = ComputeSha256(plainPassword);
            if (!string.Equals(storedHash, enteredHash, StringComparison.OrdinalIgnoreCase))
                return null;

            
            return new clsUser(userID, employeeID, fullName, cleanUsername, storedHash, roleID, roleName, isActive);
        }

        public bool HasPermission(string permissionCode)
        {
            if (!IsActive || RoleID <= 0 || string.IsNullOrWhiteSpace(permissionCode))
                return false;

            return clsRoleData.RoleHasPermission(RoleID, permissionCode);
        }

        public bool Save()
        {
            if (EmployeeID <= 0)
                throw new ArgumentException("يرجى اختيار الموظف المرتبط بالحساب.", nameof(EmployeeID));

            if (string.IsNullOrWhiteSpace(Username))
                throw new ArgumentException("اسم المستخدم مطلوب.", nameof(Username));

            if (RoleID <= 0)
                throw new ArgumentException("يرجى اختيار دور وظيفي صحيح.", nameof(RoleID));

            switch (_mode)
            {
                case enMode.AddNew:
                    if (string.IsNullOrWhiteSpace(PasswordHash))
                        throw new InvalidOperationException("كلمة المرور مطلوبة عند إنشاء مستخدم جديد.");

                    int newId = clsUserData.AddNewUser(EmployeeID, Username, PasswordHash, RoleID, IsActive);
                    if (newId <= 0)
                        return false;

                    UserID = newId;
                    _mode = enMode.Update;
                    return true;

                case enMode.Update:
                    return clsUserData.UpdateUser(UserID, EmployeeID, Username, PasswordHash, RoleID, IsActive);

                default:
                    return false;
            }
        }

        public static bool DeleteUser(int userID)
        {
            return clsUserData.DeleteUser(userID);
        }
    }
}