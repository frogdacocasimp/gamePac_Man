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
    public enum GameOverAction
    {
        None,
        PlayAgain,
        MainMenu
    }
    public partial class frmGameOver : Form
    {
        public GameOverAction SelectedAction { get; private set; } = GameOverAction.None;
        public frmGameOver()
        {
            InitializeComponent();
        }
        public frmGameOver(int currentScore, int highScore, int normalDots, int specialDots)
            : this(currentScore, highScore, normalDots, specialDots, null)
        {
        }
        //Thêm danh sách top10
        public frmGameOver(int currentScore, int highScore, int normalDots, int specialDots, List<string> top10Lines) : this()
        {
            lblScore.Text = $"Điểm chơi được: {currentScore}   |   Kỷ lục: {highScore}";
            lblDots.Text = $"Điểm thường: {normalDots}   |   Điểm đặc biệt: {specialDots}";

            // [THÊM] Nạp danh sách xếp hạng vào lstTop10
            lstTop10.Items.Clear();
            lstTop10.Items.Add("=== BẢNG XẾP HẠNG TOP 10 ===");

            if (top10Lines == null || top10Lines.Count == 0)
            {
                lstTop10.Items.Add("Chưa có dữ liệu xếp hạng.");
            }
            else
            {
                for (int i = 0; i < top10Lines.Count; i++)
                {
                    lstTop10.Items.Add($"{i + 1}. {top10Lines[i]}");
                }
            }
        }
        private void btnReplay_Click(object sender, EventArgs e)
        {
            SelectedAction = GameOverAction.PlayAgain;
            this.Close();
        }
        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            
        }

        private void btnMainMenu_Click_1(object sender, EventArgs e)
        {
            SelectedAction = GameOverAction.MainMenu;
            this.Close();
        }
    }
}
