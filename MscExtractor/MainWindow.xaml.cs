using Microsoft.Win32;
using Npgsql;
using System.Windows;
using System.Windows.Input;

namespace MscExtractor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            entryDbHostConfig.Text = Properties.Settings.Default.DbHost;
            entryDbUserConfig.Text = Properties.Settings.Default.DbUser;
            entryDbPasswordConfig.Password = Properties.Settings.Default.DbPassword;
            entryDbNameConfig.Text = Properties.Settings.Default.DbName;
        }

        private void BtnSaveConfig_Click(object sender, RoutedEventArgs e)
        {
            if (entryDbHostConfig.Text.Length > 0 &&
               entryDbNameConfig.Text.Length > 0 &&
               entryDbUserConfig.Text.Length > 0)
            {
                Properties.Settings.Default.DbHost = entryDbHostConfig.Text;
                Properties.Settings.Default.DbName = entryDbNameConfig.Text;
                Properties.Settings.Default.DbUser = entryDbUserConfig.Text;
                Properties.Settings.Default.DbPassword = entryDbPasswordConfig.Password;
                Properties.Settings.Default.Save();
                MessageBox.Show("Configurações salvas!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Preencha todos os campos de configuração.", "Configurações faltando.", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private NpgsqlConnection? GetDbConnection()
        {
            string connStr = $"Host={Properties.Settings.Default.DbHost};Username={Properties.Settings.Default.DbUser};Password={Properties.Settings.Default.DbPassword};Database={Properties.Settings.Default.DbName}";
            try
            {
                Npgsql.NpgsqlConnection conn = new(connStr);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível criar a conexão com o banco de dados.\n{ex.Message}", "Erro de conexão.", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        private void BtnSelectMscFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Selecione o arquivo da MSC";
            dialog.Multiselect = false;
            dialog.Filter = "Arquivos MSC (*.csv)|*.csv|Todos os arquivos (*.*)|*.*";
            bool? result = dialog.ShowDialog();
            if(result == true)
            {
                entryMscFilePath.Text = dialog.FileName;
                btnStartConversion.IsEnabled = true;
            }
        }

        private void BtnStartConversion_Click(object sender, RoutedEventArgs e)
        {
            entryMscFilePath.IsEnabled = false;
            btnStartConversion.IsEnabled = false;
            Cursor = Cursors.Wait;

            try
            {
                Conversor conversor = new(entryMscFilePath.Text, GetDbConnection());
                conversor.Convert();
            }catch(Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro durante a conversão.\n{ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }


            MessageBox.Show("Conversão finalizada!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            entryMscFilePath.IsEnabled = true;
            btnStartConversion.IsEnabled = true;
            Cursor = Cursors.Arrow;
        }
    }
}