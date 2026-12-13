using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Inventory
{
    public partial class Form2 : Form
    {
        private string connectionString = @"Data Source=DESKTOP-JSHTE0N\SQLEXPRESS;Initial Catalog=PharmacyDB;Integrated Security=True";

        public Form2()
        {
            InitializeComponent();

            Text = "تسجيل الدخول";
            StartPosition = FormStartPosition.CenterScreen;
            textBox2.UseSystemPasswordChar = true; // الـ password يبان نقط

            button2.Click += button2_Click; // زرار Login
            AcceptButton = button2;         // Enter = Login
            CancelButton = button1;         // Cancel أو Esc = قفل
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text == "")
            {
                MessageBox.Show("اكتب اسم المستخدم وكلمة المرور");
                return;
            }

            // COLLATE عشان الـ password يفرق بين الحروف الكابيتال والسمول
            string query = @"SELECT COUNT(*) FROM Users
                             WHERE Username = @User
                             AND Password COLLATE Latin1_General_CS_AS = @Pass";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@User", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pass", textBox2.Text);
                    con.Open();

                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                        DialogResult = DialogResult.OK; // بيقفل الـ login ويفتح Form1
                    }
                    else
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غلط");
                        textBox2.Clear();
                        textBox2.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        // الـ Designer مربوط بالـ methods دي، فلازم تفضل موجودة
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}