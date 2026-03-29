using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Концентрация
{
    public partial class Form1 : Form
    {
        int width = 5;
        int height = 3;
        int x1, x2, y1, y2 = 0;
        int cardsToClose = 0;
        double score = 0;
        double scoreMultiplicator = 0;

        Random rnd = new Random();

        Panel panel1 = new Panel();
        PictureBox[,] pic = new PictureBox[2, 2];
        int[,] cardIndex;          
        int card1Index = -1;        
        int card2Index = -1;         

        Image img1 = Properties.Resources.classicCard1;
        Image img2 = Properties.Resources.classicCard2;
        Image img3 = Properties.Resources.classicCard3;
        Image img4 = Properties.Resources.classicCard4;
        Image img5 = Properties.Resources.classicCard5;
        Image imgJoncker = Properties.Resources.classicCardJ;
        Image imgBack = Properties.Resources.classicCardBack;
        Image imgbackground = Properties.Resources.classicPhone;

        bool extraMode = false;            
        int lives = 3;                   
        int pairsFound = 0;
        public Form1()
        {
            InitializeComponent();
            setWindows();
            
        }
        // Старт
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(toolStripTextBox2.Text))
            {
                start();
            }
            else
            {
                MessageBox.Show("Введите логин");
            }
        }
        private void start()
        {
            score = 0;
            scoreMultiplicator = 0;
            x1 = x2 = y1 = y2 = 0;
            card1Index = -1;
            card2Index = -1;
            lives = 3;
            pairsFound = 0;

            pic = new PictureBox[0, 0];
            createCards(width, height);

            this.Size = new Size((width * 70) + 15, (height * 100) + 50);
            toolStripMenuItem1.Enabled = false;
            toolStripMenuItem2.Enabled = false;
            дизайнToolStripMenuItem.Enabled = false;
            toolStripMenuItem6.Enabled = true;

            scoreUpdate();
        }

        private void setWindows()
        {
            toolStripMenuItem6.Enabled = false;
            toolStripMenuItem7.Enabled = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            toolStripMenuItem2.Text = "Сложность: Легко";
            this.Controls.Add(panel1);
            panel1.Dock = DockStyle.Fill;
           
            panel1.BackgroundImage = imgbackground;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            
            toolStripComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            toolStripComboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            toolStripComboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            scoreUpdate();
        }

        private void createCards(int width, int height)
        {
            panel1.Controls.Clear();
            pic = new PictureBox[width, height];
            cardIndex = new int[width, height];

            int totalCards = width * height;
            int pairsCount = (totalCards - 1) / 2;   
            List<int> indices = new List<int>();

            // Генерация обычных пар
            for (int p = 0; p < pairsCount; p++)
            {
                int imgIdx = rnd.Next(0, 5); 
                indices.Add(imgIdx);
                indices.Add(imgIdx);
            }
            // Добавляем джокера 
            indices.Add(5);

            // Перемешивание списка
            int n = indices.Count;
            for (int i = 0; i < n; i++)
            {
                int j = rnd.Next(i, n);
                int temp = indices[i];
                indices[i] = indices[j];
                indices[j] = temp;
            }

            // Заполнение массив индексов
            int idx = 0;
            for (int j = 0; j < height; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    cardIndex[i, j] = indices[idx++];
                }
            }

            // Добавление карт на форму
            for (int j = 0; j < height; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    pic[i, j] = new PictureBox();
                    panel1.Controls.Add(pic[i, j]);
                    pic[i, j].Name = $"pic{formatNumber(i)}{formatNumber(j)}";
                    pic[i, j].Size = new Size(60, 90);
                    pic[i, j].Location = new Point(10 + (5 + 60) * i, 30 + (5 + 90) * j);
                    pic[i, j].Click += new EventHandler(picClick);
                    pic[i, j].SizeMode = PictureBoxSizeMode.StretchImage;
                    pic[i, j].Image = imgBack; 
                }
            }
        }

        private string formatNumber(int a)
        {
            if (a > 9)
            {
                return a.ToString();
            }
            else
            {
                return "0" + a.ToString();
            }
        }

        // Клик по карте
        private void picClick(object sender, EventArgs e)
        {
            PictureBox selectPic = sender as PictureBox;

            // Если карта уже открыта
            if (selectPic.Image != imgBack)
            {
                return;
            }

            int i = int.Parse(selectPic.Name[3].ToString() + selectPic.Name[4].ToString());
            int j = int.Parse(selectPic.Name[5].ToString() + selectPic.Name[6].ToString());

            int index = cardIndex[i, j];             
            selectPic.Image = GetCardImage(index); 

            // Джокер
            if (index == 5)
            {
                if (card1Index == -1)
                {
                    card1Index = index;
                    x1 = i; y1 = j;
                    cardsToClose = 1;
                }
                else if (card2Index == -1)
                {
                    card2Index = index;
                    x2 = i; y2 = j;
                    cardsToClose = 2;
                }

                // Проверка на открытие всех карт
                if (checkCards())
                {
                    string message = $"Поздравляем, вы победили! Записать ваши очки? : {score}";
                    DialogResult result = MessageBox.Show(message, "Победа", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        SqlCommand cmd = new SqlCommand("INSERT INTO [Scores] (Login, Score) VALUES (@val1, @val2)", BD.conn);
                        cmd.Parameters.Add(new SqlParameter("@val1", SqlDbType.NVarChar)).Value = toolStripTextBox2.Text;
                        cmd.Parameters.Add(new SqlParameter("@val2", SqlDbType.Int)).Value = (int)score;
                        BD.openSQL();
                        cmd.ExecuteNonQuery();
                        BD.closeSQL();
                    }
                    stop();
                    return;
                }

                MessageBox.Show("Джонклер!");
                offOnCards(false);
                timer1.Start();
                card1Index = -1;
                card2Index = -1;
                return;
            }

            // Обычная карта
            if (card1Index == -1)
            {
                card1Index = index;
                x1 = i; 
                y1 = j;
            }
            else if (card2Index == -1)
            {
                card2Index = index;
                x2 = i; 
                y2 = j;

                // Пара
                if (card1Index == card2Index)  
                {
                    MessageBox.Show("Пара");
                    scorring();
                    scoreMultiplicator++;

                    // Экстар режим
                    if (extraMode)
                    {
                        pairsFound++;
                        if (pairsFound >= 5)
                        {
                            cardMixing();
                        }
                    }
                    x1 = 0;
                    x2 = 0;
                    y1 = 0;
                    y2 = 0;
                }
                // Не пара
                else
                {
                    MessageBox.Show("Не пара");
                    offOnCards(false);
                    cardsToClose = 2;
                    timer1.Start();
                    scoreMultiplicator = 0;

                    // Экстар режим
                    if (extraMode)
                    {
                        lives--;
                        scoreUpdate();
                        if (lives <= 0)
                        {
                            MessageBox.Show("Вы проиграли!");
                            stop();
                            return;
                        }
                    }
                }
                card1Index = -1;
                card2Index = -1;
            }
        }

        // Возвращение картинки карты по индексу
        private Image GetCardImage(int index)
        {
            switch (index)
            {
                case 0: return img1;
                case 1: return img2;
                case 2: return img3;
                case 3: return img4;
                case 4: return img5;
                case 5: return imgJoncker;
                default: return imgBack;
            }
        }

        // Контроль кликабельности карт
        private void offOnCards(bool isClickable)
        {
            foreach (var pictureBox in pic)
            {
                pictureBox.Enabled = isClickable;
            }
        }

        // Таймер, для закрытия неверных карт
        private void timer1_Tick(object sender, EventArgs e)
        {
            pic[x1, y1].Image = imgBack;
            if (cardsToClose == 2)
            {
                pic[x2, y2].Image = imgBack;
            }
            
            offOnCards(true);
            x1 = 0;  
            x2 = 0;
            y1 = 0;
            y2 = 0;
            cardsToClose = 0;
            timer1.Stop();
        }

        // Проверка открытых карт
        private bool checkCards()
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is PictureBox picBox)
                {
                    if (picBox.Image == imgBack)
                        return false;
                }
            }
            return true;
        }

        // Очки
        private void scorring()
        {
            if (scoreMultiplicator == 0)
            {
                score += 10;
            }    
                
            else
            {
                score += 10 * (1.5 * scoreMultiplicator);
            }
            scoreUpdate();
        }
        private void scoreUpdate()
        {
            if (extraMode)
            {
                toolStripMenuItem7.Text = $"Жизни: {lives}|Очки: {score}";
            }
            else
            {
                toolStripMenuItem7.Text = $"Очки: {score}";

            }
        }

        // Стоп
        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            stop();
        }
        private void stop()
        {
            offOnCards(false);
            toolStripMenuItem1.Enabled = true;
            toolStripMenuItem2.Enabled = true;
            toolStripMenuItem6.Enabled = false;
            дизайнToolStripMenuItem.Enabled = true;
        }

        // Сложность
        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            toolStripMenuItem2.Text = "Сложность: Легко";
            width = 5; 
            height = 3;
        }
        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            toolStripMenuItem2.Text = "Сложность: Средне";
            width = 7; 
            height = 5;
        }
        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            toolStripMenuItem2.Text = "Сложность: Тяжело";
            width = 9; 
            height = 7;
        }

        // Дизайн
        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (toolStripComboBox1.Text)
            {
                case "Классика":
                    imgBack = Properties.Resources.classicCardBack;
                    break;
                case "Бэбей":
                    imgBack = Properties.Resources.bebeyCardBack;
                    break;
                case "СССР":
                    imgBack = Properties.Resources.usssrCarBack;
                    break;
                case "JoJo":
                    imgBack = Properties.Resources.jojoCardBack;
                    break;
                case "Хаос":
                    imgBack = Properties.Resources.ChaosCardBack;
                    break;
            }
        }
        private void toolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (toolStripComboBox2.Text)
            {
                case "Классика":
                    imgbackground = Properties.Resources.classicPhone;
                    break;
                case "Бэбей":
                    imgbackground = Properties.Resources.bebeyPhone;
                    break;
                case "СССР":
                    imgbackground = Properties.Resources.usssrPhone;
                    break;
                case "JoJo":
                    imgbackground = Properties.Resources.jojoPhone;
                    break;
                case "Хаос":
                    imgbackground = Properties.Resources.ChaosPhone;
                    break;
            }
            panel1.BackgroundImage = imgbackground;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
        }
        private void toolStripComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (toolStripComboBox3.Text)
            {
                case "Классика":
                    img1 = Properties.Resources.classicCard1;
                    img2 = Properties.Resources.classicCard2;
                    img3 = Properties.Resources.classicCard3;
                    img4 = Properties.Resources.classicCard4;
                    img5 = Properties.Resources.classicCard5;
                    imgJoncker = Properties.Resources.classicCardJ;
                    break;
                case "Бэбей":
                    img1 = Properties.Resources.bebeyCard1;
                    img2 = Properties.Resources.bebeyCard2;
                    img3 = Properties.Resources.bebeyCard3;
                    img4 = Properties.Resources.bebeyCard4;
                    img5 = Properties.Resources.bebeyCard5;
                    imgJoncker = Properties.Resources.bebeyCardJ;
                    break;
                case "СССР":
                    img1 = Properties.Resources.usssrCard1;
                    img2 = Properties.Resources.usssrCard2;
                    img3 = Properties.Resources.usssrCard3;
                    img4 = Properties.Resources.usssrCard4;
                    img5 = Properties.Resources.usssrCard5;
                    imgJoncker = Properties.Resources.usssrCardJ;
                    break;
                case "JoJo":
                    img1 = Properties.Resources.jojoCard1;
                    img2 = Properties.Resources.jojoCard2;
                    img3 = Properties.Resources.jojoCard3;
                    img4 = Properties.Resources.jojoCard4;
                    img5 = Properties.Resources.jojoCard5;
                    imgJoncker = Properties.Resources.jojoCardJ;
                    break;
                case "Хаос":
                    img1 = Properties.Resources.ChaosCard1;
                    img2 = Properties.Resources.ChaosCard2;
                    img3 = Properties.Resources.ChaosCard3;
                    img4 = Properties.Resources.ChaosCard4;
                    img5 = Properties.Resources.ChaosCard5;
                    imgJoncker = Properties.Resources.ChaosCardJ;
                    break;
            }
        }

        //Экстра режим
        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            if (extraMode == false)
            {
                extraMode = true;
                toolStripMenuItem9.Text = "Экстра режим - вкл";
                toolStripMenuItem9.BackColor = Color.Magenta;
                toolStripMenuItem2.BackColor = Color.Magenta;

            }
            else
            {
                extraMode = false;
                toolStripMenuItem9.Text = "Экстра режим - выкл";
                toolStripMenuItem9.BackColor = SystemColors.Control;
                toolStripMenuItem2.BackColor = SystemColors.Control;
            }
        }
        private void cardMixing()
        {
            // Сбор координат закрытых карт и их индексов
            List<(int x, int y, int index)> closed = new List<(int, int, int)>();
            for (int j = 0; j < height; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    if (pic[i, j].Image == imgBack)
                    {
                        closed.Add((i, j, cardIndex[i, j]));
                    }       
                }      
            }
               
            // Перетасовка
            int n = closed.Count;
            for (int i = 0; i < n; i++)
            {
                int r = rnd.Next(i, n);
                var temp = closed[i];
                closed[i] = closed[r];
                closed[r] = temp;
            }

            // Перезапись
            for (int k = 0; k < n; k++)
            {
                var item = closed[k];
                cardIndex[item.x, item.y] = item.index;
            }
        }
    }
}
