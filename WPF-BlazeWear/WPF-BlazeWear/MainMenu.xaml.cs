using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WPF_BlazeWear
{
    /// <summary>
    /// Interaction logic for MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window
    {
        private readonly double WomenTarget = 260;
        private readonly double MenTarget = 220;
        private readonly double KidsTarget = 260;

        // short animation duration
        private readonly TimeSpan AnimDuration = TimeSpan.FromMilliseconds(260);

        // track mouse presence to avoid flicker
        private bool overWomenBtn = false;
        private bool overWomenPanel = false;

        private bool overMenBtn = false;
        private bool overMenPanel = false;

        private bool overKidsBtn = false;
        private bool overKidsPanel = false;
        public MainMenu()
        {
            InitializeComponent();

            PanelWomen.MouseEnter += (s, e) => { overWomenPanel = true; };
            PanelWomen.MouseLeave += (s, e) => { overWomenPanel = false; CollapseIfNeeded(); };

            PanelMen.MouseEnter += (s, e) => { overMenPanel = true; };
            PanelMen.MouseLeave += (s, e) => { overMenPanel = false; CollapseIfNeeded(); };

            PanelKids.MouseEnter += (s, e) => { overKidsPanel = true; };
            PanelKids.MouseLeave += (s, e) => { overKidsPanel = false; CollapseIfNeeded(); };

            // ensure search box isn't clipped (vertical center)
            SearchBox.VerticalContentAlignment = VerticalAlignment.Center;
        }

        private void AnimateOpen(FrameworkElement panel, double targetHeight)
        {
            panel.Visibility = Visibility.Visible;
            DoubleAnimation a = new DoubleAnimation
            {
                From = 0,
                To = targetHeight,
                Duration = new Duration(AnimDuration),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            panel.BeginAnimation(HeightProperty, a);
        }

        // generic animate close
        private void AnimateClose(FrameworkElement panel)
        {
            DoubleAnimation a = new DoubleAnimation
            {
                From = panel.ActualHeight,
                To = 0,
                Duration = new Duration(AnimDuration),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
            };
            a.Completed += (s, e) =>
            {
                panel.Visibility = Visibility.Collapsed;
            };
            panel.BeginAnimation(HeightProperty, a);
        }

        // collapse panels if mouse left both button and panel
        private void CollapseIfNeeded()
        {
            if (!overWomenBtn && !overWomenPanel && PanelWomen.Visibility == Visibility.Visible)
            {
                AnimateClose(PanelWomen);
            }
            if (!overMenBtn && !overMenPanel && PanelMen.Visibility == Visibility.Visible)
            {
                AnimateClose(PanelMen);
            }
            if (!overKidsBtn && !overKidsPanel && PanelKids.Visibility == Visibility.Visible)
            {
                AnimateClose(PanelKids);
            }
        }

        // ---------------- Women handlers ----------------
        private void BtnWomen_MouseEnter(object sender, MouseEventArgs e)
        {
            overWomenBtn = true;
            // hide others
            if (PanelMen.Visibility == Visibility.Visible) AnimateClose(PanelMen);
            if (PanelKids.Visibility == Visibility.Visible) AnimateClose(PanelKids);
            AnimateOpen(PanelWomen, WomenTarget);
        }

        private void BtnButton_MouseLeave(object sender, MouseEventArgs e)
        {
            // general leave for buttons: set flags then schedule check
            // check which button left
            var btn = sender as FrameworkElement;
            if (btn == BtnWomen) overWomenBtn = false;
            if (btn == BtnMen) overMenBtn = false;
            if (btn == BtnKids) overKidsBtn = false;
            // small delay to allow mouse to enter panel
            var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
            t.Tick += (s, ev) =>
            {
                t.Stop();
                CollapseIfNeeded();
            };
            t.Start();
        }

        private void PanelWomen_MouseEnter(object sender, MouseEventArgs e)
        {
            overWomenPanel = true;
        }

        private void PanelWomen_MouseLeave(object sender, MouseEventArgs e)
        {
            overWomenPanel = false;
            // small delay
            var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
            t.Tick += (s, ev) =>
            {
                t.Stop();
                CollapseIfNeeded();
            };
            t.Start();
        }

        // ---------------- Men handlers ----------------
        private void BtnMen_MouseEnter(object sender, MouseEventArgs e)
        {
            overMenBtn = true;
            if (PanelWomen.Visibility == Visibility.Visible) AnimateClose(PanelWomen);
            if (PanelKids.Visibility == Visibility.Visible) AnimateClose(PanelKids);
            AnimateOpen(PanelMen, MenTarget);
        }

        private void PanelMen_MouseEnter(object sender, MouseEventArgs e)
        {
            overMenPanel = true;
        }

        private void PanelMen_MouseLeave(object sender, MouseEventArgs e)
        {
            overMenPanel = false;
            var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
            t.Tick += (s, ev) =>
            {
                t.Stop();
                CollapseIfNeeded();
            };
            t.Start();
        }

        // ---------------- Kids handlers ----------------
        private void BtnKids_MouseEnter(object sender, MouseEventArgs e)
        {
            overKidsBtn = true;
            if (PanelWomen.Visibility == Visibility.Visible) AnimateClose(PanelWomen);
            if (PanelMen.Visibility == Visibility.Visible) AnimateClose(PanelMen);
            AnimateOpen(PanelKids, KidsTarget);
        }

        private void PanelKids_MouseEnter(object sender, MouseEventArgs e)
        {
            overKidsPanel = true;
        }

        private void PanelKids_MouseLeave(object sender, MouseEventArgs e)
        {
            overKidsPanel = false;
            var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
            t.Tick += (s, ev) =>
            {
                t.Stop();
                CollapseIfNeeded();
            };
            t.Start();
        }

        // ---------------- Other buttons (placeholders) ----------------
        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("New page");
        }

        private void BtnInfluencers_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Influencers' Faves");
        }

        private void BtnWeb_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Web");
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            AboutUs aboutUs = new AboutUs();
            aboutUs.Show();
            this.Hide();
        }

        private void Favorites_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Favorites");
        }

        private void Account_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Owner = this;    // Center on MainMenu
            login.ShowDialog();    // Modal style — block until closed
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Cart");
        }

        private void Language_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Language menu");
        }
    }
}
