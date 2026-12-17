using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;

namespace VenueMasterPro
{
    public partial class ucPermissionsManagement : UserControl
    {
        private clsPermission _selectedPermission;
        private DataTable _dtAllPermissions;

        public Action<bool> OnClose;
        private bool _hasChanges = false;

        public ucPermissionsManagement()
        {
            InitializeComponent();
        }

        public ucPermissionsManagement(bool showBackButton = false)
        {
            InitializeComponent();
            btnBack.Visibility = showBackButton ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _LoadPermissionsData();
            _ResetForm();
        }

        private void _LoadPermissionsData()
        {
            try
            {
                bool onlyActive = chkOnlyActiveFilter.IsChecked == true;
                _dtAllPermissions = clsPermission.GetAllPermissions(onlyActive);
                dgvPermissions.ItemsSource = _dtAllPermissions.DefaultView;
                lblTotalCount.Text = $"إجمالي الصلاحيات: {_dtAllPermissions.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل الصلاحيات:\n{ex.Message}", "خطأ",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _ResetForm()
        {
            _selectedPermission = null;
            lblFormTitle.Text = "🛡️ اختر صلاحية من الجدول لتحديث وصفها أو حالتها";
            lblPermissionID.Text = "-";
            txtPermissionName.Clear();
            txtPermissionCode.Clear();
            txtDescription.Clear();
            chkIsActive.IsChecked = false;
            btnSave.IsEnabled = false;
        }

        private void _LoadPermissionForEdit(int permissionID)
        {
            clsPermission permission = clsPermission.Find(permissionID);
            if (permission == null)
            {
                MessageBox.Show("لم يتم العثور على الصلاحية المطلوبة.", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _selectedPermission = permission;
            lblFormTitle.Text = $"✏️ تعديل الصلاحية: {_selectedPermission.PermissionCode}";
            lblPermissionID.Text = _selectedPermission.PermissionID.ToString();
            txtPermissionName.Text = _selectedPermission.PermissionName;
            txtPermissionCode.Text = _selectedPermission.PermissionCode;
            txtDescription.Text = _selectedPermission.Description;
            chkIsActive.IsChecked = _selectedPermission.IsActive;
            btnSave.IsEnabled = true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPermission == null)
            {
                MessageBox.Show("يرجى اختيار صلاحية من الجدول أولاً.", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // لا نسمح بتغيير PermissionCode أو PermissionName لأنهما عقد برمجي ثابت
                _selectedPermission.Description = txtDescription.Text.Trim();
                _selectedPermission.IsActive = chkIsActive.IsChecked == true;

                if (_selectedPermission.Save())
                {
                    MessageBox.Show("تم تحديث بيانات الصلاحية بنجاح.", "نجاح",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    _hasChanges = true;
                    _LoadPermissionsData();
                    _ResetForm();
                }
                else
                {
                    MessageBox.Show("تعذر تحديث بيانات الصلاحية.", "خطأ",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه من النظام",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _ResetForm();
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is DataRowView row)
            {
                int permissionID = Convert.ToInt32(row["PermissionID"]);
                _LoadPermissionForEdit(permissionID);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_dtAllPermissions == null) return;

            string filterText = txtSearch.Text.Trim().Replace("'", "''");
            _dtAllPermissions.DefaultView.RowFilter = string.IsNullOrEmpty(filterText)
                ? string.Empty
                : $"PermissionName LIKE '%{filterText}%' OR PermissionCode LIKE '%{filterText}%' OR Description LIKE '%{filterText}%'";
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
                _LoadPermissionsData();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            OnClose?.Invoke(_hasChanges);
        }
    }
}