namespace ClickerGame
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
            this.components = new System.ComponentModel.Container();
            this.labelScore = new System.Windows.Forms.Label();
            this.buttonClick = new System.Windows.Forms.Button();
            this.listBoxUpgrades = new System.Windows.Forms.ListBox();
            this.labelTime = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.buttonBuy = new System.Windows.Forms.Button();
            this.buttonPay = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelScore.Location = new System.Drawing.Point(12, 53);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(96, 33);
            this.labelScore.TabIndex = 0;
            this.labelScore.Text = "label1";
            // 
            // buttonClick
            // 
            this.buttonClick.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonClick.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonClick.Image = global::ClickerGame.Properties.Resources.christmas_furret;
            this.buttonClick.Location = new System.Drawing.Point(49, 249);
            this.buttonClick.Name = "buttonClick";
            this.buttonClick.Size = new System.Drawing.Size(495, 194);
            this.buttonClick.TabIndex = 1;
            this.buttonClick.Text = "КЛИК";
            this.buttonClick.UseVisualStyleBackColor = false;
            // 
            // listBoxUpgrades
            // 
            this.listBoxUpgrades.FormattingEnabled = true;
            this.listBoxUpgrades.ItemHeight = 16;
            this.listBoxUpgrades.Location = new System.Drawing.Point(453, 9);
            this.listBoxUpgrades.Name = "listBoxUpgrades";
            this.listBoxUpgrades.Size = new System.Drawing.Size(317, 180);
            this.listBoxUpgrades.TabIndex = 2;
            // 
            // labelTime
            // 
            this.labelTime.AutoSize = true;
            this.labelTime.Location = new System.Drawing.Point(685, 528);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(0, 16);
            this.labelTime.TabIndex = 5;
            // 
            // buttonBuy
            // 
            this.buttonBuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonBuy.Location = new System.Drawing.Point(609, 195);
            this.buttonBuy.Name = "buttonBuy";
            this.buttonBuy.Size = new System.Drawing.Size(161, 76);
            this.buttonBuy.TabIndex = 6;
            this.buttonBuy.Text = "Купить";
            this.buttonBuy.UseVisualStyleBackColor = true;
            // 
            // buttonPay
            // 
            this.buttonPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonPay.Location = new System.Drawing.Point(609, 320);
            this.buttonPay.Name = "buttonPay";
            this.buttonPay.Size = new System.Drawing.Size(161, 76);
            this.buttonPay.TabIndex = 7;
            this.buttonPay.Text = "Купить";
            this.buttonPay.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.buttonPay);
            this.Controls.Add(this.buttonBuy);
            this.Controls.Add(this.labelTime);
            this.Controls.Add(this.listBoxUpgrades);
            this.Controls.Add(this.buttonClick);
            this.Controls.Add(this.labelScore);
            this.Name = "Form1";
            this.Text = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Button buttonClick;
        private System.Windows.Forms.ListBox listBoxUpgrades;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button buttonBuy;
        private System.Windows.Forms.Button buttonPay;
    }
}

