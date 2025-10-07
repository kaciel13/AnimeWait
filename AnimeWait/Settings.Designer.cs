namespace AnimeWait
{
    partial class Settings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.autoRunCheck = new System.Windows.Forms.CheckBox();
            this.mgCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // autoRunCheck
            // 
            this.autoRunCheck.AutoSize = true;
            this.autoRunCheck.Location = new System.Drawing.Point(26, 29);
            this.autoRunCheck.Name = "autoRunCheck";
            this.autoRunCheck.Size = new System.Drawing.Size(151, 20);
            this.autoRunCheck.TabIndex = 0;
            this.autoRunCheck.Text = "Запуск с системой";
            this.autoRunCheck.UseVisualStyleBackColor = true;
            this.autoRunCheck.CheckedChanged += new System.EventHandler(this.autoRunCheck_CheckedChanged);
            // 
            // mgCheckBox
            // 
            this.mgCheckBox.AutoSize = true;
            this.mgCheckBox.Location = new System.Drawing.Point(26, 55);
            this.mgCheckBox.Name = "mgCheckBox";
            this.mgCheckBox.Size = new System.Drawing.Size(118, 20);
            this.mgCheckBox.TabIndex = 1;
            this.mgCheckBox.Text = "Уведомления";
            this.mgCheckBox.UseVisualStyleBackColor = true;
            this.mgCheckBox.CheckedChanged += new System.EventHandler(this.mgCheckBox_CheckedChanged);
            // 
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(321, 96);
            this.Controls.Add(this.mgCheckBox);
            this.Controls.Add(this.autoRunCheck);
            this.Name = "Settings";
            this.Text = "Settings";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox autoRunCheck;
        public System.Windows.Forms.CheckBox mgCheckBox;
    }
}