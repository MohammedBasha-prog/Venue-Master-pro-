using System;
using System.Windows;
using VenueMasterPro.BLL;
using VenueMasterPro.DAL;

namespace VenueMasterPro
{
    public partial class MainWindow : Window
    {
        private bool isPasswordVisible = false;

        public MainWindow()
        {
            InitializeComponent();
            _LoadSavedCredentials();
        }

        // this function upload  username and pasword if the user chose remeber me 
        private void _LoadSavedCredentials()
        {
            string savedUsername = string.Empty;
            string savedPassword = string.Empty;

            if (clsGlobal.GetStoredCredential(ref savedUsername, ref savedPassword))
            {
                txtUsername.Text = savedUsername;
                txtPassword.Password = savedPassword;
                txtVisiblePassword.Text = savedPassword;
                chkRememberMe.IsChecked = true;
            }
        }

        // قراءة كلمة المرور سواء كانت في حقل PasswordBox أو في حقل النص الظاهر
        private string _GetEnteredPassword()
        {
            if (isPasswordVisible)
                return txtVisiblePassword.Text;
            else
                return txtPassword.Password;
        }

        // تفريغ حقلي كلمة المرور معاً
        private void _ClearPasswordFields()
        {
            txtPassword.Clear();
            txtVisiblePassword.Clear();
        }

        // زر إغلاق التطبيق
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // زر إظهار/إخفاء كلمة المرور
        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (!isPasswordVisible)
            {
                // إظهار النص
                txtVisiblePassword.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtVisiblePassword.Visibility = Visibility.Visible;
                isPasswordVisible = true;
                btnShowPassword.Foreground = System.Windows.Media.Brushes.DodgerBlue;
            }
            else
            {
                // إخفاء النص
                txtPassword.Password = txtVisiblePassword.Text;
                txtVisiblePassword.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                isPasswordVisible = false;
                btnShowPassword.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        // زر تسجيل الدخول
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = _GetEnteredPassword();
            
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "تنبيه",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            try
            {
                clsUser loggedInUser = clsUser.GetAuthenticatedUser(username, password);
            
                if (loggedInUser == null)
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة أو الحساب غير نشط.",
                        "فشل الدخول", MessageBoxButton.OK, MessageBoxImage.Error);
                    _ClearPasswordFields();
                    return;
                }
            
                // حفظ الجلسة وتمرير UserID تلقائياً إلى SESSION_CONTEXT
                clsUserSession.Login(loggedInUser);

                bool rememberMe = chkRememberMe.IsChecked == true;
                clsGlobal.RememberUsernameAndPassword(username, password, rememberMe);

                // إظهار الصفحة الرئيسية وإغلاق نافذة الدخول
                MainDashboard dashboard = new MainDashboard();
                dashboard.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex, nameof(BtnLogin_Click));
                MessageBox.Show($"حدث خطأ أثناء الاتصال بقاعدة البيانات:\n{ex.Message}",
                    "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}