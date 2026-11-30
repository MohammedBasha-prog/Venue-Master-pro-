using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class ucEmployeesManagement : UserControl
    {
        private clsEmployee _currentEmployee = new clsEmployee();
        private DataTable _dtAllEmployees;

        public ucEmployeesManagement()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _LoadEmployeesData();
            _ResetForm();
        }

        private void _LoadEmployeesData()
        {
            try
            {
                bool onlyActive = chkOnlyActiveEmployees.IsChecked == true;
                _dtAllEmployees = clsEmployee.GetAllEmployees(onlyActive);
                dgvEmployees.ItemsSource = _dtAllEmployees?.DefaultView;
                lblTotalEmployeesCount.Text = $"إجمالي الموظفين: {_dtAllEmployees?.DefaultView.Count ?? 0}";
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadEmployeesData));
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات الموظفين:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _ResetForm()
        {
            _currentEmployee = new clsEmployee();
            lblFormTitle.Text = "➕ إضافة موظف جديد";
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
                _LoadEmployeesData();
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

        private DataRowView _GetRowFromButton(object sender)
        {
            if (sender is FrameworkElement element && element.DataContext is DataRowView rowView)
            {
                dgvEmployees.SelectedItem = rowView;
                return rowView;
            }

            return dgvEmployees.SelectedItem as DataRowView;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSecondName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم الأول والثاني واللقب.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtJobTitle.Text) || string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("يرجى إدخال المسمى الوظيفي والقسم.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtJobTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("يرجى إدخال رقم الهاتف.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }

            if (!decimal.TryParse(txtBaseSalary.Text.Trim(), out decimal salary) || salary < 0)
            {
                MessageBox.Show("يرجى إدخال قيمة راتب صحيحة.",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBaseSalary.Focus();
                return;
            }

            try
            {
                _currentEmployee.FirstName = txtFirstName.Text.Trim();
                _currentEmployee.SecondName = txtSecondName.Text.Trim();
                _currentEmployee.ThirdName = txtThirdName.Text.Trim();
                _currentEmployee.LastName = txtLastName.Text.Trim();
                _currentEmployee.JobTitle = txtJobTitle.Text.Trim();
                _currentEmployee.Department = txtDepartment.Text.Trim();
                _currentEmployee.Phone = txtPhone.Text.Trim();
                _currentEmployee.BaseSalary = salary;
                _currentEmployee.HireDate = dpHireDate.SelectedDate ?? DateTime.Today;
                _currentEmployee.IsActive = chkIsActive.IsChecked == true;

                if (_currentEmployee.Save())
                {
                    MessageBox.Show("تم حفظ بيانات الموظف بنجاح.",
                        "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
                    _LoadEmployeesData();
                    _ResetForm();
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

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _ResetForm();
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int employeeID = Convert.ToInt32(row["EmployeeID"]);
            _LoadEmployeeForEdit(employeeID);
        }

        private void BtnGridDelete_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int employeeID = Convert.ToInt32(row["EmployeeID"]);
            string fullName = row["FullName"]?.ToString() ?? string.Empty;

            var result = MessageBox.Show(
                $"هل أنت متأكد من حذف/تعطيل الموظف:\n({fullName})؟",
                "تأكيد العملية",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                if (clsEmployee.DeleteEmployee(employeeID))
                {
                    MessageBox.Show("تم تنفيذ العملية بنجاح.",
                        "تم", MessageBoxButton.OK, MessageBoxImage.Information);
                    _LoadEmployeesData();
                    if (_currentEmployee != null && _currentEmployee.EmployeeID == employeeID)
                        _ResetForm();
                }
                else
                {
                    MessageBox.Show("تعذر حذف أو تعطيل الموظف.",
                        "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnGridDelete_Click));
                MessageBox.Show($"حدث خطأ أثناء تنفيذ العملية:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearchEmployees_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_dtAllEmployees == null) return;

            string filter = txtSearchEmployees.Text.Trim().Replace("'", "''");
            _dtAllEmployees.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? string.Empty
                : $"FullName LIKE '%{filter}%' OR Phone LIKE '%{filter}%' OR JobTitle LIKE '%{filter}%' OR Department LIKE '%{filter}%'";

            lblTotalEmployeesCount.Text = $"إجمالي الموظفين: {_dtAllEmployees.DefaultView.Count}";
        }

        private void FilterEmployees_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
                _LoadEmployeesData();
        }
    }
}