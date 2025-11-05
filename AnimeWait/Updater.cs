using Newtonsoft.Json;
using System.Net;
using System.Reflection;
using System.Windows.Forms;
using System.Diagnostics;

namespace AnimeWait
{
    /// <summary>
    /// Класс для осуществления обновлений программы
    /// </summary>
    partial class Updater
    {
        string curver = Assembly.GetExecutingAssembly().GetName().Version.ToString();
        


        public void CheckAndUpdate()
        {
            using (WebClient wc = new WebClient()) 
            {
                if (OK())
                {
                 
                    wc.Headers.Add(HttpRequestHeader.UserAgent, "MyApp/1.0");
                    var json = wc.DownloadString("https://api.github.com/repos/kaciel13/AnimeWait/releases/latest");
                    var release = JsonConvert.DeserializeObject<Release>(json);
                    if (release.tag_name != curver)
                    {
                        if(MessageBox.Show("Вышло новое обновление. Обновить?","", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            wc.DownloadFile($"https://github.com/kaciel13/AnimeWait/releases/download/{release.tag_name}/AnimeWait.exe","app.exe");

                            Cmd(@"/c taskkill /f /im AnimeWait.exe && timeout /t 1 && del AnimeWait.exe && ren app.exe AnimeWait.exe && AnimeWait.exe");
                        }
                        
                    }
                    else
                    {
                        MessageBox.Show("У вас последняя версия");
                    }
                }
                else
                {
                    MessageBox.Show("Нет доступа к github.com");
                }
            }
        }

        private class Release
        {
            public string tag_name { get; set; }
        }


        public static bool OK()
        {
            try
            {
                Dns.GetHostEntry("github.com");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void Cmd(string comand)
        {


            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "cmd";
            psi.Arguments = comand;
            psi.UseShellExecute = false;       // обязательно false для перенаправления и скрытия окна
            psi.CreateNoWindow = true;           // не показывать консольное окно

            Process.Start(psi);

        }
    }
}
