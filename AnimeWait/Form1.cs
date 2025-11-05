using System;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using HtmlAgilityPack;
using System.IO;
using ContentAlignment = System.Drawing.ContentAlignment;
using IWshRuntimeLibrary;


namespace AnimeWait
{
    public partial class Form1 : Form
    {
        Color ongoind_color = Color.FromArgb(66, 135, 245);
        Color release_color = Color.FromArgb(66, 245, 102);
        Color anons_color = Color.FromArgb(236, 245, 66);
        int rowWidth = 120;
        
        private NotifyIcon _tray;
        private Timer _timer;
        public Form1()
        {
            InitializeComponent();

            try
            {
                LoadFile("data.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            Updater updater = new Updater();
            updater.CheckAndUpdate();

            _tray = new NotifyIcon
            {

                Icon = Properties.Resources.AnimeWait,
                Visible = true,
                Text = "AnimeWait",

            };

            _tray.ContextMenuStrip = BuildContexMenu();
            _tray.BalloonTipClicked += (s, e) =>
            {
                ShowInTaskbar = true;
                Show();
                WindowState = FormWindowState.Normal;

            };

            _timer = new Timer { Interval = 10_800_000 };
            _timer.Tick += Timer_Tick;

            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;


            


        }
        private void NewMessage(string message)
        {

            _tray.BalloonTipTitle = "Статус изменился...";
            _tray.BalloonTipText = message;
            _tray.BalloonTipIcon = ToolTipIcon.Info;
            _tray.ShowBalloonTip(5000); // время в мс


        }
        private async void Timer_Tick(object senser, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                string message = await reSearch();

                
            }
            else
            {
                _timer.Stop();
            }

        }

        public class AnimeInfo
        {
            public string Title { get; set; }
            public string Episodes { get; set; }
            public string Status { get; set; }
        }

        private ContextMenuStrip BuildContexMenu()
        {
            ContextMenuStrip cms = new ContextMenuStrip();
            var openButton = new ToolStripMenuItem("Открыть");
            openButton.Click += (s, e) =>
            {
                ShowInTaskbar = true;
                Show();
                WindowState = FormWindowState.Normal;

            };

            var exitButton = new ToolStripMenuItem("Выход");
            exitButton.Click += (s, e) => { Close(); };
            cms.Items.Add(openButton);
            cms.Items.Add(new ToolStripSeparator());
            cms.Items.Add(exitButton);

            return cms;
        }
        public void LoadFile(string pathToFile)
        {
            try
            {
                StreamReader streamReader = new StreamReader(pathToFile);
                string line;
                while ((line = streamReader.ReadLine()) != null)
                {
                    var info = line.Split('|');
                    ongoinRow ongoingRow = new ongoinRow();
                    ongoingRow.link = info[0];
                    ongoingRow.urlTitle.Text = info[1];
                    ongoingRow.countPart.Text = info[2];
                    ongoingRow.status.Text = info[3];
                    StatusChangeColor(ongoingRow);
                    ongoingRow.Size = new Size(Width - 36, rowWidth);
                    tableList.Controls.Add(ongoingRow);


                }
                streamReader.Close();
            }
            catch {
                //Игнор ошибки при первом запуске
            }
        }
        public void SaveToFile(string pathToFile)
        {

            StreamWriter writer = new StreamWriter(pathToFile);

            foreach (ongoinRow row in tableList.Controls)
            {
                string newLine = row.link + "|" + row.urlTitle.Text + "|" + row.countPart.Text + "|" + row.status.Text;
                writer.WriteLine(newLine);
            }
            writer.Close();


        }



        public static class AnimeParser
        {
            private static readonly HttpClient _http = new HttpClient();

            public static async Task<AnimeInfo> ParseAsync(string url)
            {
               
                if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("URL пустой");
                string html = null;
                try
                {
                    html = await _http.GetStringAsync(url);
                }
                catch
                {
                    try
                    {
                        while (html == null)
                        {
                            await Task.Delay(60000);
                            html = await _http.GetStringAsync(url);
                        }
                    }
                    catch
                    {// Пропускаем ошибки
                    }
                }
                var doc = new HtmlAgilityPack.HtmlDocument();
             
                doc.LoadHtml(html);
               
         
                var info = new AnimeInfo();

                // Название — h1
                var h1 = doc.DocumentNode.SelectSingleNode("//h1");
                if (h1 != null) info.Title = HtmlEntity.DeEntitize(h1.InnerText).Trim();

                // Эпизоды — ищем <dt> с текстом 'Эпизоды' и берем следующий dd
                var episodesNode = doc.DocumentNode.SelectSingleNode("//dt[normalize-space(text())='Эпизоды']/following-sibling::dd[1]");
                if (episodesNode != null) info.Episodes = HtmlEntity.DeEntitize(episodesNode.InnerText).Trim();

                // Статус — аналогично ищем 'Статус'
                var statusNode = doc.DocumentNode.SelectSingleNode("//dt[normalize-space(text())='Статус']/following-sibling::dd[1]");
                if (statusNode != null)
                {
                    // может содержать ссылку
                    info.Status = HtmlEntity.DeEntitize(statusNode.InnerText).Trim();
                }

                // fallback: ищем фразы типа "Онгоинг" в тексте
                if (string.IsNullOrEmpty(info.Status))
                {
                    var txt = doc.DocumentNode.InnerText;
                    if (txt.IndexOf("Онгоинг", StringComparison.OrdinalIgnoreCase) >= 0) info.Status = "Онгоинг";
                }

                return info;
            }
        }
        private async void addButton_Click(object sender, EventArgs e)
        {
            AddNewAnime(urlBox.Text.Trim());

        }
        public async void AddNewAnime(string link)
        {
            try
            {

                ongoinRow ongoingRow = new ongoinRow();
                var ongoing_info = await AnimeParser.ParseAsync(link);
                ongoingRow.link = link;
                ongoingRow.urlTitle.Text = ongoing_info.Title;
                ongoingRow.status.Text = ongoing_info.Status;
                ongoingRow.countPart.Text = ongoing_info.Episodes;
                StatusChangeColor(ongoingRow);
                ongoingRow.Size = new Size(Width - 36, rowWidth);
                tableList.Controls.Add(ongoingRow);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления в список: {ex.Message}");


            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                SaveToFile("data.txt");
            }
            catch (Exception ex)
            {


                DialogResult result = MessageBox.Show($"Ошибка сохранения {ex.Message}\r\r\r     Несохраненные изменения будут утеряны! Продолжить?", "Ошибка", buttons: MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }

            }


        }
        public void StatusChangeColor(ongoinRow ongoingRow)
        {
            switch (ongoingRow.status.Text)
            {
                case "Онгоинг":
                    ongoingRow.status.ForeColor = ongoind_color;
                    break;
                case "Вышел":
                    ongoingRow.status.ForeColor = release_color;
                    break;
                case "Анонс":
                    ongoingRow.status.ForeColor = anons_color;
                    break;
            }
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            foreach (ongoinRow row in tableList.Controls)
            {
                
                if (tableList.VerticalScroll.Visible == true)
                {
                    row.Size = new Size(Width - 56, rowWidth);
                }
                else
                {
                    row.Size = new Size(Width - 36, rowWidth);
                }
            }

            if (this.WindowState == FormWindowState.Minimized)
            {
                _timer.Start();
                Hide();
            }

           
           
        }

        private async void researchButton_Click(object sender, EventArgs e)
        {
            reSearch();
        }

        public async Task<string> reSearch()
        {
            researchButton.Enabled = false;
            var wait_label = new Label
            {
                Text = "Подождите идет обновление данных...",
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204))),
                Size = this.ClientSize,
                Location = new Point(0, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(wait_label);
            wait_label.BringToFront();
            wait_label.Refresh();

            string message = null;

            foreach (ongoinRow ongoinRow in tableList.Controls)
            {
                string link = ongoinRow.link;
                var new_info = await AnimeParser.ParseAsync(link);
                if (new_info.Status != ongoinRow.status.Text)
                {
                    ongoinRow.status.Text = new_info.Status;
                    StatusChangeColor(ongoinRow);
                    if (WindowState == FormWindowState.Minimized && Properties.Settings.Default.isMessage == true)
                    {
                        message = "Статус аниме \"" + ongoinRow.urlTitle.Text + "\" на " + ongoinRow.status.Text.ToLower();
                        NewMessage(message);
                    }

                }
                if (!ongoinRow.countPart.Text.Contains(new_info.Episodes))
                {

                    ongoinRow.countPart.Text = new_info.Episodes;

                }


            }
            var parent = wait_label.Parent;
            parent.Controls.Remove(wait_label);
            researchButton.Enabled = true;
            return message;
            
        }

        public void EnableAutorunShortcut(string shortcutName = "AnimeWait")
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var shortcutPath = Path.Combine(startup, shortcutName + ".lnk");
            var exePath = Application.ExecutablePath;

            if (!System.IO.File.Exists(shortcutPath))
            {
                var shell = new WshShell();
                var shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);
                shortcut.TargetPath = exePath;
                shortcut.WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;
                shortcut.WindowStyle = 1;
                shortcut.Description = shortcutName;
                shortcut.Save();
            }
        }

        public void DisableAutorunShortcut(string shortcutName = "AnimeWait")
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var shortcutPath = Path.Combine(startup, shortcutName + ".lnk");
            if (System.IO.File.Exists(shortcutPath)) System.IO.File.Delete(shortcutPath);
        }

        public bool IsAutorunEnabled(string shortcutName = "AnimeWait")
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var shortcutPath = Path.Combine(startup, shortcutName + ".lnk");
            return System.IO.File.Exists(shortcutPath);
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.Show();
        }


    }
}
