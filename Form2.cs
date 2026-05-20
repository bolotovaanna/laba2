using System;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Form2 : Form
    {
        private TextBox txtBookTitle;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private Button btnBack;

        public Form2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtBookTitle = new TextBox();
            btnAddBook = new Button();
            listBoxBooks = new ListBox();
            btnBack = new Button();
            SuspendLayout();

           
            txtBookTitle.Location = new System.Drawing.Point(30, 30);
            txtBookTitle.Size = new System.Drawing.Size(200, 20);

            
            btnAddBook.Location = new System.Drawing.Point(250, 28);
            btnAddBook.Size = new System.Drawing.Size(90, 23);
            btnAddBook.Text = "Добавить";
            btnAddBook.Click += BtnAddBook_Click;

            
            listBoxBooks.Location = new System.Drawing.Point(30, 70);
            listBoxBooks.Size = new System.Drawing.Size(310, 160);
            listBoxBooks.FormattingEnabled = true;

            btnBack.Location = new System.Drawing.Point(30, 250);
            btnBack.Size = new System.Drawing.Size(100, 30);
            btnBack.Text = "Вернуться";
            btnBack.Click += BtnBack_Click;

           
            ClientSize = new System.Drawing.Size(380, 310);
            Controls.Add(btnBack);
            Controls.Add(listBoxBooks);
            Controls.Add(btnAddBook);
            Controls.Add(txtBookTitle);
            Text = "Каталог книг";
            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            string bookName = txtBookTitle.Text.Trim();
            if (string.IsNullOrEmpty(bookName))
            {
                MessageBox.Show("Пожалуйста, введите название книги.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            listBoxBooks.Items.Add(bookName);
            txtBookTitle.Clear();
            txtBookTitle.Focus();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}