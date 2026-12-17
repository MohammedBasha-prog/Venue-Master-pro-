using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;
using System.Linq;

namespace VenueMasterPro
{
    public partial class ucUsersManagement : UserControl
    {
        private DataTable _dtAllUsers;
        private clsUser _currentUser = new clsUser();
        private int? _editingUserID = null;
        private readonly int? _forcedSelfEditUserID = null;

        // يكون true فقط عند فتح الشاشة خصيصاً لتعديل الحساب الشخصي
        private bool _IsSelfEditing
        {
            get
            {
                return _forcedSelfEditUserID.HasValue;
            }
        }

        public ucUsersManagement()
        {
            InitializeComponent();
        }

        public ucUsersManagement(int selfEditUserID)
        {
            InitializeComponent();
            _forcedSelfEditUserID = selfEditUserID;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_IsSelfEditing)
            {
               // _LoadRolesComboBox();
                _ApplyLayoutMode();
                _LoadUserToForm(_forcedSelfEditUserID.Value);
            }
            else
            {
                _LoadUsersData();
                _LoadRolesComboBox();
                _ResetForm();
                _ApplyLayoutMode();
            }
        }

        private void _ApplyLayoutMode()
        {
            if (_IsSelfEditing)
            {
                // تعديل الحساب الشخصي: إخفاء الجدول وبعض الحقول
                brdUsersList.Visibility = Visibility.Collapsed;
                pnlEmployee.Visibility = Visibility.Collapsed;
                pnlRole.Visibility = Visibility.Collapsed;
                brdActive.Visibility = Visibility.Collapsed;
                lblTotalCount.Visibility= Visibility.Collapsed;
               //btnBack.Visibility = Visibility.Visible;
            }
            else
            {
                // إدارة المستخدمين من الجدول: إظهار الجدول وجميع الحقول
                brdUsersList.Visibility = Visibility.Visible;
                pnlEmployee.Visibility = Visibility.Visible;
                pnlRole.Visibility = Visibility.Visible;
                brdActive.Visibility = Visibility.Visible;
                btnBack.Visibility = Visibility.Collapsed;
            }
        }

        private void _LoadRolesComboBox()
        {
            try
            {
                DataTable dtRoles = clsRole.GetAllRoles(true);
                if (dtRoles != null)
                {
                    cmbRoles.ItemsSource = dtRoles.DefaultView;
                }
                else
                {
                    cmbRoles.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadRolesComboBox));
                MessageBox.Show($"حدث خطأ أثناء تحميل قائمة الأدوار:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _LoadEmployeesComboBox(int includeEmployeeID = -1)
        {
            try
            {
                DataTable dtEmployees = clsEmployee.GetAvailableEmployeesForUser(includeEmployeeID);
                if (dtEmployees != null)
                {
                    cmbEmployees.ItemsSource = dtEmployees.DefaultView;
                }
                else
                {
                    cmbEmployees.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadEmployeesComboBox));
                MessageBox.Show($"حدث خطأ أثناء تحميل قائمة الموظفين:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _LoadUsersData()
        {
            try
            {
                bool onlyActive = chkOnlyActiveFilter.IsChecked == true;
                _dtAllUsers = clsUser.GetAllUsers(onlyActive);

                if (_dtAllUsers != null)
                {
                    dgvUsers.ItemsSource = _dtAllUsers.DefaultView;
                }
                else
                {
                    dgvUsers.ItemsSource = null;
                }

                _ApplySearchFilter();
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadUsersData));
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات المستخدمين:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _ResetForm()
        {
            _editingUserID = null;
            _currentUser = new clsUser();

            lblFormTitle.Text = "📝 بيانات المستخدم (إضافة جديد)";
            lblUserID.Text = "[جديد]";
            _LoadEmployeesComboBox();
            cmbEmployees.IsEnabled = true;
            cmbEmployees.SelectedIndex = -1;
            cmbRoles.SelectedIndex = -1;
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkIsActive.IsChecked = true;
            btnSave.Content = "💾 حفظ البيانات";
        }

        private void _LoadUserToForm(int id)
        {
            clsUser user = clsUser.Find(id);
            if (user == null)
            {
                MessageBox.Show("المستخدم غير موجود.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                Visibility = Visibility.Collapsed;
                return;
            }

            _editingUserID = user.UserID;
            _currentUser = user;

            lblFormTitle.Text = _IsSelfEditing ? "✏️ تعديل حسابي" : "✏️ تعديل مستخدم";
            lblUserID.Text = _currentUser.UserID.ToString();
            _LoadEmployeesComboBox();
            cmbEmployees.SelectedIndex = -1;
            cmbEmployees.IsEnabled = false;
            cmbRoles.SelectedValue = _currentUser.RoleID;
            txtUsername.Text = _currentUser.Username;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkIsActive.IsChecked = _currentUser.IsActive;
            btnSave.Content = "💾 تحديث البيانات";
        }

        private bool _Validate()
        {
            // عند الإضافة الجديدة فقط نلزم باختيار موظف ليس لديه حساب
            if (!_IsSelfEditing && !_editingUserID.HasValue && cmbEmployees.SelectedValue == null)
            {
                MessageBox.Show("اختر الموظف.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("أدخل اسم المستخدم.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!_IsSelfEditing && cmbRoles.SelectedValue == null)
            {
                MessageBox.Show("اختر الدور الوظيفي.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!_editingUserID.HasValue && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("أدخل كلمة المرور.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (txtPassword.Password != txtConfirmPassword.Password)
            {
                MessageBox.Show("كلمة المرور غير متطابقة.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private DataRowView _GetRowFromButton(object sender)
        {
            if (sender is FrameworkElement element && element.DataContext is DataRowView rowView)
            {
                dgvUsers.SelectedItem = rowView;
                return rowView;
            }

            return dgvUsers.SelectedItem as DataRowView;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!_Validate())
                return;

            try
            {
                if (!_IsSelfEditing)
                {
                    if (!_editingUserID.HasValue && cmbEmployees.SelectedValue != null)
                        _currentUser.EmployeeID = Convert.ToInt32(cmbEmployees.SelectedValue);

                    if (cmbRoles.SelectedValue != null)
                        _currentUser.RoleID = Convert.ToInt32(cmbRoles.SelectedValue);

                    _currentUser.IsActive = chkIsActive.IsChecked == true;
                }

                _currentUser.Username = txtUsername.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtPassword.Password))
                    _currentUser.SetPlainPassword(txtPassword.Password);

                if (_currentUser.Save())
                {
                    if (_IsSelfEditing)
                    {
                        clsUser updated = clsUser.Find(_currentUser.UserID);
                        if (updated != null)
                            clsUserSession.Login(updated);

                        txtPassword.Clear();
                        txtConfirmPassword.Clear();
                        MessageBox.Show("تم تحديث بيانات حسابك بنجاح.", "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("تم الحفظ بنجاح.", "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
                        _LoadUsersData();
                        _ResetForm();
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnSave_Click));
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_IsSelfEditing)
                _LoadUserToForm(_forcedSelfEditUserID.Value);
            else
                _ResetForm();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Visibility = Visibility.Collapsed;
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int userID = Convert.ToInt32(row["UserID"]);
            _LoadUserToForm(userID);
            txtUsername.Focus();
        }

        private void BtnGridDelete_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int userID = Convert.ToInt32(row["UserID"]);
            string username = row["Username"]?.ToString() ?? string.Empty;

            var result = MessageBox.Show(
                $"هل أنت متأكد من حذف/تعطيل المستخدم:\n({username})؟",
                "تأكيد العملية",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                if (clsUser.DeleteUser(userID))
                {
                    MessageBox.Show("تم تنفيذ العملية بنجاح.",
                        "تم", MessageBoxButton.OK, MessageBoxImage.Information);

                    _LoadUsersData();

                    if (_editingUserID == userID)
                        _ResetForm();
                    else
                        _LoadEmployeesComboBox();
                }
                else
                {
                    MessageBox.Show("تعذر حذف أو تعطيل المستخدم.",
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

        private void _ApplySearchFilter()
        {
            if (_dtAllUsers == null)
                return;

            string filter = txtSearch.Text.Trim().Replace("'", "''");
            _dtAllUsers.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? string.Empty
                : $"FullName LIKE '%{filter}%' OR Username LIKE '%{filter}%' OR RoleName LIKE '%{filter}%'";

            lblTotalCount.Text = $"إجمالي المستخدمين: {_dtAllUsers.DefaultView.Count}";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _ApplySearchFilter();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded && !_IsSelfEditing)
                _LoadUsersData();
        }

        private void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            MainDashboard mainWin = Application.Current.Windows.OfType<MainDashboard>().FirstOrDefault();
            if (mainWin == null)
                return;

            ucEmployeesManagement addEmpView = new ucEmployeesManagement();

            // الربط بنفس الدوال !
            addEmpView.DataBack += AddEmpView_DataBack;
            addEmpView.OnBackClicked += AddEmpView_OnBackClicked;

            mainWin.MainContentArea.Content = addEmpView;
        }

        private void AddEmpView_DataBack(object sender, int EmployeeID)
        {
            MainDashboard mainWin = Application.Current.Windows.OfType<MainDashboard>().FirstOrDefault();
            if (mainWin != null)
            {
                mainWin.MainContentArea.Content = this;
                _LoadEmployeesComboBox();
                cmbEmployees.SelectedValue = EmployeeID;
            }
        }

        private void AddEmpView_OnBackClicked(object sender)
        {
            MainDashboard mainWin = Application.Current.Windows.OfType<MainDashboard>().FirstOrDefault();
            if (mainWin != null)
            {
                mainWin.MainContentArea.Content = this;
                _LoadEmployeesComboBox();
            }
        }
    }
}