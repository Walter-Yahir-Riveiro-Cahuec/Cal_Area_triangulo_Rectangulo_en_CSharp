namespace Cál_Área_Triángulo_Rectángulo_en_C_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lb_base = new Label();
            lb_altura = new Label();
            lb_res = new Label();
            txt_base = new TextBox();
            txt_altura = new TextBox();
            btn_cal = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // lb_base
            // 
            lb_base.AutoSize = true;
            lb_base.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_base.Location = new Point(85, 81);
            lb_base.Name = "lb_base";
            lb_base.Size = new Size(365, 31);
            lb_base.TabIndex = 0;
            lb_base.Text = "Base: escriba la base del triángulo.";
            lb_base.TextAlign = ContentAlignment.MiddleLeft;
            lb_base.Click += label1_Click;
            // 
            // lb_altura
            // 
            lb_altura.AutoSize = true;
            lb_altura.Font = new Font("Segoe UI", 14F);
            lb_altura.Location = new Point(85, 161);
            lb_altura.Name = "lb_altura";
            lb_altura.Size = new Size(397, 32);
            lb_altura.TabIndex = 1;
            lb_altura.Text = "Altura: escriba la altura de triángulo.";
            // 
            // lb_res
            // 
            lb_res.AutoSize = true;
            lb_res.Font = new Font("Segoe UI", 12F);
            lb_res.Location = new Point(85, 353);
            lb_res.Name = "lb_res";
            lb_res.Size = new Size(164, 28);
            lb_res.TabIndex = 2;
            lb_res.Text = "___________________";
            // 
            // txt_base
            // 
            txt_base.AllowDrop = true;
            txt_base.Location = new Point(85, 123);
            txt_base.Name = "txt_base";
            txt_base.Size = new Size(125, 27);
            txt_base.TabIndex = 3;
            txt_base.TextChanged += textBox1_TextChanged;
            // 
            // txt_altura
            // 
            txt_altura.Location = new Point(85, 207);
            txt_altura.Name = "txt_altura";
            txt_altura.Size = new Size(125, 27);
            txt_altura.TabIndex = 4;
            txt_altura.TextChanged += txt_altura_TextChanged;
            // 
            // btn_cal
            // 
            btn_cal.Location = new Point(85, 255);
            btn_cal.Name = "btn_cal";
            btn_cal.Size = new Size(94, 29);
            btn_cal.TabIndex = 5;
            btn_cal.Text = "Calcular";
            btn_cal.UseVisualStyleBackColor = true;
            btn_cal.Click += btn_cal_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(85, 308);
            label4.Name = "label4";
            label4.Size = new Size(118, 32);
            label4.TabIndex = 6;
            label4.Text = "Resultado";
            label4.Click += label1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(btn_cal);
            Controls.Add(txt_altura);
            Controls.Add(txt_base);
            Controls.Add(lb_res);
            Controls.Add(lb_altura);
            Controls.Add(lb_base);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_base;
        private Label lb_altura;
        private Label lb_res;
        private TextBox txt_base;
        private TextBox txt_altura;
        private Button btn_cal;
        private Label label4;
    }
}
