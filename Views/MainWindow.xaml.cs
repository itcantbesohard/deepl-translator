using DeepL;
using Microsoft.Identity.Client;
using Microsoft.Win32;
using pplus_deepl_translator.Models;
using pplus_deepl_translator.Services;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace pplus_deepl_translator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AuthenticationResult _authResult;
        private readonly SsoService _ssoService = new SsoService();
        List<FileInfo> inputFileInfos = new List<FileInfo>();
        List<string> outputFilePaths = new List<string>();
        string authKey = Properties.Settings.Default.ApiKey;

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI(false);
            SetLanguages();
            _ = TrySilentLogin();
        }
        private void UpdateUI(bool isLoggedIn)
        {

            FilesGrid.IsEnabled = isLoggedIn;
            TextGrid.IsEnabled = isLoggedIn;
            SettingsMenuItem.IsEnabled = isLoggedIn;

            LoginMenuItem.Header = isLoggedIn ? "Wyloguj" : "Zaloguj";
            StatusTextBlock.Text = isLoggedIn ? $"Zalogowano jako {_authResult?.Account.Username}" : "Niezalogowano";
        }

        private void SetLanguages()
        {
            FilesSourceLangComboBox.ItemsSource = LangMap.SourceLanguages.Keys;
            FilesTargetLangComboBox.ItemsSource = LangMap.TargetLanguages.Keys;

            FilesSourceLangComboBox.SelectedIndex = 0; // Default to "Wykryj język"
            FilesTargetLangComboBox.SelectedIndex = 0; // Default to "Polski"

            TextSourceLangComboBox.ItemsSource = LangMap.SourceLanguages.Keys;
            TextTargetLangComboBox.ItemsSource = LangMap.TargetLanguages.Keys;

            TextSourceLangComboBox.SelectedIndex = 0; // Default to "Wykryj język"
            TextTargetLangComboBox.SelectedIndex = 0; // Default to "Polski"
        }

        private async Task TrySilentLogin()
        {
            try
            {
                var lastUser = Properties.Settings.Default.LastUser;
                _authResult = await _ssoService.AcquireTokenSilentAsync(lastUser);
                UpdateUI(true);
            }
            catch (MsalUiRequiredException)
            {
                UpdateUI(false);
            }
        }


        private async void LoginMenuItem_Click(object sender, RoutedEventArgs e)
        {


            if (_authResult == null)
            {
                StatusTextBlock.Text = "Logowanie...";
                try
                {
                    var windowHandle = new WindowInteropHelper(this).Handle;
                    _authResult = await _ssoService.AcquireTokenInteractiveAsync(windowHandle);
                    Properties.Settings.Default.LastUser = _authResult.Account.Username;
                    Properties.Settings.Default.Save();
                    UpdateUI(true);
                }
                catch (MsalException ex)
                {
                    StatusTextBlock.Text = $"Błąd logowania: {ex.Message}";
                }
            }
            else
            {
                _authResult = null;
                UpdateUI(false);
            }

        }

        private void FilePickerBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            //Allow only supported file types
            fileDialog.Filter = "Supported Files|*.docx;*.pptx;*.xlsx;*.pdf;*.htm;*.html;*.txt;*.xlf;*.xliff;*.srt|All Files|*.*";
            fileDialog.Multiselect = true;
            bool? succes = fileDialog.ShowDialog();
            if (succes == true)
            {
                //Clear previous files
                inputFileInfos.Clear();

                //Store selected file paths
                foreach (string fileName in fileDialog.FileNames)
                {
                    inputFileInfos.Add(new FileInfo(fileName));
                }

                // Show names of selected files in the TextBox separated by semicolons
                SelectedFilesTextBox.Text = string.Join("; ", fileDialog.SafeFileNames);
                FilesTranslateBtn.IsEnabled = true;
                ResultsTextBox.Clear();
            }

        }

        private async void FilesTranslateBtn_Click(object sender, RoutedEventArgs e)
        {

            if (inputFileInfos.Count == 0)
            {
                MessageBox.Show("Najpierw wybierz pliki do tłumaczenia.", "Brak plików", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                //Deepl API client
                DeepLClient deepLClient = new DeepLClient(authKey);

                FilesTranslateBtn.IsEnabled = false;
                outputFilePaths.Clear();
                ResultsTextBox.Clear();
                StatusTextBlock.Text = "Tłumaczenie w toku...";
                StatusProgress.Visibility = Visibility.Visible;

                string sourceLangFriendly = FilesSourceLangComboBox.Text;
                string targetLangFriendly = FilesTargetLangComboBox.Text;
                string sourceLang = LangMap.SourceLanguages[sourceLangFriendly];
                string targetLang = LangMap.TargetLanguages[targetLangFriendly];

                string tempFolder = Path.Combine(Path.GetTempPath(), "TranslatedFiles");
                Directory.CreateDirectory(tempFolder);

                foreach (FileInfo inputFile in inputFileInfos)
                {
                    string outputFilePath = Path.Combine(tempFolder, $"{Path.GetFileNameWithoutExtension(inputFile.Name)}_translated{inputFile.Extension}");
                    FileInfo outputFile = new FileInfo(outputFilePath);

                    try
                    {
                        if (File.Exists(outputFilePath))
                        {
                            File.Delete(outputFilePath);
                        }

                        await deepLClient.TranslateDocumentAsync(
                             inputFile,
                             outputFile,
                             sourceLanguageCode: sourceLang,
                             targetLanguageCode: targetLang
                         );

                        outputFilePaths.Add(outputFilePath);
                        ResultsTextBox.AppendText($"✔ {inputFile.Name} → {outputFile.Name}\n");

                    }
                    catch (Exception ex)
                    {
                        ResultsTextBox.AppendText($"❌ {inputFile.Name}: {ex.Message}\n");      
                        StatusTextBlock.Text = "Wystąpiły błędy podczas tłumaczenia.";
                    }

                }
            }
            catch
            {
                ResultsTextBox.AppendText("❌ Błąd: {ex.Message}\n");
            }
            finally
            {
                FilesTranslateBtn.IsEnabled = true;
                SaveFilesBtn.IsEnabled = true;
                ResultsTextBox.AppendText("Tłumaczenie zakończone.\n");
                StatusProgress.Visibility = Visibility.Hidden;
            }
        }

        private void SaveFilesBtn_Click(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = "Zapisywanie plików...";
            StatusProgress.Visibility = Visibility.Visible;

            foreach (string outputPath in outputFilePaths)
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    FileName = Path.GetFileName(outputPath),
                    Filter = "All Files|*.*"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.Copy(outputPath, saveDialog.FileName, overwrite: true);
                }
            }

            StatusTextBlock.Text = "Pliki zostały zapisane";
            StatusProgress.Visibility = Visibility.Collapsed;
        }

        private void SettingsMenuItem_Click(object sender, RoutedEventArgs e)
        {

            var settingsWindow = new SettingsWindow();
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();

        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            inputFileInfos.Clear();
            SelectedFilesTextBox.Clear();
            SetLanguages();
            StatusProgress.Visibility = Visibility.Collapsed;
            StatusTextBlock.Text = "Gotowe";
        }

        private async void TextTranslateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SourceTextBox.Text))
            {
                MessageBox.Show("Najpierw wpisz tekst do tłumaczenia.", "Brak plików", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {   
                StatusTextBlock.Text = "Tłumaczenie w toku...";
                StatusProgress.Visibility = Visibility.Visible;
                TextTranslateBtn.IsEnabled = false;
                //Deepl API client
                DeepLClient deepLClient = new DeepLClient(authKey);

                string sourceLangFriendly = TextSourceLangComboBox.Text;
                string targetLangFriendly = TextTargetLangComboBox.Text;

                string sourceLang = LangMap.SourceLanguages[sourceLangFriendly];
                string targetLang = LangMap.TargetLanguages[targetLangFriendly];

                //Translate text
                var translatedText = await deepLClient.TranslateTextAsync(
                    SourceTextBox.Text,
                    sourceLanguageCode: sourceLang,
                    targetLanguageCode: targetLang
                );

                TranslatedTextBox.Text = translatedText.Text;

            }
            catch (Exception ex)
            {
                ResultsTextBox.AppendText($"❌ Błąd: {ex.Message}\n");
            }
            finally
            {
                TextTranslateBtn.IsEnabled = true;
                StatusTextBlock.Text = "Tłumaczenie zakończone.";
                StatusProgress.Visibility = Visibility.Hidden;
            }

        }
    }
}