namespace EncoderDecoder
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonClose = new Button();
            buttonEncrypt = new Button();
            buttonDecrypt = new Button();
            labelDisplayContents = new Label();
            openFile = new OpenFileDialog();
            saveFile = new SaveFileDialog();
            SuspendLayout();
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(189, 257);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 0;
            buttonClose.Text = "Exit";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // buttonEncrypt
            // 
            buttonEncrypt.Location = new Point(131, 12);
            buttonEncrypt.Name = "buttonEncrypt";
            buttonEncrypt.Size = new Size(75, 23);
            buttonEncrypt.TabIndex = 1;
            buttonEncrypt.Text = "Encrypt";
            buttonEncrypt.UseVisualStyleBackColor = true;
            buttonEncrypt.Click += button2_Click;
            // 
            // buttonDecrypt
            // 
            buttonDecrypt.Location = new Point(244, 12);
            buttonDecrypt.Name = "buttonDecrypt";
            buttonDecrypt.Size = new Size(75, 23);
            buttonDecrypt.TabIndex = 2;
            buttonDecrypt.Text = "Decrypt";
            buttonDecrypt.UseVisualStyleBackColor = true;
            buttonDecrypt.Click += buttonDecrypt_Click;
            // 
            // labelDisplayContents
            // 
            labelDisplayContents.BackColor = SystemColors.Control;
            labelDisplayContents.BorderStyle = BorderStyle.FixedSingle;
            labelDisplayContents.Location = new Point(12, 51);
            labelDisplayContents.Name = "labelDisplayContents";
            labelDisplayContents.Size = new Size(426, 188);
            labelDisplayContents.TabIndex = 3;
            labelDisplayContents.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 295);
            Controls.Add(labelDisplayContents);
            Controls.Add(buttonDecrypt);
            Controls.Add(buttonEncrypt);
            Controls.Add(buttonClose);
            Name = "Form1";
            Text = "Encryptor and Decryptor";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonClose;
        private Button buttonEncrypt;
        private Button buttonDecrypt;
        private Label labelDisplayContents;
        private OpenFileDialog openFile;
        private SaveFileDialog saveFile;
    }
}
