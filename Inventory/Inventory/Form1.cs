using System.Data.SqlClient;
using System.Data;

namespace Inventory
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=DESKTOP-JSHTE0N\SQLEXPRESS;Initial Catalog=PharmacyDB;Integrated Security=True";

        private int selectedId = 0; // الـ ID بتاع الدواء المختار (0 = مفيش اختيار)

        public Form1()
        {
            InitializeComponent();

            // كل column بياخد بياناته من column في الـ database
            dataGridView1.AutoGenerateColumns = false;
            Column1.DataPropertyName = "MedicineCode";
            Column2.DataPropertyName = "MedicineName";
            Column3.DataPropertyName = "Category";
            Column4.DataPropertyName = "Supplier";
            Column5.DataPropertyName = "Quantity";
            Column6.DataPropertyName = "Price";

            Load += Form1_Load;
            dataGridView1.CellClick += dataGridView1_CellClick;
            Shown += (s, e) => button4.PerformClick(); // يفتح من غير أي صف متحدد

            // الأصناف
            comboBox1.Items.AddRange(new string[] { "مسكنات", "مضادات حيوية", "فيتامينات", "أدوية برد" });

            // الموردين
            comboBox2.Items.AddRange(new string[] { "المورد 1", "المورد 2", "المورد 3" });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT MedicineID, MedicineCode, MedicineName, Category, Supplier, Quantity, Price FROM Medicines";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في عرض البيانات: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // لو داس على العناوين

            DataRowView row = (DataRowView)dataGridView1.Rows[e.RowIndex].DataBoundItem;
            selectedId = (int)row["MedicineID"];
            textBox1.Text = row["MedicineCode"].ToString();
            textBox2.Text = row["MedicineName"].ToString();
            comboBox1.Text = row["Category"].ToString();
            comboBox2.Text = row["Supplier"].ToString();
            numericUpDown1.Value = (int)row["Quantity"];
            textBox3.Text = row["Price"].ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("اكتب كود واسم الدواء");
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("اكتب سعر صحيح");
                return;
            }

            string query = @"INSERT INTO Medicines (MedicineCode, MedicineName, Category, Supplier, Quantity, Price)
                 VALUES (@Code, @Name, @Category, @Supplier, @Quantity, @Price)";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Code", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@Supplier", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@Quantity", (int)numericUpDown1.Value);
                    cmd.Parameters.AddWithValue("@Price", price);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("تمت الإضافة بنجاح");
                LoadData();
                button4.PerformClick();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("كود الدواء ده موجود قبل كده");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("اختار دواء من الجدول الأول");
                return;
            }
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "" ||
                !decimal.TryParse(textBox3.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("اتأكد من الكود والاسم والسعر");
                return;
            }

            string query = @"UPDATE Medicines SET MedicineCode=@Code, MedicineName=@Name, Category=@Category,
                 Supplier=@Supplier, Quantity=@Quantity, Price=@Price WHERE MedicineID=@ID";
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Code", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@Supplier", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@Quantity", (int)numericUpDown1.Value);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("تم التعديل بنجاح");
                LoadData();
                button4.PerformClick();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("كود الدواء ده موجود قبل كده");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("اختار دواء من الجدول الأول");
                return;
            }

            DialogResult result = MessageBox.Show("متأكد إنك عايز تحذف الدواء ده؟",
                "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Medicines WHERE MedicineID=@ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("تم الحذف بنجاح");
                LoadData();
                button4.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            selectedId = 0;

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.Text = "";
            comboBox2.Text = "";
            numericUpDown1.Value = 0;

            dataGridView1.ClearSelection();
            textBox1.Focus(); // يرجع الـ cursor لخانة الكود
        }
    }
}