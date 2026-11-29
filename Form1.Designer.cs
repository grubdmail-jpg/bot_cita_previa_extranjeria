namespace CITA_PREVIA_EXTRANJERÍA
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            button1 = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(35, 30);
            button1.Name = "button1";
            button1.Size = new Size(250, 40);
            button1.TabIndex = 0;
            button1.Text = "Открыть окно автоматизации";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 279);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(944, 295);
            textBox1.TabIndex = 4;
            // 
            // button2
            // 
            button2.Location = new Point(35, 85);
            button2.Name = "button2";
            button2.Size = new Size(250, 40);
            button2.TabIndex = 1;
            button2.Text = "Выбрать Madrid";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(305, 85);
            button3.Name = "button3";
            button3.Size = new Size(250, 40);
            button3.TabIndex = 2;
            button3.Text = "Continuar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(35, 140);
            button4.Name = "button4";
            button4.Size = new Size(250, 40);
            button4.TabIndex = 3;
            button4.Text = "Выбрать Toma de huellas";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(305, 140);
            button5.Name = "button5";
            button5.Size = new Size(250, 40);
            button5.TabIndex = 5;
            button5.Text = "Continuar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(575, 140);
            button6.Name = "button6";
            button6.Size = new Size(300, 40);
            button6.TabIndex = 6;
            button6.Text = "Presentación con Cl@ve";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(575, 195);
            button7.Name = "button7";
            button7.Size = new Size(300, 40);
            button7.TabIndex = 7;
            button7.Text = "Проверить результат";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(991, 586);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(textBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Cita previa de Extranjería";
            ResumeLayout(false);
            PerformLayout();
        }

        private Button button1;
        private TextBox textBox1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
    }
}
