namespace _7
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
            this.lifePanel = new System.Windows.Forms.Panel();
            this.graphPanel = new System.Windows.Forms.Panel();
            this.lblLifeTitle = new System.Windows.Forms.Label();
            this.lblGraphTitle = new System.Windows.Forms.Label();
            this.gbLifeControl = new System.Windows.Forms.GroupBox();
            this.btnRandom = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnStep = new System.Windows.Forms.Button();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.gbGraphControl = new System.Windows.Forms.GroupBox();
            this.lblAValue = new System.Windows.Forms.Label();
            this.tbC = new System.Windows.Forms.TrackBar();
            this.lblC = new System.Windows.Forms.Label();
            this.tbA = new System.Windows.Forms.TrackBar();
            this.lblA = new System.Windows.Forms.Label();
            this.lblCValue = new System.Windows.Forms.Label();
            this.btnGraphInfo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbLifeControl.SuspendLayout();
            this.gbGraphControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbA)).BeginInit();
            this.SuspendLayout();
            // 
            // lifePanel
            // 
            this.lifePanel.BackColor = System.Drawing.Color.Black;
            this.lifePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lifePanel.Location = new System.Drawing.Point(10, 30);
            this.lifePanel.Name = "lifePanel";
            this.lifePanel.Size = new System.Drawing.Size(510, 510);
            this.lifePanel.TabIndex = 0;
            this.lifePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.LifePanel_Paint);
            // 
            // graphPanel
            // 
            this.graphPanel.BackColor = System.Drawing.Color.Black;
            this.graphPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.graphPanel.Location = new System.Drawing.Point(535, 30);
            this.graphPanel.Name = "graphPanel";
            this.graphPanel.Size = new System.Drawing.Size(650, 510);
            this.graphPanel.TabIndex = 1;
            this.graphPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GraphPanel_Paint);
            // 
            // lblLifeTitle
            // 
            this.lblLifeTitle.AutoSize = true;
            this.lblLifeTitle.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblLifeTitle.ForeColor = System.Drawing.Color.Lime;
            this.lblLifeTitle.Location = new System.Drawing.Point(10, 10);
            this.lblLifeTitle.Name = "lblLifeTitle";
            this.lblLifeTitle.Size = new System.Drawing.Size(385, 16);
            this.lblLifeTitle.TabIndex = 2;
            this.lblLifeTitle.Text = "Задание 1: Клеточный автомат Конвея (Игра \'Жизнь\')";
            // 
            // lblGraphTitle
            // 
            this.lblGraphTitle.AutoSize = true;
            this.lblGraphTitle.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblGraphTitle.ForeColor = System.Drawing.Color.Cyan;
            this.lblGraphTitle.Location = new System.Drawing.Point(530, 10);
            this.lblGraphTitle.Name = "lblGraphTitle";
            this.lblGraphTitle.Size = new System.Drawing.Size(376, 16);
            this.lblGraphTitle.TabIndex = 3;
            this.lblGraphTitle.Text = "Задание 2: 3D график поверхности (x² - y²)/a - z/c = 0";
            // 
            // gbLifeControl
            // 
            this.gbLifeControl.Controls.Add(this.label1);
            this.gbLifeControl.Controls.Add(this.btnRandom);
            this.gbLifeControl.Controls.Add(this.btnClear);
            this.gbLifeControl.Controls.Add(this.btnStep);
            this.gbLifeControl.Controls.Add(this.btnStartStop);
            this.gbLifeControl.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.gbLifeControl.ForeColor = System.Drawing.Color.Lime;
            this.gbLifeControl.Location = new System.Drawing.Point(10, 550);
            this.gbLifeControl.Name = "gbLifeControl";
            this.gbLifeControl.Size = new System.Drawing.Size(510, 142);
            this.gbLifeControl.TabIndex = 0;
            this.gbLifeControl.TabStop = false;
            this.gbLifeControl.Text = "Управление клеточным автоматом";
            // 
            // btnRandom
            // 
            this.btnRandom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRandom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandom.ForeColor = System.Drawing.Color.White;
            this.btnRandom.Location = new System.Drawing.Point(350, 20);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(100, 30);
            this.btnRandom.TabIndex = 3;
            this.btnRandom.Text = "🎲 Случайно";
            this.btnRandom.UseVisualStyleBackColor = false;
            this.btnRandom.Click += new System.EventHandler(this.BtnRandom_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(240, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "🗑 Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // btnStep
            // 
            this.btnStep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnStep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStep.ForeColor = System.Drawing.Color.White;
            this.btnStep.Location = new System.Drawing.Point(130, 20);
            this.btnStep.Name = "btnStep";
            this.btnStep.Size = new System.Drawing.Size(100, 30);
            this.btnStep.TabIndex = 1;
            this.btnStep.Text = "⏭ Шаг";
            this.btnStep.UseVisualStyleBackColor = false;
            this.btnStep.Click += new System.EventHandler(this.BtnStep_Click);
            // 
            // btnStartStop
            // 
            this.btnStartStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnStartStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartStop.ForeColor = System.Drawing.Color.White;
            this.btnStartStop.Location = new System.Drawing.Point(20, 20);
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(100, 30);
            this.btnStartStop.TabIndex = 0;
            this.btnStartStop.Text = "▶ Старт/Стоп";
            this.btnStartStop.UseVisualStyleBackColor = false;
            this.btnStartStop.Click += new System.EventHandler(this.BtnStartStop_Click);
            // 
            // gbGraphControl
            // 
            this.gbGraphControl.Controls.Add(this.label2);
            this.gbGraphControl.Controls.Add(this.btnGraphInfo);
            this.gbGraphControl.Controls.Add(this.lblCValue);
            this.gbGraphControl.Controls.Add(this.lblAValue);
            this.gbGraphControl.Controls.Add(this.tbC);
            this.gbGraphControl.Controls.Add(this.lblC);
            this.gbGraphControl.Controls.Add(this.tbA);
            this.gbGraphControl.Controls.Add(this.lblA);
            this.gbGraphControl.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.gbGraphControl.ForeColor = System.Drawing.Color.Cyan;
            this.gbGraphControl.Location = new System.Drawing.Point(530, 550);
            this.gbGraphControl.Name = "gbGraphControl";
            this.gbGraphControl.Size = new System.Drawing.Size(650, 142);
            this.gbGraphControl.TabIndex = 4;
            this.gbGraphControl.TabStop = false;
            this.gbGraphControl.Text = "Управление 3D графиком";
            // 
            // lblAValue
            // 
            this.lblAValue.AutoSize = true;
            this.lblAValue.ForeColor = System.Drawing.Color.Yellow;
            this.lblAValue.Location = new System.Drawing.Point(310, 25);
            this.lblAValue.Name = "lblAValue";
            this.lblAValue.Size = new System.Drawing.Size(24, 15);
            this.lblAValue.TabIndex = 4;
            this.lblAValue.Text = "2.0";
            // 
            // tbC
            // 
            this.tbC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.tbC.Location = new System.Drawing.Point(100, 65);
            this.tbC.Maximum = 20;
            this.tbC.Minimum = 1;
            this.tbC.Name = "tbC";
            this.tbC.Size = new System.Drawing.Size(200, 45);
            this.tbC.TabIndex = 3;
            this.tbC.Value = 1;
            this.tbC.Scroll += new System.EventHandler(this.TbC_Scroll);
            // 
            // lblC
            // 
            this.lblC.AutoSize = true;
            this.lblC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblC.ForeColor = System.Drawing.Color.White;
            this.lblC.Location = new System.Drawing.Point(20, 70);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(77, 15);
            this.lblC.TabIndex = 2;
            this.lblC.Text = "Параметр c:";
            // 
            // tbA
            // 
            this.tbA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.tbA.Location = new System.Drawing.Point(100, 20);
            this.tbA.Maximum = 20;
            this.tbA.Minimum = 1;
            this.tbA.Name = "tbA";
            this.tbA.Size = new System.Drawing.Size(200, 45);
            this.tbA.TabIndex = 1;
            this.tbA.Value = 2;
            this.tbA.Scroll += new System.EventHandler(this.TbA_Scroll);
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblA.ForeColor = System.Drawing.Color.White;
            this.lblA.Location = new System.Drawing.Point(20, 25);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(78, 15);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "Параметр a:";
            // 
            // lblCValue
            // 
            this.lblCValue.AutoSize = true;
            this.lblCValue.ForeColor = System.Drawing.Color.Yellow;
            this.lblCValue.Location = new System.Drawing.Point(310, 70);
            this.lblCValue.Name = "lblCValue";
            this.lblCValue.Size = new System.Drawing.Size(24, 15);
            this.lblCValue.TabIndex = 5;
            this.lblCValue.Text = "1.0";
            // 
            // btnGraphInfo
            // 
            this.btnGraphInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnGraphInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGraphInfo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnGraphInfo.ForeColor = System.Drawing.Color.White;
            this.btnGraphInfo.Location = new System.Drawing.Point(370, 30);
            this.btnGraphInfo.Name = "btnGraphInfo";
            this.btnGraphInfo.Size = new System.Drawing.Size(250, 30);
            this.btnGraphInfo.TabIndex = 6;
            this.btnGraphInfo.Text = "📊 Информация о поверхности";
            this.btnGraphInfo.UseVisualStyleBackColor = false;
            this.btnGraphInfo.Click += new System.EventHandler(this.BtnGraphInfo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(298, 70);
            this.label1.TabIndex = 4;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(334, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(310, 28);
            this.label2.TabIndex = 7;
            this.label2.Text = "Уравнение: (x² - y²)/a - z/c = 0  ⇒  z = c·(x² - y²)/a\r\nЭто гиперболический параб" +
    "олоид (седловая поверхность)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(1194, 706);
            this.Controls.Add(this.gbGraphControl);
            this.Controls.Add(this.gbLifeControl);
            this.Controls.Add(this.lblGraphTitle);
            this.Controls.Add(this.lblLifeTitle);
            this.Controls.Add(this.graphPanel);
            this.Controls.Add(this.lifePanel);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Form1";
            this.gbLifeControl.ResumeLayout(false);
            this.gbLifeControl.PerformLayout();
            this.gbGraphControl.ResumeLayout(false);
            this.gbGraphControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel lifePanel;
        private System.Windows.Forms.Panel graphPanel;
        private System.Windows.Forms.GroupBox gbLifeControl;
        private System.Windows.Forms.Label lblLifeTitle;
        private System.Windows.Forms.Label lblGraphTitle;
        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnStep;
        private System.Windows.Forms.Button btnStartStop;
        private System.Windows.Forms.GroupBox gbGraphControl;
        private System.Windows.Forms.TrackBar tbA;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblAValue;
        private System.Windows.Forms.TrackBar tbC;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblCValue;
        private System.Windows.Forms.Button btnGraphInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

