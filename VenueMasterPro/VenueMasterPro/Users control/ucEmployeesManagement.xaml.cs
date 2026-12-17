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
        private DataTable _dtAllEmployees;
        private int? _editingEmployeeID = null;

        // بدلاً من كتابة delegate يدوياً، نستخدم Action الجاهز مباشرة:
        public event Action<object, int> DataBack;
        public event Action<object> OnBackClicked;

        public ucEmployeesManagement()
        {
            InitializeComponent();
        }

        private void BtnBackToUsers_Click(object sender, RoutedEventArgs e)
        {
            OnBackClicked?.Invoke(this);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (FindName("btnBackToUsers") is Button backButton)
            {
                backButton.Visibility = (DataBack != null || OnBackClicked != null)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }

            _ResetForm();
            _LoadEmployeesData();
        }

        private void _LoadEmployeesData()
        {
            try
            {
                bool onlyActive = chkOnlyActiveEmployees.IsChecked == true;
                _dtAllEmployees = clsEmployee.GetAllEmployees(onlyActive);
                dgvEmployees.ItemsSource = _dtAllEmployees?.DefaultView;
                _ApplySearchFilter();
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadEmployeesData));
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات الموظفين:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _ApplySearchFilter()
        {
            if (_dtAllEmployees == null)
            {
                lblTotalEmployeesCount.Text = "إجمالي الموظفين: 0";
                return;
            }

            string filter = txtSearchEmployees.Text?.Trim().Replace("'", "''") ?? string.Empty;
            _dtAllEmployees.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? string.Empty
                : $"FullName LIKE '%{filter}%' OR Phone LIKE '%{filter}%' OR JobTitle LIKE '%{filter}%' OR Department LIKE '%{filter}%'";

            lblTotalEmployeesCount.Text = $"إجمالي الموظفين: {_dtAllEmployees.DefaultView.Count}";
        }

        private void _ResetForm()
        {
            _editingEmployeeID = null;
            lblEmployeeID.Text = "[جديد]";
            lblFormTitle.Text = "📝 بيانات الموظف (إضافة جديد)";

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
        }

        private void _PopulateFormFromRow(DataRowView row)
        {
            if (row == null) return;

            _editingEmployeeID = Convert.ToInt32(row["EmployeeID"]);
            lblEmployeeID.Text = _editingEmployeeID.Value.ToString();
            lblFormTitle.Text = $"✏️ تعديل بيانات الموظف (#{_editingEmployeeID.Value})";

            txtFirstName.Text = _GetColumnString(row, "FirstName");
            txtSecondName.Text = _GetColumnString(row, "SecondName");
            txtThirdName.Text = _GetColumnString(row, "ThirdName");
            txtLastName.Text = _GetColumnString(row, "LastName");
            txtJobTitle.Text = _GetColumnString(row, "JobTitle");
            txtDepartment.Text = _GetColumnString(row, "Department");
            txtPhone.Text = _GetColumnString(row, "Phone");

            if (row.Row.Table.Columns.Contains("BaseSalary") &&
                decimal.TryParse(row["BaseSalary"]?.ToString(), out decimal salary))
            {
                txtBaseSalary.Text = salary.ToString("0.##");
            }
            else
            {
                txtBaseSalary.Text = "0";
            }

            if (row.Row.Table.Columns.Contains("HireDate") &&
                DateTime.TryParse(row["HireDate"]?.ToString(), out DateTime hireDate))
            {
                dpHireDate.SelectedDate = hireDate;
            }
            else
            {
                dpHireDate.SelectedDate = DateTime.Today;
            }

            if (row.Row.Table.Columns.Contains("IsActive") &&
                bool.TryParse(row["IsActive"]?.ToString(), out bool isActive))
            {
                chkIsActive.IsChecked = isActive;
            }
            else
            {
                chkIsActive.IsChecked = true;
            }
        }

        private string _GetColumnString(DataRowView row, string columnName)
        {
            return row.Row.Table.Columns.Contains(columnName)
                ? row[columnName]?.ToString() ?? string.Empty
                : string.Empty;
        }

        private bool _ValidateInput(out decimal baseSalary)
        {
            baseSalary = 0;

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSecondName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم الأول والثاني واللقب.",
                    "بيانات ناقصة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtJobTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("يرجى إدخال المسمى الوظيفي والقسم.",
                    "بيانات ناقصة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("يرجى إدخال رقم الهاتف.",
                    "بيانات ناقصة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(txtBaseSalary.Text.Trim(), out baseSalary) || baseSalary < 0)
            {
                MessageBox.Show("يرجى إدخال راتب أساسي صحيح (رقم غير سالب).",
                    "قيمة غير صحيحة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!dpHireDate.SelectedDate.HasValue)
            {
                MessageBox.Show("يرجى تحديد تاريخ التعيين.",
                    "بيانات ناقصة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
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

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            _ResetForm();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!_ValidateInput(out decimal baseSalary))
                return;

            try
            {
                bool isNewEmployee = !_editingEmployeeID.HasValue;

                clsEmployee employee = _editingEmployeeID.HasValue
                    ? clsEmployee.Find(_editingEmployeeID.Value) ?? new clsEmployee()
                    : new clsEmployee();

                employee.FirstName = txtFirstName.Text.Trim();
                employee.SecondName = txtSecondName.Text.Trim();
                employee.ThirdName = txtThirdName.Text.Trim();
                employee.LastName = txtLastName.Text.Trim();
                employee.JobTitle = txtJobTitle.Text.Trim();
                employee.Department = txtDepartment.Text.Trim();
                employee.Phone = txtPhone.Text.Trim();
                employee.BaseSalary = baseSalary;
                employee.HireDate = dpHireDate.SelectedDate.Value;
                employee.IsActive = chkIsActive.IsChecked == true;

                if (employee.Save())
                {
                    MessageBox.Show("تم حفظ بيانات الموظف بنجاح.",
                        "تم", MessageBoxButton.OK, MessageBoxImage.Information);

                    if (isNewEmployee && DataBack != null)
                    {
                        DataBack.Invoke(this, employee.EmployeeID);
                        return;
                    }

                    _ResetForm();
                    _LoadEmployeesData();
                }
                else
                {
                    MessageBox.Show("تعذر حفظ بيانات الموظف.",
                        "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnSave_Click));
                MessageBox.Show($"حدث خطأ أثناء حفظ البيانات:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            _PopulateFormFromRow(row);
            txtFirstName.Focus();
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

                    if (_editingEmployeeID == employeeID)
                        _ResetForm();

                    _LoadEmployeesData();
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
            _ApplySearchFilter();
        }

        private void FilterEmployees_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
                _LoadEmployeesData();
        }
    }
}