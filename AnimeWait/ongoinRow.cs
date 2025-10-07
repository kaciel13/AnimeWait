using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HtmlAgilityPack;
namespace AnimeWait
{
    public partial class ongoinRow : UserControl
    {
        public string link = null;
        public ongoinRow()
        {
            
            InitializeComponent();
            
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var parent = button.Parent; // Узнаем родителя кнопки 
            var grParent = parent.Parent; // Узнаюм родителя родителя кнопки, чтобы через него удалить родителя кнопки
            var grgrParent = grParent.Parent;
            grgrParent.Controls.Remove(grParent);
            button.Dispose();
        }

        private void urlTitle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(link);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void deleteButton_Click_1(object sender, EventArgs e)
        {
            var button = (TableLayoutPanel)sender;
            var parent = button.Parent; // Узнаем родителя кнопки 
            var grParent = parent.Parent; // Узнаюм родителя родителя кнопки, чтобы через него удалить родителя кнопки
            var grgrParent = grParent.Parent;
            grgrParent.Controls.Remove(grParent);
            button.Dispose();
        }
    }
}
