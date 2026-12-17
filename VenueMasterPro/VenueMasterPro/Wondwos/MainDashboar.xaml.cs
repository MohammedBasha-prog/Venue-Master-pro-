using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using VenueMasterPro.BLL;

namespace VenueMasterPro
{
    public partial class MainDashboard : Window
    {
        private Button _currentActiveButton = null;

        private static readonly Brush ActiveBackgroundBrush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDBEAFE"));

        private static readonly Brush ActiveForegroundBrush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF1E3A8A"));

        public MainDashboard()
        {
            InitializeComponent();
            CheckUserRole();
            LoadDefaultDashboard();
        }

        // التحقق من الصلاحيات لإظهار أو إخفاء الأزرار حسب المستخدم الحالي
        private void CheckUserRole()
        {
            if (btnAddUser != null)
            {
                btnAddUser.Visibility = clsUserSession.HasPermission("USERS_VIEW")
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        // دالة مساعدة للتحقق من صلاحية فتح شاشة معينة وعرض رسالة تنبيه إذا لم تتوفر
        private bool _CanOpenScreen(string permissionCode, string screenName)
        {
            if (clsUserSession.HasPermission(permissionCode))
                return true;

            MessageBox.Show($"ليس لديك صلاحية للوصول إلى {screenName}.",
                "صلاحية غير متوفرة", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        private void LoadDefaultDashboard()
        {
            MainContentArea.Content = new DashboardView();
            HighlightActiveButton(btnDashboard);
        }

        private void HighlightActiveButton(Button clickedButton)
        {
            if (_currentActiveButton != null)
            {
                _currentActiveButton.ClearValue(BackgroundProperty);
                _currentActiveButton.ClearValue(ForegroundProperty);
            }

            _currentActiveButton = clickedButton;
            if (_currentActiveButton != null)
            {
                _currentActiveButton.Background = ActiveBackgroundBrush;
                _currentActiveButton.Foreground = ActiveForegroundBrush;
            }
        }

        private void btnDashboard_Click_1(object sender, RoutedEventArgs e)
        {
            BtnDashboard_Click(sender, e);
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = new DashboardView();
            HighlightActiveButton(btnDashboard);
        }

        private void BtnReservations_Click(object sender, RoutedEventArgs e)
        {
            // MainContentArea.Content = new ReservationsView();
            HighlightActiveButton(sender as Button);
        }

        private void BtnSettingsMenu_Click(object sender, RoutedEventArgs e)
        {
            if (pnlSettingsSubMenu.Visibility == Visibility.Collapsed)
            {
                pnlSettingsSubMenu.Visibility = Visibility.Visible;
                txtSettingsArrow.Text = "▲";
            }
            else
            {
                pnlSettingsSubMenu.Visibility = Visibility.Collapsed;
                txtSettingsArrow.Text = "▼";
            }
        }

        private void BtnAccountMenu_Click(object sender, RoutedEventArgs e)
        {
            if (pnlAccountSubMenu.Visibility == Visibility.Collapsed)
            {
                pnlAccountSubMenu.Visibility = Visibility.Visible;
                txtArrow.Text = "▲";
            }
            else
            {
                pnlAccountSubMenu.Visibility = Visibility.Collapsed;
                txtArrow.Text = "▼";
            }
        }

        private void BtnPermissions_Click(object sender, RoutedEventArgs e)
        {
            if (!_CanOpenScreen("PERMISSIONS_MANAGE", "إدارة الصلاحيات"))
                return;

            MainContentArea.Content = new ucPermissionsManagement();
            HighlightActiveButton(btnPermissions);
        }

        private void BtnRoles_Click(object sender, RoutedEventArgs e)
        {
            if (!_CanOpenScreen("ROLES_MANAGE", "إدارة الأدوار"))
                return;

            MainContentArea.Content = new ucRolesManagement();
            HighlightActiveButton(btnRoles);
        }

        private void BtnAddAccount_Click(object sender, RoutedEventArgs e)
        {
            if (!_CanOpenScreen("USERS_VIEW", "إدارة المستخدمين"))
                return;

            MainContentArea.Content = new ucUsersManagement();
            HighlightActiveButton(sender as Button);
        }

        private void BtnEditAccount_Click(object sender, RoutedEventArgs e)
        {
            ucUsersManagement editUserView = new ucUsersManagement(clsUserSession.CurrentUserID);
            MainContentArea.Content = editUserView;
            HighlightActiveButton(sender as Button);
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            if (!_CanOpenScreen("EMPLOYEES_VIEW", "إدارة الموظفين"))
                return;

            MainContentArea.Content = new ucEmployeesManagement();
            HighlightActiveButton(sender as Button);
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void BtnClose_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // تفريغ جلسة المستخدم الحالي وإعادة رقم الجلسة إلى 1
            clsUserSession.Logout();

            new MainWindow().Show();
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // ضبط أبعاد النافذة لتتناسب مع مقاس شاشة اللابتوب المتاحة
            var workArea = SystemParameters.WorkArea;
            this.Width = workArea.Width * 0.92;
            this.Height = workArea.Height * 0.92;
            this.Left = workArea.Left + (workArea.Width - this.Width) / 2;
            this.Top = workArea.Top + (workArea.Height - this.Height) / 2;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
                RootGrid.Margin = new Thickness(10);
                MainWindowBorder.CornerRadius = new CornerRadius(16);
                btnMaximize.Content = "🗖";
            }
            else
            {
                // منع النافذة من تغطية شريط المهام عند التكبير مع WindowStyle=None
                this.MaxHeight = SystemParameters.WorkArea.Height + 12;
                this.MaxWidth = SystemParameters.WorkArea.Width + 12;
                this.WindowState = WindowState.Maximized;
                RootGrid.Margin = new Thickness(0);
                MainWindowBorder.CornerRadius = new CornerRadius(0);
                btnMaximize.Content = "🗗";
            }
        }

        private void HeaderGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                // النقر المزدوج للتكبير أو الاستعادة
                if (e.ClickCount == 2)
                {
                    BtnMaximize_Click(sender, e);
                }
                else if (this.WindowState == WindowState.Normal)
                {
                    this.DragMove();
                }
            }
        }


        private void BtnCustomers_Click(object sender, RoutedEventArgs e)
        {
            if (!_CanOpenScreen("CUSTOMERS_VIEW", "إدارة العملاء"))
                return;

            ucCustomersManagement customersView = new ucCustomersManagement(false);
            customersView.OnClose = (hasChanges) =>
            {
                LoadDefaultDashboard();
            };

            MainContentArea.Content = customersView;
            HighlightActiveButton(btnCustomers);
        }


    }
}