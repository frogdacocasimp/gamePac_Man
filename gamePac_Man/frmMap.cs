using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace gamePac_Man
{
    public partial class frmMap : Form
    {
        // Kích thước bản đồ lớn và thông thoáng hơn
        const int ROWS = 25;
        const int COLS = 40;
        const int CELL = 25;
        const int MARGIN_X = 20;
        const int MARGIN_Y = 20;

        //Lưu thông tin từng hình vuông xanh lá
        struct PatrolEnemy
        {
            public int Row;
            public int Col;
            public int Dr;
            public int Dc;
            public int MinRow;
            public int MaxRow;
            public int MinCol;
            public int MaxCol;
        }
        struct TopEntry
        {
            public string Name;
            public int Score;
        }

        char[,] baseMap = new char[ROWS, COLS];
        char[,] map = new char[ROWS, COLS];

        int pacRow = 1;
        int pacCol = 1;
        int score = 0;

        int normalDotCount = 0;
        int specialDotCount = 0;
        int highScore = 0;
        bool isGameOver = false;
        bool isPaused = false;
        string playerName = "Player1";
        string gameMode = "Dễ";

        WindowsMediaPlayer mp3Player; 
        string bgmMp3Path = Path.Combine(Application.StartupPath, "NhacGame.mp3");
        string highScoreFile = Path.Combine(Application.StartupPath, "highscore.txt");
        string top10File = Path.Combine(Application.StartupPath, "top10.txt"); 
        List<TopEntry> top10List = new List<TopEntry>(); 
        List<PatrolEnemy> patrolEnemies = new List<PatrolEnemy>();
        Timer gameTimer = new Timer();
        // Mảng dữ liệu bản đồ mở rộng, chứa đầy đủ P, G và điểm thưởng 
        string[] easyMap=
        {
            "########################################",
            "#....o.............o...............o...#",
            "#.###.#####.#######.#######.#####.###..#",
            "#.#.#.#####.#######.#######.#####.#.#..#",
            "#.#......V.........o................#..#",
            "#.###o###.####.##.###.#######.###o###..#",
            "#.....#.....#o..#.....#..o..#.....#....#",
            "##.##.#####.#.#.#.###.#.#.#.#####.##.###",
            "#.o.#.#.....#...#.....#...#.....#.#.o..#",
            "#...#.#.###.###.###.###.###.###.#.#....#",
            "###.#.#.#.......#...#.......#.#.#.#.#.##",
            "#G......#.#######.###.#######.#....o...#",
            "#.###.#.#..o...............o..#.#.###..#",
            "#o..#.#.#####.###.#.#.###.#####.#.#....#",
            "#.....#...o.......#.#.......o...#.#....#",
            "#####.#.###.#####.#.#.#####.###.#.######",
            "#..o..............#.#..............o...#",
            "#.###.#####.#.###.#.#.#####.#####.###..#",
            "#...#.....#...#.........#...#.....#...V#",
            "#.#.#####.###.#.#######.#.###.#####.#..#",
            "#.#.....#....V#....o....#.....#.....#..#",
            "#.#####.#####.###########.#####.#####..#",
            "#.........#........o.......P#.......o..#",
            "#.#####.o.....###.....###.....o.###....#",
            "########################################"
        };
        string[] mediumMap =
        {
            "########################################",
            "#..o........#........o........#......o.#",
            "#.#####.###.#.#####.###.#####.#.###.##.#",
            "#V....#...#.#.....#.....#.....#.#...#..#",
            "#.###.###.#.#####.#####.#####.#.###.##.#",
            "#.#...o...#...V...#...#...V...#...o..#.#",
            "#.#.#####.#######.#.###.#.#######.###..#",
            "#...#.....#.......#.....#.......#...#..#",
            "###.#.###.#######.#####.#######.###.#.##",
            "#o..#...#...o.....#...#.....o...#...#..#",
            "#.#####.###.#####.#G..#.#####.###.###..#",
            "#.......#...#.....#...#.....#...#......#",
            "#.#######.###.#####.#####.###.#######..#",
            "#...o.........#.....#.....#.........o..#",
            "#.###.#######.#####.#.###.#####.#####.V#",
            "#...#.....o...#.....#.....#...o.....#..#",
            "###.#####.###.#####.#####.###.#####.##.#",
            "#...o.....#...#.....#.....#...#.....o..#",
            "#.#######.###.#####.#####.###.#######..#",
            "#.....#.....#.......o...V...#.....#....#",
            "#.###.#####.#####.#.#####.#####.#####..#",
            "#...#.....o.......#.....#.......o...#..#",
            "#.#######.#######.#.###.#######.#####..#",
            "#..o.......V......#...#...........P..o.#",
            "########################################"
        };
        string[] hardMap =
        {
            "########################################",
            "#G.o......#..........o..........#....o.#",
            "#.#######.#.#######.###.#######.#.####.#",
            "#...o.....#...#.....#...#.....#...o....#",
            "###.#####.###.#.#####.#####.#.###.####.#",
            "#...#...V...#.#...o...#...o...#.#...V..#",
            "#.###.#.###.#.#.#####.#####.#.#.###.##.#",
            "#.....#...#.#.#.....#...#.....#.#...#..#",
            "#.#######.#.#.#####.#G..#.#####.#.####.#",
            "#o....o...#.#...o...#...#...o...#.#..o.#",
            "#####.###.#.###.#####.#####.###.#.###.##",
            "#.....#...#...#.....#...#.....#...#....#",
            "#.###.#.#####.#####.#.###.#####.#.###..#",
            "#...#.#.....#...o...#...#...o...#.#....#",
            "###.#.#####.#.#####.#.###.#####.#.####.#",
            "#o..#.....#.#.....#.....#.....#.#...o..#",
            "#.#######.#.#####.#######.#####.#.####.#",
            "#.....o...#...#.....#...#.....#...o....#",
            "#.###.#######.#.#####.#####.#.#######..#",
            "#...#.....V...#...o...#...o...#...V....#",
            "#.###.#######.#####.#.###.#####.#####..#",
            "#.....o.......#.....#...#.....#.....o..#",
            "#.###########.#####.#.###.#####.######.#",
            "#..o..........#.....#...#.........P..o.#",
            "########################################"
        };
        string[] mapData;


        public frmMap()
        {
            InitializeComponent();
            LoadHighScore();
            LoadTop10();

            this.Text = "PAC-MAN - GAMEPLAY";
            this.ClientSize = new Size(COLS * CELL +MARGIN_X*2, ROWS * CELL +MARGIN_Y+105);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;

            gameTimer.Interval = 220;
            gameTimer.Tick += GameTimer_Tick;

            ApplyModeSettings();
            ChoiLai();
           
            // Gắn sự kiện vẽ bản đồ
            this.Paint += DrawMap;
            this.KeyDown += frmMap_KeyDown;
            this.KeyPreview = true;
        }
        //Nhận tên người chơi khi bấm Start
        public frmMap(string name, string mode) : this()
        {
            if (!string.IsNullOrWhiteSpace(name))
                playerName = name.Trim();

            if (!string.IsNullOrWhiteSpace(mode))
                gameMode = mode.Trim();

            ApplyModeSettings();
            ChoiLai();
        }
        private void ApplyModeSettings()
        {
            if (gameMode == "Trung bình")
            {
                mapData = mediumMap;
                gameTimer.Interval = 160;
            }
            else if (gameMode == "Khó")
            {
                mapData = hardMap;
                gameTimer.Interval = 115;
            }
            else
            {
                gameMode = "Dễ";
                mapData = easyMap;
                gameTimer.Interval = 220;
            }
        }

        private void frmMap_Load(object sender, EventArgs e)
        {
        }
        private void frmMap_KeyDown(object sender, KeyEventArgs e)
        {
            if (isGameOver) return;
            if (e.KeyCode == Keys.Escape)
            {
                TogglePause();
                return;
            }
            if (isPaused)
            {
                if (e.KeyCode == Keys.Y)
                {
                    VeGiaoDienChinh();
                }
                else if (e.KeyCode == Keys.N)
                {
                    isPaused = false;
                    gameTimer.Start();
                    ResumeMp3Bgm();
                    UpdateTitleCoords();
                    this.Invalidate();
                }
                return;
            }
            int newRow = pacRow;
            int newCol = pacCol;

            if (e.KeyCode == Keys.W) newRow--;
            else if (e.KeyCode == Keys.S) newRow++;
            else if (e.KeyCode == Keys.A) newCol--;
            else if (e.KeyCode == Keys.D) newCol++;
            else return;

            if (newRow < 0 || newRow >= ROWS || newCol < 0 || newCol >= COLS) return;

            char targetCell = map[newRow, newCol];

            // Đi thẳng vào ô có G hoặc V thì thua ngay lập tức
            if (targetCell == 'G' || targetCell == 'V')
            {
                HandleGameOver();
                return;
            }

            // Không đi xuyên qua tường '#'
            if (targetCell == '#') return;

            // Cập nhật vị trí mới của Pac-Man
            map[pacRow, pacCol] = ' ';
            pacRow = newRow;
            pacCol = newCol;
            map[pacRow, pacCol] = 'P';

            // Cộng điểm nếu ăn '.' hoặc 'o', đồng thời xóa chấm điểm trên baseMap
            EatDot(targetCell);
            baseMap[pacRow, pacCol] = ' ';

            // Chỉ kiểm tra nếu G hoặc V vừa đè lên ô của P ở tick trước đó
            if (map[pacRow, pacCol] != 'P')
            {
                HandleGameOver();
                return;
            }
            // Cập nhật tọa độ P, G, V trên thanh tiêu đề và vẽ lại màn hình
            UpdateTitleCoords();
            this.Invalidate();            
        }
        //Tạm dừng trò chơi
        private void TogglePause()
        {
            if (!isPaused)
            {
                isPaused = true;
                gameTimer.Stop();
                PauseMp3Bgm();
                this.Text = "TAM DUNG - Nhan Y: Main Menu | N: Tiep tuc";
            }
            else
            {
                isPaused = false;
                gameTimer.Start();
                ResumeMp3Bgm();
                UpdateTitleCoords();
            }
            this.Invalidate();
        }
        //Hàm vẽ bản đồ, nhân vật và điểm thưởng 
        private void DrawMap(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    int x = MARGIN_X + j * CELL;
                    int y = MARGIN_Y + i * CELL;
                    char cellType = map[i, j];

                    if (cellType == '#')
                    {
                        // 1. Vẽ tường (#) màu xanh dương
                        g.FillRectangle(Brushes.Blue, x, y, CELL, CELL);
                    }
                    else
                    {
                        // Vẽ nền đường đi màu đen mặc định
                        g.FillRectangle(Brushes.Black, x, y, CELL, CELL);

                        if (cellType == '.')
                        {
                            // 2. Vẽ điểm thưởng (.) 
                            g.FillEllipse(Brushes.Yellow, x + CELL / 3, y + CELL / 3, CELL / 3, CELL / 3);
                        }
                        else if (cellType == 'o')
                        {
                            // 3.Điểm thưởng đặc biệt 
                            g.FillEllipse(Brushes.Orange, x + 4, y + 4, CELL - 8, CELL - 8);
                        }
                        else if (cellType == 'P')
                        {
                            // 4. Vẽ Pac-Man (P) hình tròn màu vàng lớn
                            g.FillEllipse(Brushes.Gold, x + 2, y + 2, CELL - 4, CELL - 4);
                        }
                        else if (cellType == 'G')
                        {
                            // 5. Vẽ Ghost (G) hình vuông màu đỏ
                            g.FillRectangle(Brushes.Red, x + 2, y + 2, CELL - 4, CELL - 4);
                        }
                        else if (cellType == 'V') 
                        {
                            // 6. Vẽ lính(V) hình vuông màu xanh lá
                            g.FillRectangle(Brushes.LimeGreen, x + 2, y + 2, CELL - 4, CELL - 4);
                        }
                    }
                }
            }
            DrawStatsPanel(g);
            
        }
        // Ham ve bang thong tin o goc trai duoi ban do
        private void DrawStatsPanel(Graphics g)
        {
            int panelX = MARGIN_X;
            int panelY = MARGIN_Y + ROWS * CELL + 10;
            int panelW = 340;
            int panelH = 82;

            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(25, 25, 45)))
            using (Pen borderPen = new Pen(Color.DodgerBlue, 2))
            using (Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                g.FillRectangle(bgBrush, panelX, panelY, panelW, panelH);
                g.DrawRectangle(borderPen, panelX, panelY, panelW, panelH);

                g.DrawString($"Người chơi: {playerName}",
                    titleFont, Brushes.LightGreen, panelX + 12, panelY + 8);
                g.DrawString($"Điểm thường: {normalDotCount}   |   Điểm đặc biệt: {specialDotCount}",
                    titleFont, Brushes.LightYellow, panelX + 12, panelY + 30);

                g.DrawString($"Điểm hiện tại: {score}   |   Kỷ lục cao nhất: {highScore}",
                    titleFont, Brushes.Cyan, panelX + 12, panelY + 52);
            }
            if (isPaused)
            {
                int pauseX = panelX + panelW + 15;
                int pauseY = panelY;
                int pauseW = 430;
                int pauseH = 82;

                using (SolidBrush pauseBg = new SolidBrush(Color.FromArgb(25, 25, 45)))
                using (Pen pauseBorder = new Pen(Color.Yellow, 2))
                using (Font pauseFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                {
                    g.FillRectangle(pauseBg, pauseX, pauseY, pauseW, pauseH);
                    g.DrawRectangle(pauseBorder, pauseX, pauseY, pauseW, pauseH);

                    g.DrawString("ĐANG TẠM DỪNG",
                        pauseFont, Brushes.Yellow, pauseX + 12, pauseY + 10);

                    g.DrawString("Nhấn Y(Yes): Về Main Menu   |   Nhấn N(No): Tiếp tục chơi",
                        pauseFont, Brushes.LightGreen, pauseX + 12, pauseY + 42);
                }
            }
        }
        //Hàm tính điểm thưởng 
        private void EatDot(char cellType)
        {
            if (cellType == '.')
            {
                score += 20;
                normalDotCount++;
            }
            else if (cellType == 'o')
            {
                score += 100;
                specialDotCount++;
            }

            if (score > highScore)
            {
                highScore = score;
                SaveHighScore();
            }
        }
        // Ham tim o buoc tiep theo ngan nhat tu G den P 
        private Point GetNextStepBFS(int startRow, int startCol, int targetRow, int targetCol)
        {
            if (startRow == targetRow && startCol == targetCol)
                return new Point(startCol, startRow);

            bool[,] visited = new bool[ROWS, COLS];
            Point[,] parent = new Point[ROWS, COLS];
            Queue<Point> queue = new Queue<Point>();

            visited[startRow, startCol] = true;
            queue.Enqueue(new Point(startCol, startRow));

            int[] dr = { -1, 1, 0, 0 };
            int[] dc = { 0, 0, -1, 1 };

            bool found = false;

            while (queue.Count > 0)
            {
                Point cur = queue.Dequeue();
                int r = cur.Y;
                int c = cur.X;

                if (r == targetRow && c == targetCol)
                {
                    found = true;
                    break;
                }

                for (int i = 0; i < 4; i++)
                {
                    int nr = r + dr[i];
                    int nc = c + dc[i];

                    if (nr >= 0 && nr < ROWS && nc >= 0 && nc < COLS &&
                        !visited[nr, nc] && baseMap[nr, nc] != '#'&& map[nr,nc]!='V')
                    {
                        visited[nr, nc] = true;
                        parent[nr, nc] = cur;
                        queue.Enqueue(new Point(nc, nr));
                    }
                }
            }

            if (!found)
                return new Point(startCol, startRow);

            int currR = targetRow;
            int currC = targetCol;

            while (!(parent[currR, currC].Y == startRow && parent[currR, currC].X == startCol))
            {
                Point p = parent[currR, currC];
                currR = p.Y;
                currC = p.X;
            }

            return new Point(currC, currR);
        }

        // Ham di chuyen tat ca cac con Ghost (G) theo ket qua BFS
        private bool MoveGhostsBFS()
        {
            List<Point> ghosts = new List<Point>();
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (map[i, j] == 'G')
                        ghosts.Add(new Point(j, i));
                }
            }

            foreach (Point g in ghosts)
            {
                int gr = g.Y;
                int gc = g.X;

                Point next = GetNextStepBFS(gr, gc, pacRow, pacCol);
                int nr = next.Y;
                int nc = next.X;

                if ((nr == g.Y && nc == g.X) || map[nr, nc] == 'G' || map[nr, nc] == 'V')
                    continue;

                bool hitPac = (nr == pacRow && nc == pacCol);

                map[gr, gc] = baseMap[gr, gc];
                map[nr, nc] = 'G';

                if (hitPac)
                    return true;
            }

            return false;
        }
        // Ham doc ky luc cao nhat tu file luu tru
        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(highScoreFile) && int.TryParse(File.ReadAllText(highScoreFile).Trim(), out int saved))
                {
                    highScore = saved;
                }
            }
            catch
            {
                highScore = 0;
            }
        }
        private void UpdateTitleCoords()
        {
            string ghostPos = "";
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (map[i, j] == 'G')
                    {
                        if (ghostPos != "") ghostPos += ", ";
                        ghostPos += $"G({i},{j})";
                    }
                }
            }

            string patrolPos = "";
            foreach (var enemy in patrolEnemies)
            {
                if (patrolPos != "") patrolPos += ", ";
                patrolPos += $"V({enemy.Row},{enemy.Col})";
            }

            this.Text = $"P:({pacRow},{pacCol}) | {ghostPos} | {patrolPos}";
        }
        // Ham luu ky luc cao nhat khi pha ky luc moi
        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(highScoreFile, highScore.ToString());
            }
            catch
            {
            }
        }
        // Ham dat lai toan bo ban do va chi so de choi lai
        private void ChoiLai()
        {
            if (mapData == null || mapData.Length == 0)
                ApplyModeSettings();
            score = 0;
            normalDotCount = 0;
            specialDotCount = 0;
            isGameOver = false;
            isPaused = false;

            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (j < mapData[i].Length)
                    {
                        char ch = mapData[i][j];
                        map[i, j] = ch;
                        baseMap[i, j] = (ch == 'P' || ch == 'G'||ch=='V') ? ' ' : ch;
                        if (ch == 'P')
                        {
                            pacRow = i;
                            pacCol = j;
                        }
                    }
                    else
                    {
                        map[i, j] = ' ';
                        baseMap[i, j] = ' ';
                    }
                }
            }
            InitPatrolEnemies();
            UpdateTitleCoords();
            gameTimer.Start();
            PlayMp3BgmFromStart();
            this.Invalidate();
        }

        private void HandleGameOver()
        {
            if (isGameOver) return;
            isGameOver = true;
            PauseMp3Bgm();
            gameTimer.Stop();
            SaveTop10();

            List<string> top10Lines = new List<string>();
            foreach (var item in top10List)
            {
                top10Lines.Add($"{item.Name} - {item.Score} đ");
            }
            using (frmGameOver dlg = new frmGameOver(score, highScore, normalDotCount, specialDotCount, top10Lines))
            {
                dlg.ShowDialog(this);

                if (dlg.SelectedAction == GameOverAction.PlayAgain)
                {
                    ChoiLai();
                }
                else if (dlg.SelectedAction == GameOverAction.MainMenu)
                {
                    VeGiaoDienChinh();
                }
            }
        }
        
        private void VeGiaoDienChinh()
        {
            gameTimer.Stop();
            this.Close();
        }
        private void InitPatrolEnemies()
        {
            patrolEnemies.Clear();

            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (mapData[i][j] != 'V') continue;

                    baseMap[i, j] = ' ';
                    map[i, j] = 'V';

                    int minC = j, maxC = j;
                    while (minC - 1 >= 0 && baseMap[i, minC - 1] != '#' && (j - (minC - 1)) <= 5) minC--;
                    while (maxC + 1 < COLS && baseMap[i, maxC + 1] != '#' && ((maxC + 1) - j) <= 5) maxC++;

                    int minR = i, maxR = i;
                    while (minR - 1 >= 0 && baseMap[minR - 1, j] != '#' && (i - (minR - 1)) <= 5) minR--;
                    while (maxR + 1 < ROWS && baseMap[maxR + 1, j] != '#' && ((maxR + 1) - i) <= 5) maxR++;

                    int spanH = maxC - minC;
                    int spanV = maxR - minR;

                    if (spanH >= spanV && spanH > 0)
                    {
                        patrolEnemies.Add(new PatrolEnemy
                        {
                            Row = i,
                            Col = j,
                            Dr = 0,
                            Dc = (maxC > j) ? 1 : -1,
                            MinRow = i,
                            MaxRow = i,
                            MinCol = minC,
                            MaxCol = maxC
                        });
                    }
                    else if (spanV > 0)
                    {
                        patrolEnemies.Add(new PatrolEnemy
                        {
                            Row = i,Col = j,Dr = (maxR > i) ? 1 : -1,Dc = 0,
                            MinRow = minR,MaxRow = maxR,
                            MinCol = j,MaxCol = j
                        });
                    }
                    else
                    {
                        patrolEnemies.Add(new PatrolEnemy
                        {
                            Row = i,Col = j,Dr = 0,Dc = 0,
                            MinRow = i,MaxRow = i,MinCol = j,MaxCol = j
                        });
                    }
                }
            }
        }

        private bool CanStepPatrol(PatrolEnemy enemy, int r, int c)
        {
            return r >= enemy.MinRow && r <= enemy.MaxRow &&
                   c >= enemy.MinCol && c <= enemy.MaxCol &&
                   r >= 0 && r < ROWS && c >= 0 && c < COLS &&
                   baseMap[r, c] != '#';
        }
        //Di chuyển 3 con hình vuông xanh lá trong vùng cố định
        private bool MovePatrolEnemies()
        {
            for (int i = 0; i < patrolEnemies.Count; i++)
            {
                PatrolEnemy enemy = patrolEnemies[i];
                int nr = enemy.Row + enemy.Dr;
                int nc = enemy.Col + enemy.Dc;

                bool outOfRange = nr < enemy.MinRow || nr > enemy.MaxRow ||
                                  nc < enemy.MinCol || nc > enemy.MaxCol ||
                                  nr < 0 || nr >= ROWS || nc < 0 || nc >= COLS;
                bool hitWall = !outOfRange && baseMap[nr, nc] == '#';

                if (outOfRange || hitWall)
                {
                    enemy.Dr = -enemy.Dr;
                    enemy.Dc = -enemy.Dc;
                    nr = enemy.Row + enemy.Dr;
                    nc = enemy.Col + enemy.Dc;

                    if (nr < enemy.MinRow || nr > enemy.MaxRow ||
                        nc < enemy.MinCol || nc > enemy.MaxCol ||
                        nr < 0 || nr >= ROWS || nc < 0 || nc >= COLS || baseMap[nr, nc] == '#')
                    {
                        patrolEnemies[i] = enemy;
                        continue;
                    }
                }

                if (map[nr, nc] == 'G' || map[nr, nc] == 'V')
                {
                    patrolEnemies[i] = enemy;
                    continue;
                }

                bool hitPac = (nr == pacRow && nc == pacCol);

                map[enemy.Row, enemy.Col] = baseMap[enemy.Row, enemy.Col];
                enemy.Row = nr;
                enemy.Col = nc;
                map[enemy.Row, enemy.Col] = 'V';
                patrolEnemies[i] = enemy;

                if (hitPac)
                    return true;
            }

            return false;
        }
        //Hàm chạy tự động theo nhịp 
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (isGameOver || isPaused) return;

            bool caughtGhost = MoveGhostsBFS();
            bool caughtByPatrol = MovePatrolEnemies();

            UpdateTitleCoords();
            this.Invalidate();

            if (caughtGhost || caughtByPatrol)
                HandleGameOver();
        }
        // [THÊM] Đọc danh sách Top 10 từ file top10.txt
        private void LoadTop10()
        {
            top10List.Clear();
            try
            {
                if (!File.Exists(top10File)) return;

                foreach (string line in File.ReadAllLines(top10File))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2 && int.TryParse(parts[1].Trim(), out int pts))
                    {
                        string name = string.IsNullOrWhiteSpace(parts[0]) ? "Player1" : parts[0].Trim();
                        AddOrUpdateTopEntry(name, pts);
                    }
                }

                SortAndTrimTop10();
            }
            catch
            {
                top10List.Clear();
            }
        }
        //Chỉ lưu tên khác nhau
        private void AddOrUpdateTopEntry(string name, int pts)
        {
            for (int i = 0; i < top10List.Count; i++)
            {
                if (string.Equals(top10List[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    if (pts > top10List[i].Score)
                    {
                        top10List[i] = new TopEntry { Name = top10List[i].Name, Score = pts };
                    }
                    return;
                }
            }

            top10List.Add(new TopEntry { Name = name, Score = pts });
        }
        //Sắp xếp giảm dần theo điểm
        private void SortAndTrimTop10()
        {
            top10List.Sort((a, b) => b.Score.CompareTo(a.Score));
            if (top10List.Count > 10)
                top10List.RemoveRange(10, top10List.Count - 10);
        }
        //Lưu kết quả ván hiện tại vào danh sách Top 10
        private void SaveTop10()
        {
            AddOrUpdateTopEntry(playerName, score);
            SortAndTrimTop10();

            try
            {
                List<string> lines = new List<string>();
                foreach (var item in top10List)
                    lines.Add($"{item.Name}|{item.Score}");

                File.WriteAllLines(top10File, lines);
            }
            catch
            {
            }
        }
        //Phát nhạc nền .mp3 lặp lại liên tục
        private void PlayMp3BgmFromStart()
        {
            try
            {
                if (!File.Exists(bgmMp3Path)) return;

                if (mp3Player == null)
                {
                    mp3Player = new WindowsMediaPlayer();
                    mp3Player.settings.setMode("loop", true);
                    mp3Player.settings.volume = 35;
                }

                if (mp3Player.URL != bgmMp3Path)
                    mp3Player.URL = bgmMp3Path;

                mp3Player.controls.currentPosition = 0; 
                mp3Player.controls.play();
            }
            catch
            {
            }
        }

        //Tạm dừng nhạc nền
        private void PauseMp3Bgm()
        {
            try
            {
                mp3Player?.controls.pause();
            }
            catch
            {
            }
        }
        //Phát tiếp nhạc từ đoạn đang tạm dừng (dùng khi nhấn N để tiếp tục)
        private void ResumeMp3Bgm()
        {
            try
            {
                if (mp3Player == null)
                {
                    PlayMp3BgmFromStart();
                    return;
                }

                mp3Player.controls.play();
            }
            catch
            {
            }
        }
        //Dừng hẳn và đóng trình phát khi form đóng
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (mp3Player != null)
                {
                    mp3Player.controls.stop();
                    mp3Player.close();
                    mp3Player = null;
                }
            }
            catch
            {
            }

            base.OnFormClosing(e);
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!isGameOver && !isPaused)
                PlayMp3BgmFromStart();
        }
    }
}