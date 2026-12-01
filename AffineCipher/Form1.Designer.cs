namespace AffineCipher
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.numA = new System.Windows.Forms.NumericUpDown();
            this.numB = new System.Windows.Forms.NumericUpDown();
            this.lblPlainInput = new System.Windows.Forms.Label();
            this.txtPlainInput = new System.Windows.Forms.TextBox();
            this.btnEncrypt = new System.Windows.Forms.Button();
            this.lblCipherInput = new System.Windows.Forms.Label();
            this.txtCipherInput = new System.Windows.Forms.TextBox();
            this.btnDecrypt = new System.Windows.Forms.Button();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblAlphabet = new System.Windows.Forms.Label();
            this.txtAlphabet = new System.Windows.Forms.TextBox();
            this.lblCipherAlphabet = new System.Windows.Forms.Label();
            this.txtCipherAlphabet = new System.Windows.Forms.TextBox();
            this.lblFiltered = new System.Windows.Forms.Label();
            this.txtFiltered = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numB)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Text = "Affine Cipher";
            this.lblA.Name = "lblA";
            this.lblA.TabIndex = 1;
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(20, 55);
            this.lblA.Text = "Key a (multiplier)";
            this.lblB.Name = "lblB";
            this.lblB.TabIndex = 2;
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(150, 55);
            this.lblB.Text = "Key b (shift)";
            this.numA.Name = "numA";
            this.numA.TabIndex = 3;
            this.numA.Location = new System.Drawing.Point(20, 75);
            this.numA.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            this.numA.Size = new System.Drawing.Size(100, 23);
            this.numA.ValueChanged += new System.EventHandler(this.Key_ValueChanged);
            this.numB.Name = "numB";
            this.numB.TabIndex = 4;
            this.numB.Location = new System.Drawing.Point(150, 75);
            this.numB.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            this.numB.Size = new System.Drawing.Size(100, 23);
            this.numB.ValueChanged += new System.EventHandler(this.Key_ValueChanged);
            this.lblPlainInput.Name = "lblPlainInput";
            this.lblPlainInput.TabIndex = 5;
            this.lblPlainInput.AutoSize = true;
            this.lblPlainInput.Location = new System.Drawing.Point(20, 115);
            this.lblPlainInput.Text = "Text to encrypt";
            this.txtPlainInput.Name = "txtPlainInput";
            this.txtPlainInput.TabIndex = 6;
            this.txtPlainInput.Location = new System.Drawing.Point(20, 135);
            this.txtPlainInput.Multiline = true;
            this.txtPlainInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPlainInput.Size = new System.Drawing.Size(500, 100);
            this.btnEncrypt.Name = "btnEncrypt";
            this.btnEncrypt.TabIndex = 7;
            this.btnEncrypt.Location = new System.Drawing.Point(390, 241);
            this.btnEncrypt.Size = new System.Drawing.Size(130, 30);
            this.btnEncrypt.Text = "Encrypt";
            this.btnEncrypt.UseVisualStyleBackColor = true;
            this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);
            this.lblCipherInput.Name = "lblCipherInput";
            this.lblCipherInput.TabIndex = 8;
            this.lblCipherInput.AutoSize = true;
            this.lblCipherInput.Location = new System.Drawing.Point(20, 285);
            this.lblCipherInput.Text = "Cipher text to decrypt";
            this.txtCipherInput.Name = "txtCipherInput";
            this.txtCipherInput.TabIndex = 9;
            this.txtCipherInput.Location = new System.Drawing.Point(20, 305);
            this.txtCipherInput.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtCipherInput.Multiline = true;
            this.txtCipherInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCipherInput.Size = new System.Drawing.Size(500, 100);
            this.txtCipherInput.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btnDecrypt.Name = "btnDecrypt";
            this.btnDecrypt.TabIndex = 10;
            this.btnDecrypt.Location = new System.Drawing.Point(390, 411);
            this.btnDecrypt.Size = new System.Drawing.Size(130, 30);
            this.btnDecrypt.Text = "Decrypt";
            this.btnDecrypt.UseVisualStyleBackColor = true;
            this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.TabIndex = 11;
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(540, 115);
            this.lblOutput.Text = "Result";
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.TabIndex = 12;
            this.txtOutput.Location = new System.Drawing.Point(540, 135);
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtOutput.Multiline = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.ReadOnly = true;
            this.txtOutput.Size = new System.Drawing.Size(500, 100);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.TabIndex = 13;
            this.btnCopy.Location = new System.Drawing.Point(540, 241);
            this.btnCopy.Size = new System.Drawing.Size(130, 30);
            this.btnCopy.Text = "Copy Output";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 14;
            this.btnClear.Location = new System.Drawing.Point(680, 241);
            this.btnClear.Size = new System.Drawing.Size(130, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.lblAlphabet.Name = "lblAlphabet";
            this.lblAlphabet.TabIndex = 15;
            this.lblAlphabet.AutoSize = true;
            this.lblAlphabet.Location = new System.Drawing.Point(540, 285);
            this.lblAlphabet.Text = "Alphabet";
            this.txtAlphabet.Name = "txtAlphabet";
            this.txtAlphabet.TabIndex = 16;
            this.txtAlphabet.Location = new System.Drawing.Point(540, 305);
            this.txtAlphabet.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtAlphabet.ReadOnly = true;
            this.txtAlphabet.Size = new System.Drawing.Size(500, 23);
            this.lblCipherAlphabet.Name = "lblCipherAlphabet";
            this.lblCipherAlphabet.TabIndex = 17;
            this.lblCipherAlphabet.AutoSize = true;
            this.lblCipherAlphabet.Location = new System.Drawing.Point(540, 335);
            this.lblCipherAlphabet.Text = "Cipher alphabet";
            this.txtCipherAlphabet.Name = "txtCipherAlphabet";
            this.txtCipherAlphabet.TabIndex = 18;
            this.txtCipherAlphabet.Location = new System.Drawing.Point(540, 355);
            this.txtCipherAlphabet.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtCipherAlphabet.ReadOnly = true;
            this.txtCipherAlphabet.Size = new System.Drawing.Size(500, 23);
            this.lblFiltered.Name = "lblFiltered";
            this.lblFiltered.TabIndex = 19;
            this.lblFiltered.AutoSize = true;
            this.lblFiltered.Location = new System.Drawing.Point(540, 385);
            this.lblFiltered.Text = "Filtered text before encryption";
            this.txtFiltered.Name = "txtFiltered";
            this.txtFiltered.TabIndex = 20;
            this.txtFiltered.Location = new System.Drawing.Point(540, 405);
            this.txtFiltered.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtFiltered.Multiline = true;
            this.txtFiltered.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFiltered.ReadOnly = true;
            this.txtFiltered.Size = new System.Drawing.Size(500, 90);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1060, 515);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.numA);
            this.Controls.Add(this.numB);
            this.Controls.Add(this.lblPlainInput);
            this.Controls.Add(this.txtPlainInput);
            this.Controls.Add(this.btnEncrypt);
            this.Controls.Add(this.lblCipherInput);
            this.Controls.Add(this.txtCipherInput);
            this.Controls.Add(this.btnDecrypt);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblAlphabet);
            this.Controls.Add(this.txtAlphabet);
            this.Controls.Add(this.lblCipherAlphabet);
            this.Controls.Add(this.txtCipherAlphabet);
            this.Controls.Add(this.lblFiltered);
            this.Controls.Add(this.txtFiltered);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Affine Cipher";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numB)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.NumericUpDown numA;
        private System.Windows.Forms.NumericUpDown numB;
        private System.Windows.Forms.Label lblPlainInput;
        private System.Windows.Forms.TextBox txtPlainInput;
        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.Label lblCipherInput;
        private System.Windows.Forms.TextBox txtCipherInput;
        private System.Windows.Forms.Button btnDecrypt;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblAlphabet;
        private System.Windows.Forms.TextBox txtAlphabet;
        private System.Windows.Forms.Label lblCipherAlphabet;
        private System.Windows.Forms.TextBox txtCipherAlphabet;
        private System.Windows.Forms.Label lblFiltered;
        private System.Windows.Forms.TextBox txtFiltered;
    }
}
