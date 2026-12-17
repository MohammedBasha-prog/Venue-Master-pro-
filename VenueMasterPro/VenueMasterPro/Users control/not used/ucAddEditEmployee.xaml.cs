using System;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class ucAddEditEmployee : UserControl
    {
        public Action<bool> OnClose;

        private readonly int? _employeeID;
        private clsEmployee _currentEmployee = new clsEmployee();

        public ucAddEditEmployee(int? employeeID = null)
        {
            InitializeComponent();
            _employeeID = employeeID;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_employeeID.HasValue)
                _LoadEmployeeForEdit(_employeeID.Value);
            else
                _ResetForm();
        }

        private void _ResetForm()
        {
            _currentEmployee = new clsEmployee();
            lblFormTitle.Text = "إضافة موظف جديد";
            lblEmployeeID.Text = "[جديد]";
            txtFirstName.Clear();
            txtSecondName.Clear();
            txtThirdName.Clear();
            txtLastName.Clear();
            txtJobTitle.Clear();
            txtDepartment.Clear();
            txtPhone.Clear();
            txtBaseSalary.Text = "0";
            dpHireDate.SelectedDate = DateTime.Today;
            chkIsActive.IsChecked = true;
            btnSave.Content = "💾 حفظ البيانات";
            txtFirstName.Focus();
        }

        private void _LoadEmployeeForEdit(int employeeID)
        {
            clsEmployee emp = clsEmployee.Find(employeeID);
            if (emp == null)
            {
                MessageBox.Show("لم يتم العثور على الموظف المطلوب!",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                OnClose?.Invoke(false);
                return;
            }

            _currentEmployee = emp;
            lblFormTitle.Text = "✏️ تعديل بيانات الموظف";
            lblEmployeeID.Text = _currentEmployee.EmployeeID.ToString();
            txtFirstName.Text = _currentEmployee.FirstName;
            txtSecondName.Text = _currentEmployee.SecondName;
            txtThirdName.Text = _currentEmployee.ThirdName;
            txtLastName.Text = _currentEmployee.LastName;
            txtJobTitle.Text = _currentEmployee.JobTitle;
            txtDepartment.Text = _currentEmployee.Department;
            txtPhone.Text = _currentEmployee.Phone;
            txtBaseSalary.Text = _currentEmployee.BaseSalary.ToString("0.##");
            dpHireDate.SelectedDate = _currentEmployee.HireDate;
            chkIsActive.IsChecked = _currentEmployee.IsActive;
            btnSave.Content = "💾 تحديث البيانات";
            txtFirstName.Focus();
        }

        private bool _Validate(out decimal baseSalary)
        {
            baseSalary = 0m;

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSecondName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم الأول والثاني واللقب.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtJobTitle.Text) || string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("يرجى إدخال المسمى الوظيفي والقسم.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtJobTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("يرجى إدخال رقم الهاتف.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return false;
            }

            if (!decimal.TryParse(txtBaseSalary.Text.Trim(), out baseSalary))
            {
                MessageBox.Show("يرجى إدخال قيمة راتب صحيحة.",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBaseSalary.Focus();
                return false;
            }

            if (baseSalary < 0)
            {
                MessageBox.Show("لا يمكن أن يكون الراتب الأساسي أقل من صفر.",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBaseSalary.Focus();
                return false;
            }

            if (dpHireDate.SelectedDate == null)
            {
                MessageBox.Show("يرجى تحديد تاريخ التعيين.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpHireDate.Focus();
                return false;
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!_Validate(out decimal baseSalary))
                return;

            try
            {
                _currentEmployee.FirstName = txtFirstName.Text.Trim();
                _currentEmployee.SecondName = txtSecondName.Text.Trim();
                _currentEmployee.ThirdName = txtThirdName.Text.Trim();
                _currentEmployee.LastName = txtLastName.Text.Trim();
                _currentEmployee.JobTitle = txtJobTitle.Text.Trim();
                _currentEmployee.Department = txtDepartment.Text.Trim();
                _currentEmployee.Phone = txtPhone.Text.Trim();
                _currentEmployee.BaseSalary = baseSalary;
                _currentEmployee.HireDate = dpHireDate.SelectedDate.Value;
                _currentEmployee.IsActive = chkIsActive.IsChecked == true;

                if (_currentEmployee.Save())
                {
                    MessageBox.Show("تم حفظ بيانات الموظف بنجاح.",
                        "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
                    OnClose?.Invoke(true);
                }
                else
                {
                    MessageBox.Show("تعذر حفظ بيانات الموظف.",
                        "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnSave_Click));
                MessageBox.Show(ex.Message, "تنبيه من النظام", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            OnClose?.Invoke(false);
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            OnClose?.Invoke(false);
        }
    }
}