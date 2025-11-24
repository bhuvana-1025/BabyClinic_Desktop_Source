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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Windows.Interactivity;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for AutoCompleteTextBox.xaml
    /// </summary>
    public partial class AutoCompleteTextBoxUserControl : UserControl
    {
        private List<string> autoSuggestionList = new List<string>();
        public AutoCompleteTextBoxUserControl()
        {
            InitializeComponent();
        }

        public List<string> AutoSuggestionList
        {
            get { return this.autoSuggestionList; }
            set { this.autoSuggestionList = value; }
        }

        private void OpenAutoSuggestionBox()
        {
            try
            {
                // Enable.  
                this.autoListPopup.Visibility = Visibility.Visible;
                this.autoListPopup.IsOpen = true;
                this.autoList.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                // Info.  
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.Write(ex);
            }
        }

        private void CloseAutoSuggestionBox()
        {
            try
            {
                // Enable.  
                this.autoListPopup.Visibility = Visibility.Collapsed;
                this.autoListPopup.IsOpen = false;
                this.autoList.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                // Info.  
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.Write(ex);
            }
        }

        private void AutoTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    bListBoxSelection = true;
            //    // Verification.  
            //    if (string.IsNullOrEmpty(this.autoTextBox.Text))
            //    {
            //        // Disable.  
            //        //this.CloseAutoSuggestionBox();

            //        // Info.  
            //        return;
            //    }

            //    // Enable.  
            //    this.OpenAutoSuggestionBox();
            //    if(!bListBoxSelection)
            //    // Settings.  
            //         this.autoList.ItemsSource = this.AutoSuggestionList.Where(p => p.ToLower().StartsWith(this.autoTextBox.Text.ToLower())).ToList();
            //}
            //catch (Exception ex)
            //{
            //    // Info.  
            //    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            //    Console.Write(ex);
            //}
        }

        private void AutoList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // Verification.  
                if (this.autoList.SelectedIndex <= -1)
                {
                    // Disable.  
                    //this.CloseAutoSuggestionBox();
                    this.autoTextBox.Text = "";
                    // Info.  
                    return;
                }

                // Disable.  
               // this.CloseAutoSuggestionBox();

                // Settings.  
                this.autoTextBox.Text = this.autoList.SelectedItem.ToString();
               // this.autoList.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                // Info.  
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.Write(ex);
            }
        }


        private void autoTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
           
            if (e.Key == Key.Enter)
            {
                this.autoTextBox.Text = this.autoList.SelectedItem.ToString();
                this.CloseAutoSuggestionBox();
            }
        }

        private void autoTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            this.OpenAutoSuggestionBox();
            this.autoList.ItemsSource = this.AutoSuggestionList.Where(p => p.ToLower().StartsWith(this.autoTextBox.Text.ToLower())).ToList();
        }

        private void autoList_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                this.autoTextBox.Text = this.autoList.SelectedItem.ToString();
                this.CloseAutoSuggestionBox();
            }
        }

        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        //{
        //    if (keyData == Keys.Down)
        //    {
        //        //Perform validations and so on then
        //        this.listBox1.SelectedIndex = this.listBox1.SelectedIndex + 1;
        //        return true;
        //    }
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}
    }
    class KeyDownFocusAction : TriggerAction<UIElement>
    {
        public static readonly DependencyProperty KeyProperty =
            DependencyProperty.Register("Key", typeof(Key), typeof(KeyDownFocusAction));
        public Key Key
        {
            get { return (Key)GetValue(KeyProperty); }
            set { SetValue(KeyProperty, value); }
        }

        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.Register("Target", typeof(UIElement), typeof(KeyDownFocusAction), new UIPropertyMetadata(null));
        public UIElement Target
        {
            get { return (UIElement)GetValue(TargetProperty); }
            set { SetValue(TargetProperty, value); }
        }

        protected override void Invoke(object parameter)
        {
            if (Keyboard.IsKeyDown(Key))
            {
                Target.Focus();
               
            }
        }
    }
}
