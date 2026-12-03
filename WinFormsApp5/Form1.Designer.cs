namespace WinFormsApp5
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
            label1 = new Label();
            textBox1 = new TextBox();
            listBox1 = new ListBox();
            btnDiziyeEkle = new Button();
            btnYazdir = new Button();
            btnTemizle = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 19);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "eleman gir";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(56, 37);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(56, 95);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(215, 109);
            listBox1.TabIndex = 2;
            // 
            // btnDiziyeEkle
            // 
            btnDiziyeEkle.Location = new Point(196, 37);
            btnDiziyeEkle.Name = "btnDiziyeEkle";
            btnDiziyeEkle.Size = new Size(75, 23);
            btnDiziyeEkle.TabIndex = 3;
            btnDiziyeEkle.Text = "dizi ekle";
            btnDiziyeEkle.UseVisualStyleBackColor = true;
            btnDiziyeEkle.Click += button1_Click;
            // 
            // btnYazdir
            // 
            btnYazdir.Location = new Point(56, 66);
            btnYazdir.Name = "btnYazdir";
            btnYazdir.Size = new Size(135, 23);
            btnYazdir.TabIndex = 4;
            btnYazdir.Text = "dizi elemanlarini yazdir";
            btnYazdir.UseVisualStyleBackColor = true;
            btnYazdir.Click += btnYazdir_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(197, 66);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(75, 23);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(408, 377);
            Controls.Add(btnTemizle);
            Controls.Add(btnYazdir);
            Controls.Add(btnDiziyeEkle);
            Controls.Add(listBox1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private ListBox listBox1;
        private Button btnDiziyeEkle;
        private Button btnYazdir;
        private Button btnTemizle;
    }
}
