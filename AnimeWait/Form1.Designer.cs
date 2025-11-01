namespace AnimeWait
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            this.tableList = new System.Windows.Forms.FlowLayoutPanel();
            this.urlBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.buttonSettings = new Guna.UI2.WinForms.Guna2Button();
            this.researchButton = new Guna.UI2.WinForms.Guna2Button();
            this.addButton = new Guna.UI2.WinForms.Guna2Button();
            this.gridTable = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gridTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableList
            // 

            //
            // gridTable
            // 
            this.gridTable.ColumnCount = 4;
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 83.50516F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.49484F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 137F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 137F));
            this.gridTable.Controls.Add(this.researchButton, 2, 0);
            this.gridTable.Controls.Add(this.addButton, 1, 0);
            this.gridTable.Controls.Add(this.panel1, 0, 0);
            this.gridTable.Controls.Add(this.buttonSettings, 3, 0);
            this.gridTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridTable.Location = new System.Drawing.Point(0, 0);
            this.gridTable.Name = "gridTable";
            this.gridTable.RowCount = 1;
            this.gridTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.274648F));
            this.gridTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.72535F));
            this.gridTable.Size = new System.Drawing.Size(1132, 66);
            this.gridTable.TabIndex = 0;
            // 
            // urlBox
            // 
            this.urlBox.Animated = true;
            this.urlBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.urlBox.BorderRadius = 20;
            this.urlBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.urlBox.DefaultText = "";
            this.urlBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.urlBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.urlBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.urlBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.urlBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urlBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.urlBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.urlBox.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.urlBox.ForeColor = System.Drawing.Color.Black;
            this.urlBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.urlBox.Location = new System.Drawing.Point(102, 26);
            this.urlBox.Margin = new System.Windows.Forms.Padding(4, 18, 4, 18);
            this.urlBox.Name = "urlBox";
            this.urlBox.PlaceholderText = "";
            this.urlBox.SelectedText = "";
            this.urlBox.Size = new System.Drawing.Size(730, 46);
            this.urlBox.TabIndex = 12;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::AnimeWait.Properties.Resources.Logo;
            this.pictureBox1.Location = new System.Drawing.Point(11, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(84, 76);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // buttonSettings
            // 
            this.buttonSettings.Animated = true;
            this.buttonSettings.BackColor = System.Drawing.Color.Transparent;
            this.buttonSettings.BorderRadius = 20;
            this.buttonSettings.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.buttonSettings.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.buttonSettings.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.buttonSettings.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.buttonSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.buttonSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonSettings.ForeColor = System.Drawing.Color.White;
            this.buttonSettings.Image = global::AnimeWait.Properties.Resources.settingButton;
            this.buttonSettings.ImageSize = new System.Drawing.Size(38, 38);
            this.buttonSettings.Location = new System.Drawing.Point(1032, 12);
            this.buttonSettings.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(88, 74);
            this.buttonSettings.TabIndex = 7;
            this.buttonSettings.Click += new System.EventHandler(this.buttonSettings_Click);
            // 
            // researchButton
            // 
            this.researchButton.Animated = true;
            this.researchButton.BackColor = System.Drawing.Color.Transparent;
            this.researchButton.BorderRadius = 20;
            this.researchButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.researchButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.researchButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.researchButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.researchButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.researchButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.researchButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.researchButton.ForeColor = System.Drawing.Color.White;
            this.researchButton.Image = global::AnimeWait.Properties.Resources.updateButton;
            this.researchButton.ImageSize = new System.Drawing.Size(38, 38);
            this.researchButton.Location = new System.Drawing.Point(936, 12);
            this.researchButton.Margin = new System.Windows.Forms.Padding(4);
            this.researchButton.Name = "researchButton";
            this.researchButton.Size = new System.Drawing.Size(88, 74);
            this.researchButton.TabIndex = 8;
            this.researchButton.Click += new System.EventHandler(this.researchButton_Click);
            // 
            // addButton
            // 
            this.addButton.Animated = true;
            this.addButton.BackColor = System.Drawing.Color.Transparent;
            this.addButton.BorderRadius = 20;
            this.addButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.addButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.addButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.addButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.addButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.addButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.Image = global::AnimeWait.Properties.Resources.addButton;
            this.addButton.ImageSize = new System.Drawing.Size(38, 38);
            this.addButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.addButton.Location = new System.Drawing.Point(840, 12);
            this.addButton.Margin = new System.Windows.Forms.Padding(4);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(88, 74);
            this.addButton.TabIndex = 9;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // gridTable
            // 
            this.gridTable.AutoSize = true;
            this.gridTable.ColumnCount = 5;
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.gridTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.gridTable.Controls.Add(this.addButton, 2, 0);
            this.gridTable.Controls.Add(this.researchButton, 3, 0);
            this.gridTable.Controls.Add(this.buttonSettings, 4, 0);
            this.gridTable.Controls.Add(this.pictureBox1, 0, 0);
            this.gridTable.Controls.Add(this.urlBox, 1, 0);
            this.gridTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridTable.Location = new System.Drawing.Point(0, 0);
            this.gridTable.Name = "gridTable";
            this.gridTable.Padding = new System.Windows.Forms.Padding(8);
            this.gridTable.RowCount = 1;
            this.gridTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridTable.Size = new System.Drawing.Size(1132, 98);
            this.gridTable.TabIndex = 0;

            this.tableList.AutoScroll = true;
            this.tableList.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.tableList.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tableList.CausesValidation = false;
            this.tableList.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.tableList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.tableList.Location = new System.Drawing.Point(0, 66);
            this.tableList.Name = "tableList";
            this.tableList.Size = new System.Drawing.Size(1132, 502);
            this.tableList.TabIndex = 1;
            this.tableList.WrapContents = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.ClientSize = new System.Drawing.Size(1132, 568);
            this.Controls.Add(this.tableList);
            this.Controls.Add(this.gridTable);
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "AnimeWait";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gridTable.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel tableList;
        private Guna.UI2.WinForms.Guna2TextBox urlBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button buttonSettings;
        private Guna.UI2.WinForms.Guna2Button researchButton;
        private Guna.UI2.WinForms.Guna2Button addButton;
        private System.Windows.Forms.TableLayoutPanel gridTable;
    }
}

