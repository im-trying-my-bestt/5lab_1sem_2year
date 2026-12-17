namespace _5lab_1sem_2year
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
            this.buttonCircle = new System.Windows.Forms.Button();
            this.buttonRhomb = new System.Windows.Forms.Button();
            this.buttonSquare = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonCircle
            // 
            this.buttonCircle.Location = new System.Drawing.Point(31, 26);
            this.buttonCircle.Name = "buttonCircle";
            this.buttonCircle.Size = new System.Drawing.Size(120, 55);
            this.buttonCircle.TabIndex = 0;
            this.buttonCircle.Text = "Circle";
            this.buttonCircle.UseVisualStyleBackColor = true;
            this.buttonCircle.Click += new System.EventHandler(this.buttonCircle_Click);
            // 
            // buttonRhomb
            // 
            this.buttonRhomb.Location = new System.Drawing.Point(166, 26);
            this.buttonRhomb.Name = "buttonRhomb";
            this.buttonRhomb.Size = new System.Drawing.Size(120, 55);
            this.buttonRhomb.TabIndex = 1;
            this.buttonRhomb.Text = "Rhomb";
            this.buttonRhomb.UseVisualStyleBackColor = true;
            this.buttonRhomb.Click += new System.EventHandler(this.buttonRhomb_Click);
            // 
            // buttonSquare
            // 
            this.buttonSquare.Location = new System.Drawing.Point(301, 26);
            this.buttonSquare.Name = "buttonSquare";
            this.buttonSquare.Size = new System.Drawing.Size(120, 55);
            this.buttonSquare.TabIndex = 2;
            this.buttonSquare.Text = "Square";
            this.buttonSquare.UseVisualStyleBackColor = true;
            this.buttonSquare.Click += new System.EventHandler(this.buttonSquare_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.buttonSquare);
            this.Controls.Add(this.buttonRhomb);
            this.Controls.Add(this.buttonCircle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonCircle;
        private System.Windows.Forms.Button buttonRhomb;
        private System.Windows.Forms.Button buttonSquare;
    }
}

