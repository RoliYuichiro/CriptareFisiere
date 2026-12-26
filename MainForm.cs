using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace CriptareFisiere
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            cmbAlgorithm.SelectedItem = "AES";
            cmbMode.SelectedItem = "CBC";
            cmbPadding.SelectedItem = "PKCS7";
            GenerateValues();
        }

        private void BrowseInput_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Toate fisierele (*.*)|*.*";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) == DialogResult.OK) txtInput.Text = dialog.FileName;
            }
        }

        private void BrowseOutput_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Toate fisierele (*.*)|*.*";
                dialog.AddExtension = false;
                dialog.OverwritePrompt = false; // Confirmarea se face inaintea operatiei.
                if (dialog.ShowDialog(this) == DialogResult.OK) txtOutput.Text = dialog.FileName;
            }
        }

        private void GenerateValues()
        {
            using (SymmetricAlgorithm algorithm = FileCrypto.CreateAlgorithm((string)cmbAlgorithm.SelectedItem))
            {
                algorithm.GenerateKey();
                algorithm.GenerateIV();
                txtKey.Text = FileCrypto.FormatBytes(algorithm.Key);
                txtIV.Text = FileCrypto.FormatBytes(algorithm.IV);
            }
        }

        private void Generate_Click(object sender, EventArgs e)
        {
           
                GenerateValues();
                
            
        }

        private void ModeChanged(object sender, EventArgs e)
        {
            txtIV.Enabled = (string)cmbMode.SelectedItem != "ECB";
        }

        private void Encrypt_Click(object sender, EventArgs e) { RunOperation(true); }
        private void Decrypt_Click(object sender, EventArgs e) { RunOperation(false); }

        private void RunOperation(bool encrypt)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInput.Text) || string.IsNullOrWhiteSpace(txtOutput.Text))
                    throw new ArgumentException("Selecteaza fisierele de intrare si de iesire.");
                string input = Path.GetFullPath(txtInput.Text.Trim());
                string output = Path.GetFullPath(txtOutput.Text.Trim());
                if (string.Equals(input, output, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Alege un alt fisier de iesire.");
                string algorithm = (string)cmbAlgorithm.SelectedItem;
                CipherMode mode = (CipherMode)Enum.Parse(typeof(CipherMode), (string)cmbMode.SelectedItem);
                PaddingMode padding = (PaddingMode)Enum.Parse(typeof(PaddingMode), (string)cmbPadding.SelectedItem);
                byte[] key = FileCrypto.ParseBytes(txtKey.Text, "Key");
                byte[] iv = mode == CipherMode.ECB ? new byte[0] : FileCrypto.ParseBytes(txtIV.Text, "IV");
                if (padding == PaddingMode.Zeros && MessageBox.Show(this,
                    "Padding Zeros nu permite recuperarea sigura a lungimii originale. Fisierul decriptat poate contine octeti zero suplimentari. Continui?",
                    "Atentie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                bool overwrite = File.Exists(output);
                if (overwrite && MessageBox.Show(this, "Fisierul de iesire exista. Il inlocuiesti?",
                    "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

                UseWaitCursor = true;

                FileCrypto.Transform(input, output, algorithm, mode, padding, key, iv, encrypt, overwrite);

                MessageBox.Show(this, encrypt ? "Fisier criptat cu succes!" : "Fisier decriptat cu succes!","Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }

            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Eroare",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        
    }
}
