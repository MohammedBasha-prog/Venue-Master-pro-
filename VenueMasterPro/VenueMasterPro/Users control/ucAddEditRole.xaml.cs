using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class ucAddEditRole : UserControl
    {
        public class PermissionItem : INotifyPropertyChanged
        {
            public int PermissionID { get; set; }
            public string PermissionName { get; set; }
            public string PermissionCode { get; set; }

            private bool _isSelected;
            public bool IsSelected
            {
                get { return _isSelected; }
                set
                {
                    _isSelected = value;
                    if (PropertyChanged != null)
                    {
                        PropertyChanged(this, new PropertyChangedEventArgs("IsSelected"));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
        }

        public Action<bool> OnClose;

        private readonly int? _roleID;
        private clsRole _currentRole = new clsRole();

        private List<PermissionItem> _allPermissions = new List<PermissionItem>();

        public ucAddEditRole(int? roleID = null)
        {
            InitializeComponent();
            _roleID = roleID;
        }

        private bool _isInitialized = false;

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isInitialized)
                return;

            _isInitialized = true;

            if (_roleID.HasValue)
                _LoadRoleForEdit(_roleID.Value);
            else
                _ResetForm();
        }

        private void _LoadPermissionsFromMatrix(int roleID)
        {
            _allPermissions.Clear();
            DataTable dt = clsRole.GetPermissionsMatrix(roleID);

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    bool isAssigned = row.Table.Columns.Contains("IsAssigned") && row["IsAssigned"] != DBNull.Value
                        ? Convert.ToBoolean(row["IsAssigned"])
                        : (row.Table.Columns.Contains("IsSelected") && row["IsSelected"] != DBNull.Value && Convert.ToBoolean(row["IsSelected"]));

                    _allPermissions.Add(new PermissionItem
                    {
                        PermissionID = Convert.ToInt32(row["PermissionID"]),
                        PermissionName = row["PermissionName"]?.ToString() ?? string.Empty,
                        PermissionCode = row["PermissionCode"]?.ToString() ?? string.Empty,
                        IsSelected = isAssigned
                    });
                }
            }

            _ApplyPermissionsFilter();
            _UpdateSelectedCount();
        }

        private void _ApplyPermissionsFilter()
        {
            string filter = txtSearchPermissions.Text?.Trim().ToLower() ?? string.Empty;
            if (string.IsNullOrEmpty(filter))
            {
                lstPermissions.ItemsSource = _allPermissions;
            }
            else
            {
                lstPermissions.ItemsSource = _allPermissions
                    .Where(p => (!string.IsNullOrEmpty(p.PermissionName) && p.PermissionName.ToLower().Contains(filter)) ||
                                (!string.IsNullOrEmpty(p.PermissionCode) && p.PermissionCode.ToLower().Contains(filter)))
                    .ToList();
            }

            _SyncSelectAllCheckBox();
        }

        private void _ResetForm()
        {
            _currentRole = new clsRole();
            lblFormTitle.Text = "إضافة دور وظيفي جديد";
            lblRoleID.Text = "[جديد]";
            txtRoleName.Clear();
            txtDescription.Clear();
            chkIsActive.IsChecked = true;
            txtSearchPermissions.Clear();

            _LoadPermissionsFromMatrix(-1);

            chkSelectAllPermissions.IsChecked = false;
            btnSave.Content = "💾 حفظ البيانات";
            txtRoleName.Focus();
        }

        private void _LoadRoleForEdit(int roleID)
        {
            clsRole role = clsRole.Find(roleID);
            if (role == null)
            {
                MessageBox.Show("لم يتم العثور على الدور المطلوب!",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                OnClose?.Invoke(false);
                return;
            }

            _currentRole = role;
            lblFormTitle.Text = "✏️ تعديل الدور الوظيفي وصلاحياته";
            lblRoleID.Text = _currentRole.RoleID.ToString();
            txtRoleName.Text = _currentRole.RoleName;
            txtDescription.Text = _currentRole.Description;
            chkIsActive.IsChecked = _currentRole.IsActive;
            txtSearchPermissions.Clear();

            _LoadPermissionsFromMatrix(roleID);

            btnSave.Content = "💾 تحديث البيانات";
            txtRoleName.Focus();
        }

        private void _UpdateSelectedCount()
        {
            int count = _allPermissions.Count(p => p.IsSelected);
            lblSelectedPermissionsCount.Text = $"المحددة: {count}";
        }

        private void _SyncSelectAllCheckBox()
        {
            if (lstPermissions.ItemsSource is IEnumerable<PermissionItem> visibleItems)
            {
                var list = visibleItems.ToList();
                chkSelectAllPermissions.IsChecked = list.Count > 0 && list.All(p => p.IsSelected);
            }
            else
            {
                chkSelectAllPermissions.IsChecked = false;
            }
        }

        private void TxtSearchPermissions_TextChanged(object sender, TextChangedEventArgs e)
        {
            _ApplyPermissionsFilter();
        }

        private void ChkSelectAllPermissions_Click(object sender, RoutedEventArgs e)
        {
            bool checkAll = chkSelectAllPermissions.IsChecked == true;
            if (lstPermissions.ItemsSource is IEnumerable<PermissionItem> visibleItems)
            {
                foreach (var item in visibleItems)
                    item.IsSelected = checkAll;
            }
            _UpdateSelectedCount();
        }

        private void PermissionCheckBox_Click(object sender, RoutedEventArgs e)
        {
            _UpdateSelectedCount();
            _SyncSelectAllCheckBox();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الدور الوظيفي.",
                    "حقل مطلوب", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtRoleName.Focus();
                return;
            }

            try
            {
                _currentRole.RoleName = txtRoleName.Text.Trim();
                _currentRole.Description = txtDescription.Text.Trim();
                _currentRole.IsActive = chkIsActive.IsChecked == true;

                List<int> selectedPermissionIDs = _allPermissions
                    .Where(p => p.IsSelected)
                    .Select(p => p.PermissionID)
                    .ToList();

                if (_currentRole.SaveWithPermissions(selectedPermissionIDs))
                {
                    MessageBox.Show("تم حفظ بيانات الدور وصلاحياته بنجاح.",
                        "نجاح", MessageBoxButton.OK, MessageBoxImage.Information);
                    OnClose?.Invoke(true);
                }
                else
                {
                    MessageBox.Show("تعذر حفظ بيانات الدور الوظيفي.",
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