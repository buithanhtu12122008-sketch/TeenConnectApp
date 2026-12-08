using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeenConnectApp
{
    public partial class Form1 : Form
    {
        
        string sqlconnect = @"Data Source=MRTU\SQLEXPRESS;Initial Catalog=TeenConnectDB;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbTopic.Items.Clear();
            cmbTopic.Items.AddRange(new object[]
            {
                "Study Notes",
                "UI/UX & Design",
                "Clubs & Events",
                "Peer Mentoring"
            });
            if (cmbTopic.Items.Count > 0)
                cmbTopic.SelectedIndex = 0;

            LoadPostsFromDatabase();
        }
        private void LoadPostsFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(sqlconnect))
                {
                    string query = "SELECT PostID, MemberName, Topic, Title, CreatedAt FROM dbo.SharedPosts ORDER BY PostID DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dtPosts = new DataTable();
                    adapter.Fill(dtPosts);

                    dgvPosts.DataSource = dtPosts;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu từ SQL Server: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAddPost_Click(object sender, EventArgs e)
        {
            string member = txtMemberName.Text.Trim();
            string title = txtPostTitle.Text.Trim();
            string topic = cmbTopic.SelectedItem?.ToString() ?? "General";

            if (string.IsNullOrEmpty(member) || string.IsNullOrEmpty(title))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tên thành viên và tiêu đề bài chia sẻ!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(sqlconnect))
                {
                    string insertQuery = @"INSERT INTO dbo.SharedPosts (MemberName, Topic, Title, CreatedAt)
                                         VALUES (@MemberName, @Topic, @Title, @CreatedAt)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberName", member);
                        cmd.Parameters.AddWithValue("@Topic", topic);
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtPostTitle.Clear();
                txtPostTitle.Focus();
                LoadPostsFromDatabase();

                MessageBox.Show("Đã lưu bài chia sẻ vào SQL Server thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu lên SQL Server: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMemberName.Clear();
            txtPostTitle.Clear();
            if (cmbTopic.Items.Count > 0)
                cmbTopic.SelectedIndex = 0;
        }
    }
}
