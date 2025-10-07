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
            this.status = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.urlTitle = new System.Windows.Forms.LinkLabel();
            this.countPart = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.deleteButton = new System.Windows.Forms.TableLayoutPanel();
            this.deleteImage = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.deleteButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // status
            // 
            this.status.AutoSize = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.status.ForeColor = System.Drawing.Color.White;
            this.status.Location = new System.Drawing.Point(912, 0);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(134, 74);
            this.status.TabIndex = 2;
            this.status.Text = "Онгоинг";
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelStatus.ForeColor = System.Drawing.Color.White;
            this.labelStatus.Location = new System.Drawing.Point(815, 0);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(91, 74);
            this.labelStatus.TabIndex = 1;
            this.labelStatus.Text = "Статус:";
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // urlTitle
            // 
            this.urlTitle.ActiveLinkColor = System.Drawing.Color.White;
            this.urlTitle.AutoSize = true;
            this.urlTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urlTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.urlTitle.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.urlTitle.LinkColor = System.Drawing.Color.White;
            this.urlTitle.Location = new System.Drawing.Point(3, 0);
            this.urlTitle.Name = "urlTitle";
            this.urlTitle.Size = new System.Drawing.Size(400, 74);
            this.urlTitle.TabIndex = 0;
            this.urlTitle.TabStop = true;
            this.urlTitle.Text = "urlTitle";
            this.urlTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.urlTitle.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.urlTitle_LinkClicked);
            // 
            // countPart
            // 
            this.countPart.AutoSize = true;
            this.countPart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.countPart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.countPart.ForeColor = System.Drawing.Color.White;
            this.countPart.Location = new System.Drawing.Point(409, 0);
            this.countPart.Name = "countPart";
            this.countPart.Size = new System.Drawing.Size(400, 74);
            this.countPart.TabIndex = 4;
            this.countPart.Text = "1 / ?";
            this.countPart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 97F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            this.tableLayoutPanel1.Controls.Add(this.countPart, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.urlTitle, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelStatus, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.status, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.deleteButton, 4, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1120, 74);
            this.tableLayoutPanel1.TabIndex = 3;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deleteButton.ColumnCount = 1;
            this.deleteButton.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.deleteButton.Controls.Add(this.deleteImage, 0, 0);
            this.deleteButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteButton.Location = new System.Drawing.Point(1049, 0);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(0);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.RowCount = 1;
            this.deleteButton.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.deleteButton.Size = new System.Drawing.Size(71, 74);
            this.deleteButton.TabIndex = 5;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click_1);
            // 
            // deleteImage
            // 
            this.deleteImage.BackgroundImage = global::AnimeWait.Properties.Resources.delete;
            this.deleteImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.deleteImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteImage.Enabled = false;
            this.deleteImage.Location = new System.Drawing.Point(12, 12);
            this.deleteImage.Margin = new System.Windows.Forms.Padding(12);
            this.deleteImage.Name = "deleteImage";
            this.deleteImage.Size = new System.Drawing.Size(47, 50);
            this.deleteImage.TabIndex = 0;
            // 
            // ongoinRow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ongoinRow";
            this.Size = new System.Drawing.Size(1120, 74);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.deleteButton.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.Label status;
        public System.Windows.Forms.Label labelStatus;
        public System.Windows.Forms.LinkLabel urlTitle;
        public System.Windows.Forms.Label countPart;
        public System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel deleteButton;
        private System.Windows.Forms.Panel deleteImage;
    }
}
