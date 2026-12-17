using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using VenueMasterPro.BLL;

namespace VenueMasterPro
{
    public partial class ucCustomersManagement : UserControl
    {
        public Action<bool> OnClose;
        public Action<object, int> DataBack;

        private DataTable _dtCustomers;
        private clsCustomer _currentCustomer;
        private bool _hasChanges = false;

        public ucCustomersManagement(bool showBackButton = false)
        {
            InitializeComponent();
            btnBack.Visibility = showBackButton ? Visibility.Visible : Visibility.Collapsed;
            _ResetForm();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _LoadCustomersList();
        }

        private void _LoadCustomersList()
        {
            try
            {
                _dtCustomers = clsCustomer.GetAllCustomers();
                dgvCustomers.ItemsSource = _dtCustomers.DefaultView;
                lblTotalCustomersCount.Text = $"إجمالي العملاء: {_dtCustomers.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات العملاء:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _ResetForm()
        {
            _currentCustomer = new clsCustomer();
            lblFormTitle.Text = "📝 بيانات العميل (إضافة جديد)";
            lblCustomerID.Text = "[جديد]";
            lblCreatedDate.Text = DateTime.Now.ToString("yyyy/MM/dd");

            txtFirstName.Clear();
            txtSecondName.Clear();
            txtThirdName.Clear();
            txtLastName.Clear();
            txtIdentityNumber.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            btnSave.Content = "💾 حفظ البيانات";
            txtFirstName.Focus();
        }

        private bool _ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSecondName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم الأول والثاني واللقب.", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("يرجى إدخال رقم الهاتف.", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!_ValidateInputs())
                return;

            try
            {
                _currentCustomer.FirstName = txtFirstName.Text.Trim();
                _currentCustomer.SecondName = txtSecondName.Text.Trim();
                _currentCustomer.ThirdName = txtThirdName.Text.Trim();
                _currentCustomer.LastName = txtLastName.Text.Trim();
                _currentCustomer.IdentityNumber = txtIdentityNumber.Text.Trim();
                _currentCustomer.Phone = txtPhone.Text.Trim();
                _currentCustomer.Address = txtAddress.Text.Trim();

                if (_currentCustomer.Save())
                {
                    MessageBox.Show("تم حفظ بيانات العميل بنجاح.", "نجاح",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    int savedId = _currentCustomer.CustomerID;
                    _hasChanges = true;
                    _LoadCustomersList();
                    _ResetForm();
                    DataBack?.Invoke(this, savedId);
                }
                else
                {
                    MessageBox.Show("تعذر حفظ بيانات العميل.", "خطأ",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه من النظام",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            _ResetForm();
        }

        private void TxtSearchCustomers_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_dtCustomers == null) return;

            string filter = txtSearchCustomers.Text.Trim().Replace("'", "''");
            _dtCustomers.DefaultView.RowFilter = string.IsNullOrEmpty(filter)
                ? string.Empty
                : $"FullName LIKE '%{filter}%' OR Phone LIKE '%{filter}%' OR IdentityNumber LIKE '%{filter}%' OR Address LIKE '%{filter}%'";
        }

        private void BtnGridEdit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is DataRowView row)
            {
                int customerId = Convert.ToInt32(row["CustomerID"]);
                _currentCustomer = clsCustomer.Find(customerId);
                if (_currentCustomer == null) return;

                lblFormTitle.Text = "✏️ تعديل بيانات العميل";
                lblCustomerID.Text = _currentCustomer.CustomerID.ToString();
                lblCreatedDate.Text = _currentCustomer.CreatedDate.ToString("yyyy/MM/dd");

                txtFirstName.Text = _currentCustomer.FirstName;
                txtSecondName.Text = _currentCustomer.SecondName;
                txtThirdName.Text = _currentCustomer.ThirdName;
                txtLastName.Text = _currentCustomer.LastName;
                txtIdentityNumber.Text = _currentCustomer.IdentityNumber;
                txtPhone.Text = _currentCustomer.Phone;
                txtAddress.Text = _currentCustomer.Address;

                btnSave.Content = "💾 تحديث البيانات";
            }
        }

        private void BtnGridDelete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is DataRowView row)
            {
                int customerId = Convert.ToInt32(row["CustomerID"]);
                if (MessageBox.Show("هل أنت متأكد من حذف بيانات هذا العميل؟", "تأكيد الحذف",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (clsCustomer.DeleteCustomer(customerId))
                        {
                            MessageBox.Show("تم حذف العميل بنجاح.", "نجاح",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            _hasChanges = true;
                            _LoadCustomersList();
                            if (_currentCustomer?.CustomerID == customerId)
                                _ResetForm();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "تنبيه من النظام",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            OnClose?.Invoke(_hasChanges);
        }
    }
}