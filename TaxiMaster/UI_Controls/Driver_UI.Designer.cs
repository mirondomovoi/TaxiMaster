namespace TaxiMaster.UI_Controls
{
    partial class Driver_UI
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
            this.label_FIO = new System.Windows.Forms.Label();
            this.label_DOB = new System.Windows.Forms.Label();
            this.label_VUaD = new System.Windows.Forms.Label();
            this.label_Adress = new System.Windows.Forms.Label();
            this.label_Tel = new System.Windows.Forms.Label();
            this.label_email = new System.Windows.Forms.Label();
            this.label_percent = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_FIO
            // 
            this.label_FIO.AutoSize = true;
            this.label_FIO.Font = new System.Drawing.Font("Sitka Text", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_FIO.Location = new System.Drawing.Point(21, 22);
            this.label_FIO.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_FIO.Name = "label_FIO";
            this.label_FIO.Size = new System.Drawing.Size(44, 21);
            this.label_FIO.TabIndex = 0;
            this.label_FIO.Text = "ФИО";
            // 
            // label_DOB
            // 
            this.label_DOB.AutoSize = true;
            this.label_DOB.Font = new System.Drawing.Font("Sitka Text", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_DOB.Location = new System.Drawing.Point(21, 52);
            this.label_DOB.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_DOB.Name = "label_DOB";
            this.label_DOB.Size = new System.Drawing.Size(124, 21);
            this.label_DOB.TabIndex = 1;
            this.label_DOB.Text = "Дата рождения";
            this.label_DOB.Click += new System.EventHandler(this.label2_Click);
            // 
            // label_VUaD
            // 
            this.label_VUaD.AutoSize = true;
            this.label_VUaD.Font = new System.Drawing.Font("Sitka Text", 11F);
            this.label_VUaD.Location = new System.Drawing.Point(21, 82);
            this.label_VUaD.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_VUaD.Name = "label_VUaD";
            this.label_VUaD.Size = new System.Drawing.Size(381, 21);
            this.label_VUaD.TabIndex = 2;
            this.label_VUaD.Text = "Номер вод. удостоверения / дата истечения срока";
            // 
            // label_Adress
            // 
            this.label_Adress.AutoSize = true;
            this.label_Adress.Font = new System.Drawing.Font("Sitka Text", 11F);
            this.label_Adress.Location = new System.Drawing.Point(21, 113);
            this.label_Adress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Adress.Name = "label_Adress";
            this.label_Adress.Size = new System.Drawing.Size(53, 21);
            this.label_Adress.TabIndex = 3;
            this.label_Adress.Text = "Адрес";
            // 
            // label_Tel
            // 
            this.label_Tel.AutoSize = true;
            this.label_Tel.Font = new System.Drawing.Font("Sitka Text", 11F);
            this.label_Tel.Location = new System.Drawing.Point(21, 143);
            this.label_Tel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Tel.Name = "label_Tel";
            this.label_Tel.Size = new System.Drawing.Size(132, 21);
            this.label_Tel.TabIndex = 4;
            this.label_Tel.Text = "Номер телефона";
            // 
            // label_email
            // 
            this.label_email.AutoSize = true;
            this.label_email.Font = new System.Drawing.Font("Sitka Text", 11F);
            this.label_email.Location = new System.Drawing.Point(21, 177);
            this.label_email.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_email.Name = "label_email";
            this.label_email.Size = new System.Drawing.Size(154, 21);
            this.label_email.TabIndex = 5;
            this.label_email.Text = "Электронная почта";
            // 
            // label_percent
            // 
            this.label_percent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_percent.AutoSize = true;
            this.label_percent.Font = new System.Drawing.Font("Sitka Text", 11F);
            this.label_percent.Location = new System.Drawing.Point(836, 22);
            this.label_percent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_percent.Name = "label_percent";
            this.label_percent.Size = new System.Drawing.Size(34, 21);
            this.label_percent.TabIndex = 6;
            this.label_percent.Text = "2%";
            this.label_percent.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label_percent.Click += new System.EventHandler(this.label1_Click);
            // 
            // Driver_UI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.label_percent);
            this.Controls.Add(this.label_email);
            this.Controls.Add(this.label_Tel);
            this.Controls.Add(this.label_Adress);
            this.Controls.Add(this.label_VUaD);
            this.Controls.Add(this.label_DOB);
            this.Controls.Add(this.label_FIO);
            this.Font = new System.Drawing.Font("Sitka Text", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Driver_UI";
            this.Size = new System.Drawing.Size(904, 224);
            this.Load += new System.EventHandler(this.Driver_UI_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_FIO;
        private System.Windows.Forms.Label label_DOB;
        private System.Windows.Forms.Label label_VUaD;
        private System.Windows.Forms.Label label_Adress;
        private System.Windows.Forms.Label label_Tel;
        private System.Windows.Forms.Label label_email;
        private System.Windows.Forms.Label label_percent;
    }
}
