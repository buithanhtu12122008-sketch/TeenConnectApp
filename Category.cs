using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace SaleApp
{
    public partial class FormCategory : Form
    {
        string sqlconnect = @"Data Source=MRTU\SQLEXPRESS;Initial Catalog=CategoryDB;Integrated Security=True";

        public FormCategory()
        {
            InitializeComponent();
        }
        void loadCategory()
        {
            //Tạo đối tượng kết nối
            SqlConnection conn = new SqlConnection(sqlconnect);
            //Mở kết nối
            conn.Open();
            //Tạo đối tượng SqlCommand để chứa và thực thi câu lệnh SQL
            SqlCommand sqlCommand = new SqlCommand();
            //Nội dung trong CommandType là câu lệnh SQL dạng văn bản
            sqlCommand.CommandType = CommandType.Text;
            //Viết câu lệnh truy vấn
            sqlCommand.CommandText =
            "SELECT Category_ID, Category_Name FROM Category";
            //Gắn kết nối cho SqlCommand
            sqlCommand.Connection = conn;
            //Xóa dữ liệu cũ trong DataGridView
            dgvCategory.Rows.Clear();
            //Thực thi câu lệnh SQL và trả về SqlDataReader
            SqlDataReader sqlReader = sqlCommand.ExecuteReader();
            //Đọc dữ liệu từ SqlDataReader và hiển thị lên DataGridView
            while (sqlReader.Read())
            {
                //Dòng này lấy giá trị ở cột có chỉ số 0 của dòng hiện tại và lưu vào biến id kiểu int
                int id = sqlReader.GetInt32(0);
                //Dòng này lấy giá trị ở cột có chỉ số 1 của dòng hiện tại và lưu vào biến name kiểu string.
                string name = sqlReader.GetString(1);
                //Thêm dữ liệu vào DataGridView
                dgvCategory.Rows.Add(id, name);
            }
            //Đóng SqlDataReader và ngăt kết nối
            sqlReader.Close();
            conn.Close();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            loadCategory();
        }

        

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            // Lấy dòng được click
            DataGridViewRow row = dgvCategory.Rows[e.RowIndex];
            // Lấy ID và Name
            txtCategoryID.Text =
            row.Cells["Category_ID"].Value.ToString();
            txtCategoryName.Text =
            row.Cells["Category_Name"].Value.ToString();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtCategoryID.Clear();
            txtCategoryName.Clear();
        }
    }
}
