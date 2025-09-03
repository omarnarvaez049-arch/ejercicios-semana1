namespace Ejercicios
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Ejer = new System.Windows.Forms.TabControl();
            this.ejer_1 = new System.Windows.Forms.TabPage();
            this.conv = new System.Windows.Forms.Button();
            this.fahren = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Celsius = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Ejer_2 = new System.Windows.Forms.TabPage();
            this.cont = new System.Windows.Forms.Label();
            this.contclic = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.cat = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.altu = new System.Windows.Forms.TextBox();
            this.Pes = new System.Windows.Forms.TextBox();
            this.alt = new System.Windows.Forms.Label();
            this.pesoo = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ctClave = new System.Windows.Forms.TextBox();
            this.ctUsuario = new System.Windows.Forms.TextBox();
            this.btIniciar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Ejer.SuspendLayout();
            this.ejer_1.SuspendLayout();
            this.Ejer_2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Ejer
            // 
            this.Ejer.Controls.Add(this.ejer_1);
            this.Ejer.Controls.Add(this.Ejer_2);
            this.Ejer.Controls.Add(this.tabPage1);
            this.Ejer.Controls.Add(this.tabPage2);
            this.Ejer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Ejer.Location = new System.Drawing.Point(0, 0);
            this.Ejer.Name = "Ejer";
            this.Ejer.SelectedIndex = 0;
            this.Ejer.Size = new System.Drawing.Size(800, 450);
            this.Ejer.TabIndex = 0;
            // 
            // ejer_1
            // 
            this.ejer_1.Controls.Add(this.conv);
            this.ejer_1.Controls.Add(this.fahren);
            this.ejer_1.Controls.Add(this.label2);
            this.ejer_1.Controls.Add(this.Celsius);
            this.ejer_1.Controls.Add(this.label1);
            this.ejer_1.Location = new System.Drawing.Point(4, 25);
            this.ejer_1.Name = "ejer_1";
            this.ejer_1.Padding = new System.Windows.Forms.Padding(3);
            this.ejer_1.Size = new System.Drawing.Size(792, 421);
            this.ejer_1.TabIndex = 0;
            this.ejer_1.Text = "CONVERSION";
            this.ejer_1.UseVisualStyleBackColor = true;
            // 
            // conv
            // 
            this.conv.Location = new System.Drawing.Point(291, 234);
            this.conv.Name = "conv";
            this.conv.Size = new System.Drawing.Size(137, 35);
            this.conv.TabIndex = 4;
            this.conv.Text = "CONVERTIR";
            this.conv.UseVisualStyleBackColor = true;
            this.conv.Click += new System.EventHandler(this.conv_Click);
            // 
            // fahren
            // 
            this.fahren.BackColor = System.Drawing.SystemColors.Info;
            this.fahren.Location = new System.Drawing.Point(451, 157);
            this.fahren.Name = "fahren";
            this.fahren.Size = new System.Drawing.Size(100, 22);
            this.fahren.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(379, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Grados F:";
            // 
            // Celsius
            // 
            this.Celsius.BackColor = System.Drawing.SystemColors.Info;
            this.Celsius.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.Celsius.Location = new System.Drawing.Point(222, 157);
            this.Celsius.Name = "Celsius";
            this.Celsius.Size = new System.Drawing.Size(100, 22);
            this.Celsius.TabIndex = 1;
            this.Celsius.TextChanged += new System.EventHandler(this.Celsius_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(149, 163);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Grados C:";
            // 
            // Ejer_2
            // 
            this.Ejer_2.Controls.Add(this.cont);
            this.Ejer_2.Controls.Add(this.contclic);
            this.Ejer_2.Location = new System.Drawing.Point(4, 25);
            this.Ejer_2.Name = "Ejer_2";
            this.Ejer_2.Padding = new System.Windows.Forms.Padding(3);
            this.Ejer_2.Size = new System.Drawing.Size(792, 421);
            this.Ejer_2.TabIndex = 1;
            this.Ejer_2.Text = "CLICS";
            this.Ejer_2.UseVisualStyleBackColor = true;
            // 
            // cont
            // 
            this.cont.AutoSize = true;
            this.cont.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cont.Location = new System.Drawing.Point(44, 139);
            this.cont.Name = "cont";
            this.cont.Size = new System.Drawing.Size(51, 16);
            this.cont.TabIndex = 1;
            this.cont.Text = "TOTAL";
            this.cont.Click += new System.EventHandler(this.cont_Click);
            // 
            // contclic
            // 
            this.contclic.Location = new System.Drawing.Point(47, 43);
            this.contclic.Name = "contclic";
            this.contclic.Size = new System.Drawing.Size(126, 50);
            this.contclic.TabIndex = 0;
            this.contclic.Text = "CLICS";
            this.contclic.UseVisualStyleBackColor = true;
            this.contclic.Click += new System.EventHandler(this.contclic_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cat);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.altu);
            this.tabPage1.Controls.Add(this.Pes);
            this.tabPage1.Controls.Add(this.alt);
            this.tabPage1.Controls.Add(this.pesoo);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 421);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "IMC";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // cat
            // 
            this.cat.AutoSize = true;
            this.cat.Location = new System.Drawing.Point(148, 190);
            this.cat.Name = "cat";
            this.cat.Size = new System.Drawing.Size(85, 16);
            this.cat.TabIndex = 6;
            this.cat.Text = "CATEGORIA";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(302, 26);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(152, 56);
            this.button1.TabIndex = 5;
            this.button1.Text = "CALCULAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // altu
            // 
            this.altu.BackColor = System.Drawing.SystemColors.Info;
            this.altu.Location = new System.Drawing.Point(133, 60);
            this.altu.Name = "altu";
            this.altu.Size = new System.Drawing.Size(100, 22);
            this.altu.TabIndex = 4;
            this.altu.TextChanged += new System.EventHandler(this.altu_TextChanged);
            // 
            // Pes
            // 
            this.Pes.BackColor = System.Drawing.SystemColors.Info;
            this.Pes.ForeColor = System.Drawing.SystemColors.Info;
            this.Pes.Location = new System.Drawing.Point(133, 26);
            this.Pes.Name = "Pes";
            this.Pes.Size = new System.Drawing.Size(105, 22);
            this.Pes.TabIndex = 3;
            // 
            // alt
            // 
            this.alt.AutoSize = true;
            this.alt.Location = new System.Drawing.Point(59, 66);
            this.alt.Name = "alt";
            this.alt.Size = new System.Drawing.Size(44, 16);
            this.alt.TabIndex = 1;
            this.alt.Text = "Altura:";
            this.alt.Click += new System.EventHandler(this.alt_Click);
            // 
            // pesoo
            // 
            this.pesoo.AutoSize = true;
            this.pesoo.Location = new System.Drawing.Point(59, 26);
            this.pesoo.Name = "pesoo";
            this.pesoo.Size = new System.Drawing.Size(68, 16);
            this.pesoo.TabIndex = 0;
            this.pesoo.Text = "Peso (kg):";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.ctClave);
            this.tabPage2.Controls.Add(this.ctUsuario);
            this.tabPage2.Controls.Add(this.btIniciar);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 421);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = "LOGIN";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(60, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "CONTRASEÑA:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(93, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "USUARIO:";
            // 
            // ctClave
            // 
            this.ctClave.BackColor = System.Drawing.SystemColors.Info;
            this.ctClave.Location = new System.Drawing.Point(188, 54);
            this.ctClave.Name = "ctClave";
            this.ctClave.PasswordChar = '*';
            this.ctClave.Size = new System.Drawing.Size(146, 22);
            this.ctClave.TabIndex = 4;
            this.ctClave.TextChanged += new System.EventHandler(this.ctClave_TextChanged);
            // 
            // ctUsuario
            // 
            this.ctUsuario.BackColor = System.Drawing.SystemColors.Info;
            this.ctUsuario.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.ctUsuario.Location = new System.Drawing.Point(188, 19);
            this.ctUsuario.Name = "ctUsuario";
            this.ctUsuario.Size = new System.Drawing.Size(146, 22);
            this.ctUsuario.TabIndex = 3;
            // 
            // btIniciar
            // 
            this.btIniciar.Location = new System.Drawing.Point(369, 127);
            this.btIniciar.Name = "btIniciar";
            this.btIniciar.Size = new System.Drawing.Size(157, 53);
            this.btIniciar.TabIndex = 2;
            this.btIniciar.Text = "INICIAR SESION";
            this.btIniciar.UseVisualStyleBackColor = true;
            this.btIniciar.Click += new System.EventHandler(this.btIniciar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(53, 57);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(86, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Ejer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Ejer.ResumeLayout(false);
            this.ejer_1.ResumeLayout(false);
            this.ejer_1.PerformLayout();
            this.Ejer_2.ResumeLayout(false);
            this.Ejer_2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl Ejer;
        private System.Windows.Forms.TabPage ejer_1;
        private System.Windows.Forms.TabPage Ejer_2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox fahren;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Celsius;
        private System.Windows.Forms.Button conv;
        private System.Windows.Forms.Label cont;
        private System.Windows.Forms.Button contclic;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label alt;
        private System.Windows.Forms.Label pesoo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox altu;
        private System.Windows.Forms.TextBox Pes;
        private System.Windows.Forms.Label cat;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox ctClave;
        private System.Windows.Forms.TextBox ctUsuario;
        private System.Windows.Forms.Button btIniciar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
    }
}

