namespace CriptareFisiere
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnInput;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Button btnOutput;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cmbMode;
        private System.Windows.Forms.Label lblPadding;
        private System.Windows.Forms.ComboBox cmbPadding;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Label lblIV;
        private System.Windows.Forms.TextBox txtIV;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.Button btnDecrypt;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInput = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnInput = new System.Windows.Forms.Button();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.btnOutput = new System.Windows.Forms.Button();
            this.lblAlgorithm = new System.Windows.Forms.Label();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblMode = new System.Windows.Forms.Label();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.lblPadding = new System.Windows.Forms.Label();
            this.cmbPadding = new System.Windows.Forms.ComboBox();
            this.lblKey = new System.Windows.Forms.Label();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.lblIV = new System.Windows.Forms.Label();
            this.txtIV = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnEncrypt = new System.Windows.Forms.Button();
            this.btnDecrypt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(790, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Cifruri bloc";
            // 
            // lblInput
            // 
            this.lblInput.Location = new System.Drawing.Point(22, 79);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(115, 23);
            this.lblInput.TabIndex = 1;
            this.lblInput.Text = "Input File:";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(145, 76);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(535, 23);
            this.txtInput.TabIndex = 2;
            // 
            // btnInput
            // 
            this.btnInput.Location = new System.Drawing.Point(695, 74);
            this.btnInput.Name = "btnInput";
            this.btnInput.Size = new System.Drawing.Size(115, 30);
            this.btnInput.TabIndex = 3;
            this.btnInput.Text = "Browse...";
            this.btnInput.UseVisualStyleBackColor = true;
            this.btnInput.Click += new System.EventHandler(this.BrowseInput_Click);
            // 
            // lblOutput
            // 
            this.lblOutput.Location = new System.Drawing.Point(22, 128);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(115, 23);
            this.lblOutput.TabIndex = 4;
            this.lblOutput.Text = "Output File:";
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(145, 125);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.Size = new System.Drawing.Size(535, 23);
            this.txtOutput.TabIndex = 5;
            // 
            // btnOutput
            // 
            this.btnOutput.Location = new System.Drawing.Point(695, 123);
            this.btnOutput.Name = "btnOutput";
            this.btnOutput.Size = new System.Drawing.Size(115, 30);
            this.btnOutput.TabIndex = 6;
            this.btnOutput.Text = "Browse...";
            this.btnOutput.UseVisualStyleBackColor = true;
            this.btnOutput.Click += new System.EventHandler(this.BrowseOutput_Click);
            // 
            // lblAlgorithm
            // 
            this.lblAlgorithm.Location = new System.Drawing.Point(22, 200);
            this.lblAlgorithm.Name = "lblAlgorithm";
            this.lblAlgorithm.Size = new System.Drawing.Size(125, 23);
            this.lblAlgorithm.TabIndex = 7;
            this.lblAlgorithm.Text = "Algoritm:";
            // 
            // cmbAlgorithm
            // 
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.Items.AddRange(new object[] {
            "DES",
            "TripleDES",
            "AES",
            "Rijndael",
            "RC2"});
            this.cmbAlgorithm.Location = new System.Drawing.Point(160, 197);
            this.cmbAlgorithm.Name = "cmbAlgorithm";
            this.cmbAlgorithm.Size = new System.Drawing.Size(195, 23);
            this.cmbAlgorithm.TabIndex = 8;
            // 
            // lblMode
            // 
            this.lblMode.Location = new System.Drawing.Point(22, 259);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(135, 23);
            this.lblMode.TabIndex = 9;
            this.lblMode.Text = "Mod de operare:";
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.Items.AddRange(new object[] {
            "ECB",
            "CBC",
            "OFB",
            "CFB",
            "CTS"});
            this.cmbMode.Location = new System.Drawing.Point(160, 256);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(195, 23);
            this.cmbMode.TabIndex = 10;
            this.cmbMode.SelectedIndexChanged += new System.EventHandler(this.ModeChanged);
            // 
            // lblPadding
            // 
            this.lblPadding.Location = new System.Drawing.Point(22, 318);
            this.lblPadding.Name = "lblPadding";
            this.lblPadding.Size = new System.Drawing.Size(135, 23);
            this.lblPadding.TabIndex = 11;
            this.lblPadding.Text = "Mod de padding:";
            // 
            // cmbPadding
            // 
            this.cmbPadding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPadding.Items.AddRange(new object[] {
            "None",
            "PKCS7",
            "Zeros",
            "ANSIX923",
            "ISO10126"});
            this.cmbPadding.Location = new System.Drawing.Point(160, 315);
            this.cmbPadding.Name = "cmbPadding";
            this.cmbPadding.Size = new System.Drawing.Size(195, 23);
            this.cmbPadding.TabIndex = 12;
            // 
            // lblKey
            // 
            this.lblKey.Location = new System.Drawing.Point(393, 178);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(415, 22);
            this.lblKey.TabIndex = 13;
            this.lblKey.Text = "Key";
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(393, 201);
            this.txtKey.Multiline = true;
            this.txtKey.Name = "txtKey";
            this.txtKey.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKey.Size = new System.Drawing.Size(417, 58);
            this.txtKey.TabIndex = 14;
            // 
            // lblIV
            // 
            this.lblIV.Location = new System.Drawing.Point(393, 270);
            this.lblIV.Name = "lblIV";
            this.lblIV.Size = new System.Drawing.Size(415, 22);
            this.lblIV.TabIndex = 15;
            this.lblIV.Text = "IV";
            // 
            // txtIV
            // 
            this.txtIV.Location = new System.Drawing.Point(393, 293);
            this.txtIV.Multiline = true;
            this.txtIV.Name = "txtIV";
            this.txtIV.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtIV.Size = new System.Drawing.Size(417, 48);
            this.txtIV.TabIndex = 16;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(393, 355);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(417, 32);
            this.btnGenerate.TabIndex = 17;
            this.btnGenerate.Text = "Genereaza Key si IV";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.Generate_Click);
            // 
            // btnEncrypt
            // 
            this.btnEncrypt.Location = new System.Drawing.Point(160, 455);
            this.btnEncrypt.Name = "btnEncrypt";
            this.btnEncrypt.Size = new System.Drawing.Size(225, 44);
            this.btnEncrypt.TabIndex = 19;
            this.btnEncrypt.Text = "Encrypt";
            this.btnEncrypt.UseVisualStyleBackColor = true;
            this.btnEncrypt.Click += new System.EventHandler(this.Encrypt_Click);
            // 
            // btnDecrypt
            // 
            this.btnDecrypt.Location = new System.Drawing.Point(445, 455);
            this.btnDecrypt.Name = "btnDecrypt";
            this.btnDecrypt.Size = new System.Drawing.Size(225, 44);
            this.btnDecrypt.TabIndex = 20;
            this.btnDecrypt.Text = "Decrypt";
            this.btnDecrypt.UseVisualStyleBackColor = true;
            this.btnDecrypt.Click += new System.EventHandler(this.Decrypt_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 565);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInput);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.btnInput);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.btnOutput);
            this.Controls.Add(this.lblAlgorithm);
            this.Controls.Add(this.cmbAlgorithm);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.cmbMode);
            this.Controls.Add(this.lblPadding);
            this.Controls.Add(this.cmbPadding);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.lblIV);
            this.Controls.Add(this.txtIV);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnEncrypt);
            this.Controls.Add(this.btnDecrypt);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Criptare";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
