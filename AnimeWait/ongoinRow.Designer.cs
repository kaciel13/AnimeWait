namespace AnimeWait
{
    partial class ongoinRow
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
         
        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.rowPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.status = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.countPart = new System.Windows.Forms.Label();
            this.labelEp = new System.Windows.Forms.Label();
            this.deleteButton = new Guna.UI2.WinForms.Guna2Button();
            this.urlTitle = new System.Windows.Forms.LinkLabel();
            this.rowPanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rowPanel
            // 
            this.rowPanel.BackColor = System.Drawing.Color.Transparent;
            this.rowPanel.BorderRadius = 20;
            this.rowPanel.Controls.Add(this.tableLayoutPanel1);
            this.rowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rowPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.rowPanel.Location = new System.Drawing.Point(0, 0);
            this.rowPanel.Name = "rowPanel";
            this.rowPanel.Size = new System.Drawing.Size(926, 120);
            this.rowPanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 139F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tableLayoutPanel1.Controls.Add(this.status, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.countPart, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelEp, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.deleteButton, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.urlTitle, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.tableLayoutPanel1.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(926, 120);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // status
            // 
            this.status.AutoSize = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.status.Location = new System.Drawing.Point(681, 0);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(116, 120);
            this.status.TabIndex = 5;
            this.status.Text = "Ангоинг";
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(576, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 120);
            this.label4.TabIndex = 4;
            this.label4.Text = "Статус:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // countPart
            // 
            this.countPart.AutoSize = true;
            this.countPart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.countPart.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.countPart.Location = new System.Drawing.Point(486, 0);
            this.countPart.Name = "countPart";
            this.countPart.Size = new System.Drawing.Size(84, 120);
            this.countPart.TabIndex = 3;
            this.countPart.Text = "1 /  ?";
            this.countPart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelEp
            // 
            this.labelEp.AutoSize = true;
            this.labelEp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelEp.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelEp.Location = new System.Drawing.Point(347, 0);
            this.labelEp.Name = "labelEp";
            this.labelEp.Size = new System.Drawing.Size(133, 120);
            this.labelEp.TabIndex = 0;
            this.labelEp.Text = "Эпизоды:";
            this.labelEp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // deleteButton
            // 
            this.deleteButton.BorderRadius = 20;
            this.deleteButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.deleteButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.deleteButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.deleteButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.deleteButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.deleteButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.deleteButton.ForeColor = System.Drawing.Color.Bisque;
            this.deleteButton.Image = global::AnimeWait.Properties.Resources.deleteButton;
            this.deleteButton.ImageSize = new System.Drawing.Size(50, 50);
            this.deleteButton.Location = new System.Drawing.Point(820, 20);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(20);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(86, 80);
            this.deleteButton.TabIndex = 6;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // urlTitle
            // 
            this.urlTitle.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.urlTitle.AutoSize = true;
            this.urlTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urlTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.urlTitle.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.urlTitle.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.urlTitle.Location = new System.Drawing.Point(15, 0);
            this.urlTitle.Name = "urlTitle";
            this.urlTitle.Size = new System.Drawing.Size(326, 120);
            this.urlTitle.TabIndex = 7;
            this.urlTitle.TabStop = true;
            this.urlTitle.Text = "Очень длинное наззвание какого-нибудь второсортного аниме";
            this.urlTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.urlTitle.UseMnemonic = false;
            this.urlTitle.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.urlTitle.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.urlTitle_LinkClicked);
            // 
            // ongoinRow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.rowPanel);
            this.Name = "ongoinRow";
            this.Size = new System.Drawing.Size(926, 120);
            this.rowPanel.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel rowPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelEp;
        public System.Windows.Forms.Label status;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label countPart;
        private Guna.UI2.WinForms.Guna2Button deleteButton;
        public System.Windows.Forms.LinkLabel urlTitle;
    }
}
