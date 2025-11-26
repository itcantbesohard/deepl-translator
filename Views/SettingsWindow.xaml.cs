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
using System.Windows.Shapes;

namespace pplus_deepl_translator
{
    /// <summary>
    /// Interaction logic for SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            var apiKey = Properties.Settings.Default.ApiKey;
            char[] apiKeyChars = apiKey?.ToCharArray() ?? Array.Empty<char>();
            // show only first 4 and last 4 characters of the API key, rest replaced with asterisks
            string text = apiKeyChars.Length > 8
                ? new string(apiKeyChars.Take(4).ToArray()) + new string('*', apiKeyChars.Length - 8) + new string(apiKeyChars.Skip(apiKeyChars.Length - 4).ToArray())
                : apiKey;
            ApiKeyTextBox.Text = text;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.ApiKey = ApiKeyTextBox.Text;
            Properties.Settings.Default.Save();
            MessageBox.Show("Settings saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
    }
}
