using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace AnimeWait
{
    public partial class Settings : Form
    {
        private const string AutorunName = "AnimeWait";

        public Settings()
        {
            InitializeComponent();
            this.Load += Settings_Load;
            mgCheckBox.Checked = Properties.Settings.Default.isMessage;


        }

        private void Settings_Load(object sender, EventArgs e)
        {
            // установить состояние чекбокса по текущему состоянию автозапуска
            autoRunCheck.Checked = IsAutorunEnabled(AutorunName);
        }

        private void autoRunCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (autoRunCheck.Checked)
                EnableAutorunShortcut(AutorunName);
            else
                DisableAutorunShortcut(AutorunName);
        }

        // либо ваши методы тут, либо вызывайте их из другого класса
        public void EnableAutorunShortcut(string shortcutName = AutorunName)
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var shortcutPath = Path.Combine(startup, shortcutName + ".lnk");
            var exePath = Application.ExecutablePath;

            if (!System.IO.File.Exists(shortcutPath))
            {
                var shell = new IWshRuntimeLibrary.WshShell();
                var shortcut = (IWshRuntimeLibrary.IWshShortcut)shell.CreateShortcut(shortcutPath);
                shortcut.TargetPath = exePath;
                shortcut.WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;
                shortcut.WindowStyle = 1;
                shortcut.Description = shortcutName;
           
                shortcut.Save();
            }
        }

        public void DisableAutorunShortcut(string shortcutName = AutorunName)
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var shortcutPath = Path.Combine(startup, shortcutName + ".lnk");
            if (System.IO.File.Exists(shortcutPath)) System.IO.File.Delete(shortcutPath);
        }

        public bool IsAutorunEnabled(string shortcutName = AutorunName)
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var shortcutPath = Path.Combine(startup, shortcutName + ".lnk");
            return System.IO.File.Exists(shortcutPath);
        }

        private void mgCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.isMessage = mgCheckBox.Checked;

            Properties.Settings.Default.Save();
        }
    }
}
