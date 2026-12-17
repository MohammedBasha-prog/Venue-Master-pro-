using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class ucRolesManagement : UserControl
    {
        private DataTable _dtAllRoles;
        private ContentControl _host;

        public ucRolesManagement()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _LoadRolesData();
        }

        private void _LoadRolesData()
        {
            try
            {
                bool onlyActive = chkOnlyActiveRoles.IsChecked == true;
                _dtAllRoles = clsRole.GetAllRoles(onlyActive);
                dgvRoles.ItemsSource = _dtAllRoles?.DefaultView;
                _ApplySearchFilter();
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(_LoadRolesData));
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات الأدوار:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _ApplySearchFilter()
        {
            if (_dtAllRoles == null)
            {
                lblTotalRolesCount.Text = "إجمالي الأدوار: 0";
                return;
            }

            string filter = txtSearchRoles.Text?.Trim().Replace("'", "''") ?? string.Empty;
            _dtAllRoles.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? string.Empty
                : $"RoleName LIKE '%{filter}%' OR Description LIKE '%{filter}%'";

            lblTotalRolesCount.Text = $"إجمالي الأدوار: {_dtAllRoles.DefaultView.Count}";
        }

        private void _OpenAddEditView(int? roleID)
        {
            _host = this.Parent as ContentControl;
            if (_host == null)
            {
                MessageBox.Show("تعذر فتح شاشة الإضافة/التعديل لأن الحاوية الأب ليست ContentControl.",
                    "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ucAddEditRole frm = new ucAddEditRole(roleID);
            frm.OnClose = _CloseAddEditView;
            _host.Content = frm;
        }

        private void _CloseAddEditView(bool isSaved)
        {
            if (_host == null)
                return;

            _host.Content = this;

            if (isSaved)
                _LoadRolesData();
        }

        private DataRowView _GetRowFromButton(object sender)
        {
            if (sender is FrameworkElement element && element.DataContext is DataRowView rowView)
            {
                dgvRoles.SelectedItem = rowView;
                return rowView;
            }

            return dgvRoles.SelectedItem as DataRowView;
        }

        private void BtnAddNewRole_Click(object sender, RoutedEventArgs e)
        {
            _OpenAddEditView(null);
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int roleID = Convert.ToInt32(row["RoleID"]);
            _OpenAddEditView(roleID);
        }

        private void BtnGridDelete_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            DataRowView row = _GetRowFromButton(sender);
            if (row == null) return;

            int roleID = Convert.ToInt32(row["RoleID"]);
            string roleName = row["RoleName"]?.ToString() ?? string.Empty;

            var result = MessageBox.Show(
                $"هل أنت متأكد من حذف/تعطيل الدور الوظيفي:\n({roleName})؟",
                "تأكيد العملية",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                if (clsRole.DeleteRole(roleID))
                {
                    MessageBox.Show("تم تنفيذ العملية بنجاح.",
                        "تم", MessageBoxButton.OK, MessageBoxImage.Information);
                    _LoadRolesData();
                }
                else
                {
                    MessageBox.Show("تعذر حذف أو تعطيل الدور الوظيفي.",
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

        private void TxtSearchRoles_TextChanged(object sender, TextChangedEventArgs e)
        {
            _ApplySearchFilter();
        }

        private void FilterRoles_Changed(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
                _LoadRolesData();
        }
    }
}