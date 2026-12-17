using System;
using System.Data;
using VenueMasterPro.DAL;

namespace VenueMasterPro.BLL
{
    public class clsCustomer
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string IdentityNumber { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }

        public string FullName => string.Join(" ",
            System.Linq.Enumerable.Where(
                new[] { FirstName, SecondName, ThirdName, LastName },
                s => !string.IsNullOrWhiteSpace(s)));

        public clsCustomer()
        {
            CustomerID = -1;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            IdentityNumber = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            CreatedDate = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private clsCustomer(int customerID, string firstName, string secondName,
            string thirdName, string lastName, string identityNumber,
            string phone, string address, DateTime createdDate)
        {
            CustomerID = customerID;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            IdentityNumber = identityNumber;
            Phone = phone;
            Address = address;
            CreatedDate = createdDate;
            Mode = enMode.Update;
        }

        public static clsCustomer Find(int customerID)
        {
            string firstName = "", secondName = "", thirdName = "", lastName = "";
            string identityNumber = "", phone = "", address = "";
            DateTime createdDate = DateTime.Now;

            if (clsCustomerData.GetCustomerByID(customerID, ref firstName, ref secondName,
                ref thirdName, ref lastName, ref identityNumber, ref phone, ref address, ref createdDate))
            {
                return new clsCustomer(customerID, firstName, secondName, thirdName,
                    lastName, identityNumber, phone, address, createdDate);
            }

            return null;
        }

        private bool _AddNewCustomer()
        {
            CustomerID = clsCustomerData.AddNewCustomer(
                FirstName, SecondName, ThirdName, LastName, IdentityNumber, Phone, Address);
            return CustomerID != -1;
        }

        private bool _UpdateCustomer()
        {
            return clsCustomerData.UpdateCustomer(
                CustomerID, FirstName, SecondName, ThirdName, LastName, IdentityNumber, Phone, Address);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCustomer())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateCustomer();
            }
            return false;
        }

        public static DataTable GetAllCustomers() => clsCustomerData.GetAllCustomers();

        public static bool DeleteCustomer(int customerID) => clsCustomerData.DeleteCustomer(customerID);
    }
}