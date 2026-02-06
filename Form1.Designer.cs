namespace Laboratorio_no._2_Sof_102_Nota_Final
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            CMB_Mostrar = new Button();
            CMB_Salir = new Button();
            TXT_Nombre = new TextBox();
            TXT_Id = new TextBox();
            TXT_PP = new TextBox();
            TXT_SP = new TextBox();
            TXT_EL = new TextBox();
            TXT_AC = new TextBox();
            label9 = new Label();
            TXT_EF = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(798, 622);
            label1.Name = "label1";
            label1.Size = new Size(193, 30);
            label1.TabIndex = 0;
            label1.Text = "Reaalizado por:\r\nStarlyn Heredia Pichardo 2022-1063";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(284, 59);
            label2.Name = "label2";
            label2.Size = new Size(418, 45);
            label2.TabIndex = 1;
            label2.Text = "Calculadora de nota final";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(353, 193);
            label3.Name = "label3";
            label3.Size = new Size(63, 19);
            label3.TabIndex = 2;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(353, 227);
            label4.Name = "label4";
            label4.Size = new Size(83, 19);
            label4.TabIndex = 3;
            label4.Text = "ID Usuario";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(353, 305);
            label5.Name = "label5";
            label5.Size = new Size(104, 19);
            label5.TabIndex = 4;
            label5.Text = "Primer Parcial";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(353, 334);
            label6.Name = "label6";
            label6.Size = new Size(116, 19);
            label6.TabIndex = 5;
            label6.Text = "Segundo Parcial";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(353, 363);
            label7.Name = "label7";
            label7.Size = new Size(97, 19);
            label7.TabIndex = 6;
            label7.Text = "Examen Lab.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(353, 391);
            label8.Name = "label8";
            label8.Size = new Size(83, 19);
            label8.TabIndex = 7;
            label8.Text = "Acumulado";
            // 
            // CMB_Mostrar
            // 
            CMB_Mostrar.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CMB_Mostrar.Location = new Point(353, 518);
            CMB_Mostrar.Name = "CMB_Mostrar";
            CMB_Mostrar.Size = new Size(92, 23);
            CMB_Mostrar.TabIndex = 8;
            CMB_Mostrar.Text = "Mostrar";
            CMB_Mostrar.UseVisualStyleBackColor = true;
            CMB_Mostrar.Click += CMB_Mostrar_Click;
            // 
            // CMB_Salir
            // 
            CMB_Salir.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CMB_Salir.Location = new Point(544, 518);
            CMB_Salir.Name = "CMB_Salir";
            CMB_Salir.Size = new Size(102, 23);
            CMB_Salir.TabIndex = 9;
            CMB_Salir.Text = "Salir";
            CMB_Salir.UseVisualStyleBackColor = true;
            CMB_Salir.Click += CMB_Salir_Click;
            // 
            // TXT_Nombre
            // 
            TXT_Nombre.Location = new Point(515, 193);
            TXT_Nombre.Name = "TXT_Nombre";
            TXT_Nombre.Size = new Size(131, 23);
            TXT_Nombre.TabIndex = 10;
            TXT_Nombre.TextChanged += textBox1_TextChanged;
            // 
            // TXT_Id
            // 
            TXT_Id.Location = new Point(516, 225);
            TXT_Id.Name = "TXT_Id";
            TXT_Id.Size = new Size(130, 23);
            TXT_Id.TabIndex = 11;
            // 
            // TXT_PP
            // 
            TXT_PP.Location = new Point(545, 307);
            TXT_PP.Name = "TXT_PP";
            TXT_PP.Size = new Size(101, 23);
            TXT_PP.TabIndex = 12;
            // 
            // TXT_SP
            // 
            TXT_SP.Location = new Point(545, 336);
            TXT_SP.Name = "TXT_SP";
            TXT_SP.Size = new Size(101, 23);
            TXT_SP.TabIndex = 13;
            // 
            // TXT_EL
            // 
            TXT_EL.Location = new Point(545, 365);
            TXT_EL.Name = "TXT_EL";
            TXT_EL.Size = new Size(101, 23);
            TXT_EL.TabIndex = 14;
            // 
            // TXT_AC
            // 
            TXT_AC.Location = new Point(545, 394);
            TXT_AC.Name = "TXT_AC";
            TXT_AC.Size = new Size(101, 23);
            TXT_AC.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(353, 421);
            label9.Name = "label9";
            label9.Size = new Size(100, 19);
            label9.TabIndex = 16;
            label9.Text = "Examen Final";
            // 
            // TXT_EF
            // 
            TXT_EF.Location = new Point(545, 423);
            TXT_EF.Name = "TXT_EF";
            TXT_EF.Size = new Size(102, 23);
            TXT_EF.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1003, 661);
            ControlBox = false;
            Controls.Add(TXT_EF);
            Controls.Add(label9);
            Controls.Add(TXT_AC);
            Controls.Add(TXT_EL);
            Controls.Add(TXT_SP);
            Controls.Add(TXT_PP);
            Controls.Add(TXT_Id);
            Controls.Add(TXT_Nombre);
            Controls.Add(CMB_Salir);
            Controls.Add(CMB_Mostrar);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calculadora de Nota Final";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button CMB_Mostrar;
        private Button CMB_Salir;
        private TextBox TXT_Nombre;
        private TextBox TXT_Id;
        private TextBox TXT_PP;
        private TextBox TXT_SP;
        private TextBox TXT_EL;
        private TextBox TXT_AC;
        private Label label9;
        private TextBox TXT_EF;
    }
}
