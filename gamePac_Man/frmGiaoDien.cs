using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gamePac_Man
{
    public partial class frmGiaoDien : Form
    {
        public frmGiaoDien()
        {
            InitializeComponent();
        }

        private void frmGiaoDien_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if (!PromptGameConfig(out string playerName, out string mode))
                return;

            frmMap f = new frmMap(playerName, mode);
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            frmHowToPlay f = new frmHowToPlay();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
        //Nhập tên người chơi
        private bool PromptGameConfig(out string playerName, out string mode)
        {
            playerName = "Player1";
            mode = "Dễ";

            using (Form dlg = new Form())
            using (Label lblName = new Label())
            using (TextBox txtName = new TextBox())
            using (Label lblMode = new Label())
            using (ComboBox cboMode = new ComboBox())
            using (Button btnOk = new Button())
            using (Button btnCancel = new Button())
            {
                dlg.Text = "NHẬP TÊN & CHỌN CHẾ ĐỘ";
                dlg.ClientSize = new Size(340, 175);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.FromArgb(25, 25, 45);

                lblName.Text = "Tên người chơi:";
                lblName.ForeColor = Color.Cyan;
                lblName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                lblName.SetBounds(18, 16, 130, 22);

                txtName.Text = "Player1";
                txtName.Font = new Font("Segoe UI", 9.5f);
                txtName.SetBounds(150, 14, 170, 26);

                lblMode.Text = "Chế độ chơi:";
                lblMode.ForeColor = Color.LightYellow;
                lblMode.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                lblMode.SetBounds(18, 56, 130, 22);

                cboMode.DropDownStyle = ComboBoxStyle.DropDownList;
                cboMode.Font = new Font("Segoe UI", 9.5f);
                cboMode.Items.AddRange(new object[] { "Dễ", "Trung bình", "Khó" });
                cboMode.SelectedIndex = 0;
                cboMode.SetBounds(150, 54, 170, 26);

                btnOk.Text = "Bắt đầu";
                btnOk.DialogResult = DialogResult.OK;
                btnOk.BackColor = Color.DodgerBlue;
                btnOk.ForeColor = Color.White;
                btnOk.FlatStyle = FlatStyle.Flat;
                btnOk.SetBounds(146, 115, 85, 34);

                btnCancel.Text = "Hủy";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.BackColor = Color.DimGray;
                btnCancel.ForeColor = Color.White;
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.SetBounds(237, 115, 85, 34);

                dlg.Controls.AddRange(new Control[]
                {
                    lblName, txtName, lblMode, cboMode, btnOk, btnCancel
                });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return false;

                playerName = string.IsNullOrWhiteSpace(txtName.Text) ? "Player1" : txtName.Text.Trim();
                mode = cboMode.SelectedItem.ToString();
                return true;
            }
        }

    }
}
