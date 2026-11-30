using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class ucUsersManagement : UserControl
    {
        private clsUser _currentUser = new clsUser();
        private DataTable _dtAllUsers;
        private bool _isUpdateMode = false;
        private bool _isCurrentUserEditOnly = false;
        private int _currentUserEditID = -1;

        // المنشئ الافتراضي: للإضافة والإدارة العامة للمستخدمين
        public ucUsersManagement()
        {
            InitializeComponent();
        }

        // منشئ مخصص: لتعديل حساب المستخدم الحالي فقط
        public ucUsersManagement(int currentUserID)
        {
            InitializeComponent();
            _currentUserEditID = currentUserID;
            _isCurrentUserEditOnly = currentUserID > 0;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _LoadRolesComboBox();

            if (_isCurrentUserEditOnly && _currentUserEditID > 0)
            {
                _LoadUserForEdit(_currentUserEditID);
                _ApplyCurrentUserOnlyView();
            }
            else
            {
                _LoadUsersData();
                _ResetForm();
            }
        }

        private void _ApplyCurrentUserOnlyView()
        {
            _isUpdateMode = true;
            lblFormTitle.Text = "✏️ تعديل حسابي الحالي";

            // إخفاء الحقول والإجراءات غير الخاصة بتعديل الحساب الشخصي
            cmbEmployees.Visibility = Visibility.Collapsed;
            cmbRoles.Visibility = Visibility.Collapsed;
            chkIsActive.Visibility = Visibility.Collapsed;
            btnClear.Visibility = Visibility.Collapsed;

            // إخفاء جدول المستخدمين وأدوات البحث والفلترة في وضع تعديل الحساب الحالي
            dgvUsers.Visibility = Visibility.Collapsed;
            chkOnlyActiveFilter.Visibility = Visibility.Collapsed;
            txtSearch.Visibility = Visibility.Collapsed;
            lblTotalCount.Visibility = Visibility.Collapsed;
        }

        private void _RestoreFullManagementView()
        {
            cmbEmployees.Visibility = Visibility.Visible;
            cmbRoles.Visibility = Visibility.Visible;
            chkIsActive.Visibility = Visibility.Visible;
            btnClear.Visibility = Visibility.Visible;

            dgvUsers.Visibility = Visibility.Visible;
            chkOnlyActiveFilter.Visibility = Visibility.Visible;
            txtSearch.Visibility = Visibility.Visible;
            lblTotalCount.Visibility = Visibility.Visible;
        }

        private void _LoadRolesComboBox()
        {
            try
            {
                DataTable dtRoles = clsRole.GetAllRoles(onlyActive: true);
                cmbRoles.ItemsSource = dtRoles?.DefaultView;
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadRolesComboBox));
                MessageBox.Show($"تعذر تحميل الأدوار الوظيفية:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _LoadAvailableEmployeesComboBox(int includeEmployeeID = -1)
        {
            try
            {
                DataTable dtEmployees = clsEmployee.GetAvailableEmployeesForUser(includeEmployeeID);
                cmbEmployees.ItemsSource = dtEmployees?.DefaultView;
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadAvailableEmployeesComboBox));
                MessageBox.Show($"تعذر تحميل قائمة الموظفين المتاحين:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _LoadUsersData()
        {
            try
            {
                bool onlyActive = chkOnlyActiveFilter.IsChecked == true;
                _dtAllUsers = clsUser.GetAllUsers(onlyActive);
                dgvUsers.ItemsSource = _dtAllUsers?.DefaultView;
                lblTotalCount.Text = $"إجمالي المستخدمين: {_dtAllUsers?.DefaultView.Count ?? 0}";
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
            _isCurrentUserEditOnly = false;
            _currentUserEditID = -1;
            _isUpdateMode = false;
            _currentUser = new clsUser();

            _RestoreFullManagementView();

            lblFormTitle.Text = "➕ إضافة مستخدم جديد";
            lblUserID.Text = "[جديد]";

            _LoadAvailableEmployeesComboBox(-1);
            cmbEmployees.SelectedIndex = -1;

            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            lblPasswordTitle.Text = "كلمة المرور *";
            lblConfirmPasswordTitle.Text = "تأكيد كلمة المرور *";

            cmbRoles.SelectedIndex = -1;
            chkIsActive.IsChecked = true;
            btnSave.Content = "💾 حفظ البيانات";
            dgvUsers.SelectedItem = null;
            cmbEmployees.Focus();
        }

        private void _LoadUserForEdit(int userID)
        {
            clsUser user = clsUser.Find(userID);
            if (user == null)
            {
                MessageBox.Show("لم يتم العثور على المستخدم المطلوب!",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isUpdateMode = true;
            _currentUser = user;

            lblFormTitle.Text = "✏️ تعديل بيانات المستخدم";
            lblUserID.Text = _currentUser.UserID.ToString();

            _LoadAvailableEmployeesComboBox(_currentUser.EmployeeID);
            cmbEmployees.SelectedValue = _currentUser.EmployeeID;

            txtUsername.Text = _currentUser.Username;
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            lblPasswordTitle.Text = "كلمة المرور (اتركها فارغة لعدم التغيير)";
            lblConfirmPasswordTitle.Text = "تأكيد كلمة المرور الجديدة";

            cmbRoles.SelectedValue = _currentUser.RoleID;
            chkIsActive.IsChecked = _currentUser.IsActive;
            btnSave.Content = "💾 تحديث البيانات";
            txtUsername.Focus();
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

        private bool _ValidateUserInput(ref int employeeID, ref int roleID, ref bool isActive)
        {
            

            if (_isCurrentUserEditOnly)
            {
                employeeID = _currentUser.EmployeeID;
                roleID = _currentUser.RoleID;
                isActive = _currentUser.IsActive;
            }
            else
            {
                if (cmbEmployees.SelectedValue == null || !int.TryParse(cmbEmployees.SelectedValue.ToString(), out employeeID) || employeeID <= 0)
                {
                    MessageBox.Show("يرجى اختيار الموظف المرتبط بالحساب.",
                        "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbEmployees.Focus();
                    return false;
                }

                if (cmbRoles.SelectedValue == null || !int.TryParse(cmbRoles.SelectedValue.ToString(), out roleID) || roleID <= 0)
                {
                    MessageBox.Show("يرجى اختيار الدور الوظيفي للمستخدم.",
                        "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbRoles.Focus();
                    return false;
                }

                isActive = chkIsActive.IsChecked == true;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return false;
            }

            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (!_isUpdateMode && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("يرجى إدخال كلمة المرور للمستخدم الجديد.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(password) || !string.IsNullOrEmpty(confirmPassword))
            {
                if (password != confirmPassword)
                {
                    MessageBox.Show("كلمة المرور وتأكيدها غير متطابقتين.",
                        "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtConfirmPassword.Focus();
                    return false;
                }

                if (password.Length < 4)
                {
                    MessageBox.Show("يجب أن تتكون كلمة المرور من 4 أحرف أو أرقام على الأقل.",
                        "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
             int employeeID = -1;
             int roleID = -1;
             bool isActive = true;
            if (!_ValidateUserInput( ref  employeeID, ref  roleID, ref  isActive))
                return;

            string password = txtPassword.Password;

            try
            {
                _currentUser.EmployeeID = employeeID;
                _currentUser.Username = txtUsername.Text.Trim();
                _currentUser.RoleID = roleID;
                _currentUser.IsActive = isActive;

                if (!string.IsNullOrWhiteSpace(password))
                    _currentUser.SetPlainPassword(password);

                if (_currentUser.Save())
                {
                    MessageBox.Show("تم حفظ بيانات المستخدم بنجاح.",
                        "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);

                    if (clsUserSession.CurrentUser != null && clsUserSession.CurrentUser.UserID == _currentUser.UserID)
                    {
                        clsUser updatedSessionUser = clsUser.Find(_currentUser.UserID) ?? _currentUser;
                        clsUserSession.Login(updatedSessionUser);
                    }

                    if (_isCurrentUserEditOnly)
                    {
                        _LoadUserForEdit(_currentUser.UserID);
                        _ApplyCurrentUserOnlyView();
                    }
                    else
                    {
                        _LoadUsersData();
                        _ResetForm();
                    }
                }
                else
                {
                    MessageBox.Show("تعذر حفظ بيانات المستخدم.",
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
            if (_isCurrentUserEditOnly) 
                return;

            _ResetForm();
        }

        private void DgvUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // نترك التعديل عبر زر القلم في عمود الإجراءات لتجنب التحميل غير المقصود
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int userID = Convert.ToInt32(row["UserID"]);
            _LoadUserForEdit(userID);
        }

        private void BtnGridDelete_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int userID = Convert.ToInt32(row["UserID"]);
            string username = row["Username"]?.ToString() ?? string.Empty;

            if (userID == clsUserSession.CurrentUserID)
            {
                MessageBox.Show("لا يمكنك حذف حسابك الذي تستخدمه حالياً في الجلسة.",
                    "عملية مرفوضة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"هل أنت متأكد من حذف حساب المستخدم:\n({username})؟",
                "تأكيد الحذف",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                if (clsUser.DeleteUser(userID))
                {
                    MessageBox.Show("تم حذف حساب المستخدم بنجاح.",
                        "تم", MessageBoxButton.OK, MessageBoxImage.Information);
                    _LoadUsersData();
                    if (_currentUser != null && _currentUser.UserID == userID)
                        _ResetForm();
                }
                else
                {
                    MessageBox.Show("تعذر حذف حساب المستخدم.",
                        "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnGridDelete_Click));
                MessageBox.Show($"حدث خطأ أثناء الحذف:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_dtAllUsers == null)
                return;


            // if statment using : ?
            string filter = txtSearch.Text.Trim().Replace("'", "''");
            _dtAllUsers.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? string.Empty
                : $"FullName LIKE '%{filter}%' OR Username LIKE '%{filter}%' OR RoleName LIKE '%{filter}%'";

            lblTotalCount.Text = $"إجمالي المستخدمين: {_dtAllUsers.DefaultView.Count}";
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded && !_isCurrentUserEditOnly)
                _LoadUsersData();
        }
    }
}