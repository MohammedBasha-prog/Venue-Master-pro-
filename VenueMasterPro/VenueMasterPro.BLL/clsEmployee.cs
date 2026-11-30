using System;
using System.Data;
using VenueMasterPro.DAL;

namespace VenueMasterPro.BLL
{
    public class clsEmployee
    {
        public enum enMode { AddNew = 0, Update = 1 }

        private enMode _mode;

        public int EmployeeID { get; private set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public string Phone { get; set; }
        public decimal BaseSalary { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }

        public string FullName
        {
            get
            {
                string third = string.IsNullOrWhiteSpace(ThirdName) ? string.Empty : $"{ThirdName.Trim()} ";
                return $"{FirstName?.Trim()} {SecondName?.Trim()} {third}{LastName?.Trim()}".Trim();
            }
        }

        public clsEmployee()
        {
            EmployeeID = -1;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            JobTitle = string.Empty;
            Department = string.Empty;
            Phone = string.Empty;
            BaseSalary = 0;
            HireDate = DateTime.Today;
            IsActive = true;
            _mode = enMode.AddNew;
        }

        private clsEmployee(int employeeID, string firstName, string secondName, string thirdName,
            string lastName, string jobTitle, string department, string phone,
            decimal baseSalary, DateTime hireDate, bool isActive)
        {
            EmployeeID = employeeID;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            JobTitle = jobTitle;
            Department = department;
            Phone = phone;
            BaseSalary = baseSalary;
            HireDate = hireDate;
            IsActive = isActive;
            _mode = enMode.Update;
        }

        public static DataTable GetAllEmployees(bool onlyActive = false)
        {
            return clsEmployeeData.GetAllEmployees(onlyActive);
        }

        public static clsEmployee Find(int employeeID)
        {
            string firstName = string.Empty;
            string secondName = string.Empty;
            string thirdName = string.Empty;
            string lastName = string.Empty;
            string jobTitle = string.Empty;
            string department = string.Empty;
            string phone = string.Empty;
            decimal baseSalary = 0;
            DateTime hireDate = DateTime.Today;
            bool isActive = false;

            if (clsEmployeeData.GetEmployeeByID(employeeID, ref firstName, ref secondName, ref thirdName,
                ref lastName, ref jobTitle, ref department, ref phone, ref baseSalary, ref hireDate, ref isActive))
            {
                return new clsEmployee(employeeID, firstName, secondName, thirdName, lastName,
                    jobTitle, department, phone, baseSalary, hireDate, isActive);
            }

            return null;
        }

        public bool Save()
        {
            if (string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(SecondName) ||
                string.IsNullOrWhiteSpace(LastName))
                throw new ArgumentException("الاسم الأول والثاني واللقب حقول مطلوبة.");

            if (string.IsNullOrWhiteSpace(JobTitle))
                throw new ArgumentException("المسمى الوظيفي مطلوب.", nameof(JobTitle));

            if (string.IsNullOrWhiteSpace(Department))
                throw new ArgumentException("القسم مطلوب.", nameof(Department));

            if (string.IsNullOrWhiteSpace(Phone))
                throw new ArgumentException("رقم الهاتف مطلوب.", nameof(Phone));

            if (BaseSalary < 0)
                throw new ArgumentException("الراتب الأساسي لا يمكن أن يكون سالباً.", nameof(BaseSalary));

            switch (_mode)
            {
                case enMode.AddNew:
                    int newId = clsEmployeeData.AddNewEmployee(FirstName, SecondName, ThirdName, LastName,
                        JobTitle, Department, Phone, BaseSalary, HireDate, IsActive);

                    if (newId <= 0)
                        return false;

                    EmployeeID = newId;
                    _mode = enMode.Update;
                    return true;

                case enMode.Update:
                    return clsEmployeeData.UpdateEmployee(EmployeeID, FirstName, SecondName, ThirdName, LastName,
                        JobTitle, Department, Phone, BaseSalary, HireDate, IsActive);

                default:
                    return false;
            }
        }

        public static bool DeleteEmployee(int employeeID)
        {
            return clsEmployeeData.DeleteEmployee(employeeID);
        }


        public static DataTable GetAvailableEmployeesForUser(int includeEmployeeID = -1)
        {
            return clsEmployeeData.GetAvailableEmployeesForUser(includeEmployeeID);
        }
    }
}