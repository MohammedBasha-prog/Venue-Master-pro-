using System;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class ucAddEditUser : UserControl
    {
        public Action<bool> OnClose;
        public Action OnAccountUpdated;

        private readonly int? _userID;
        private clsUser _currentUser = new clsUser();

        private bool _IsSelfEditing =>
            _userID.HasValue && _userID.Value == clsUserSession.CurrentUserID;

        public ucAddEditUser(int? userID = null)
        {
            InitializeComponent();
            _userID = userID;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            cmbEmployees.ItemsSource = clsEmployee.GetAllEmployees(false)?.DefaultView;
            cmbRoles.ItemsSource = clsRole.GetAllRoles(true)?.DefaultView;

            if (_userID.HasValue)
                _LoadUser(_userID.Value);
            else
                _ResetForm();

            Visibility vis = _IsSelfEditing ? Visibility.Collapsed : Visibility.Visible;
            pnlEmployee.Visibility = vis;
            pnlRole.Visibility = vis;
            brdActive.Visibility = vis;
            btnBack.Visibility = vis;
        }

        private void _ResetForm()
        {
            _currentUser = new clsUser();
            lblFormTitle.Text = "إضافة مستخدم جديد";
            lblUserID.Text = "[جديد]";
            cmbEmployees.SelectedIndex = -1;
            cmbRoles.SelectedIndex = -1;
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkIsActive.IsChecked = true;
            btnSave.Content = "💾 حفظ البيانات";
        }

        private void _LoadUser(int id)
        {
            clsUser user = clsUser.Find(id);
            if (user == null)
            {
                MessageBox.Show("المستخدم غير موجود.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                OnClose?.Invoke(false);
                return;
            }

            _currentUser = user;
            lblFormTitle.Text = _IsSelfEditing ? "✏️ تعديل حسابي" : "✏️ تعديل مستخدم";
            lblUserID.Text = _currentUser.UserID.ToString();
            cmbEmployees.SelectedValue = _currentUser.EmployeeID;
            cmbRoles.SelectedValue = _currentUser.RoleID;
            txtUsername.Text = _currentUser.Username;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkIsActive.IsChecked = _currentUser.IsActive;
            btnSave.Content = "💾 تحديث البيانات";
        }

        private bool _Validate()
        {
            if (!_IsSelfEditing && cmbEmployees.SelectedValue == null)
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

            if (!_userID.HasValue && string.IsNullOrWhiteSpace(txtPassword.Password))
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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!_Validate()) return;

            try
            {
                if (!_IsSelfEditing)
                {
                    if (cmbEmployees.SelectedValue != null)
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
                        if (updated != null) clsUserSession.Login(updated);
                        OnAccountUpdated?.Invoke();
                    }

                    MessageBox.Show("تم الحفظ بنجاح.", "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
                    OnClose?.Invoke(true);
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnSave_Click));
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => OnClose?.Invoke(false);
        private void BtnBack_Click(object sender, RoutedEventArgs e) => OnClose?.Invoke(false);
    }
}