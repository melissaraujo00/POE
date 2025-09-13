using EventosPersonalizadosUI.CustomEvents;
using System.Windows.Forms;

namespace EventosPersonalizadosUI
{
    public partial class MainForm : Form
    {
        private SystemErrorHandler _errorHandler;
        private FileDownloadedNotificationHandler _fileNotificationHandler;

        public MainForm()
        {
            InitializeComponent();
            _errorHandler = new SystemErrorHandler();
            _errorHandler.systemErrorEventNotification += OnSystemErrorEventNotification;

            _fileNotificationHandler = new FileDownloadedNotificationHandler();
            _fileNotificationHandler.FileDownloaded += OnFileDownloaded;
        }

        public void OnSystemErrorEventNotification(object sender, string message)
        {
            MessageBox.Show($"Error: {message}",
                "Error desde Evento",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void OnFileDownloaded(object sender, string filename)
        {
            MessageBox.Show($"Archivo: {filename} descargado!!!",
               "Archivo Descargado",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);
        }

        private void calcularButton_Click(object sender, EventArgs e)
        {
            try
            {
                int firstNumber = 10;
                int secondNumber = 0;

                decimal result = firstNumber / secondNumber;
            }
            catch (Exception ex)
            {
                _errorHandler.SendSystemErrorNotification(ex.Message);
            }
        }

        private void downloadFileButton_Click(object sender, EventArgs e)
        {
            _fileNotificationHandler.SendDownloadedFileNotification("ejemplo.pdf");
        }
    }
}
