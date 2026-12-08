using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace TeenConnectApp
{

    public partial class Login : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=MRTU\SQLEXPRESS;Initial Catalog=CategoryDB;Integrated Security=True");

        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter adapter = new SqlDataAdapter();
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Bạn có chắc chắn muốn thoát không?",
       "Xác nhận",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void login_Load(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                MessageBox.Show("Kết nối thành công");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "Select * from Account where username = '" + txtUserName.Text + "' and password = '" + txtPassword.Text + "'";
            adapter.SelectCommand = cmd;
            //Đối tượng DataReader để thực thi command
            SqlDataReader dta = cmd.ExecuteReader();
            //Nếu dta đọc được dữ liệu
            if (dta.Read() == true)
            {
                MessageBox.Show("Đăng nhập thành công");
                this.Hide();
                Form1 f2 = new Form1();
                f2.Show();
            }
            else
            {
                MessageBox.Show("Đăng nhập ko thành công");
            }

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            Register f2 = new Register();
            f2.Show();
        }
    }
}
