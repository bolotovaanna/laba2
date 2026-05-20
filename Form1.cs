using System;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        private Button btnGoToCatalog;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            btnGoToCatalog = new Button();
            SuspendLayout();

            btnGoToCatalog.Location = new System.Drawing.Point(80, 70);
            btnGoToCatalog.Size = new System.Drawing.Size(150, 40);
            btnGoToCatalog.Text = "Перейти к каталогу книг";
            btnGoToCatalog.Click += BtnGoToCatalog_Click;

            ClientSize = new System.Drawing.Size(300, 200);
            Controls.Add(btnGoToCatalog);
            Text = "Главное меню библиотеки";
            ResumeLayout(false);
        }

        private void BtnGoToCatalog_Click(object sender, EventArgs e)
        {
            Hide();
            using (Form2 catalogForm = new Form2())
            {
                catalogForm.ShowDialog();
            }
            Show();
        }
    }
}