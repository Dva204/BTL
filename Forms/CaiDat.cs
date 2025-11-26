using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTLLTTQ.SupportClasses;
using Microsoft.Data.SqlClient;
namespace BTLLTTQ.Forms
{
    public partial class CaiDat : Form
    {
        private string hoTen;
        private string vaiTro;
        private string userName;
        private readonly string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=QLTV;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        public CaiDat(string hoTen, string vaiTro, string userName)
        {
            InitializeComponent();
            this.hoTen = hoTen;
            this.vaiTro = vaiTro;
            this.userName = userName;
        }

        private void CaiDat_Load(object sender, EventArgs e)
        {
            lblName.Text = "Tên người dùng : " + hoTen;
            lblRole.Text = "Vai trò : " + vaiTro;
            
        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            DoiMatKhau changePassForm = new DoiMatKhau(userName);
            changePassForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form parent = this.ParentForm;
                parent.Hide();
                Login loginForm = new Login();
                loginForm.Show();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
                save.Title = "Chọn vị trí lưu file sao lưu";
                if (save.ShowDialog() == DialogResult.OK)
                {
                    string backupPath = save.FileName;
                    using (var connection = new SqlConnection(connStr))
                    {
                        connection.Open();
                        string backupQuery = $"BACKUP DATABASE QLTV TO DISK = '{backupPath}' WITH INIT, SKIP, NOREWIND, NOUNLOAD, STATS = 10";
                        using (var command = new SqlCommand(backupQuery, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Sao lưu dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sao lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog open = new OpenFileDialog();
                open.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
                open.Title = "Chọn file sao lưu để khôi phục";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        //Ngắt kết nối database
                        SqlCommand cmd1 = new SqlCommand(
                            "ALTER DATABASE QLTV SET SINGLE_USER WITH ROLLBACK IMMEDIATE", conn);
                        cmd1.ExecuteNonQuery();
                        //Thực hiện khôi phục
                        string query = $@"RESTORE DATABASE QLTV FROM DISK = '{open.FileName}' WITH REPLACE";
                        SqlCommand cmd2 = new SqlCommand(query, conn);
                        cmd2.ExecuteNonQuery();

                        //Cho phép nhiều người truy cập lại
                        SqlCommand cmd3 = new SqlCommand(
                            "ALTER DATABASE QLTV SET MULTI_USER", conn);
                        cmd3.ExecuteNonQuery();

                        MessageBox.Show("Khôi phục dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Lỗi khôi phục dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.SelectRandomTheme();
            ThemeManager.ApplyTheme(this);
            MessageBox.Show("Đã đổi giao diện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
