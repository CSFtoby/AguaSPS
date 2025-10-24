namespace WF_consumir
{
    partial class asp_configuracion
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(asp_configuracion));
            this.Cerrar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_empresa_remota = new System.Windows.Forms.TextBox();
            this.textBox_nombre_empresa = new System.Windows.Forms.TextBox();
            this.button_guardar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_service_name = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_oracle = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_usuario_oracle = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_contrasena_asp = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_usuario_asp = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox_ip_proxy = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_proxy = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox_usuario_proxy = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // Cerrar
            // 
            this.Cerrar.BackColor = System.Drawing.Color.YellowGreen;
            this.Cerrar.ForeColor = System.Drawing.Color.Black;
            this.Cerrar.Location = new System.Drawing.Point(303, 340);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(111, 30);
            this.Cerrar.TabIndex = 25;
            this.Cerrar.Text = "Cerrar";
            this.Cerrar.UseVisualStyleBackColor = false;
            this.Cerrar.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "Nombre Empresa Remota :";
            // 
            // textBox_empresa_remota
            // 
            this.textBox_empresa_remota.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_empresa_remota.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_empresa_remota.Enabled = false;
            this.textBox_empresa_remota.Location = new System.Drawing.Point(169, 72);
            this.textBox_empresa_remota.Name = "textBox_empresa_remota";
            this.textBox_empresa_remota.ReadOnly = true;
            this.textBox_empresa_remota.Size = new System.Drawing.Size(290, 13);
            this.textBox_empresa_remota.TabIndex = 18;
            // 
            // textBox_nombre_empresa
            // 
            this.textBox_nombre_empresa.BackColor = System.Drawing.SystemColors.Window;
            this.textBox_nombre_empresa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_nombre_empresa.Enabled = false;
            this.textBox_nombre_empresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_nombre_empresa.ForeColor = System.Drawing.Color.Black;
            this.textBox_nombre_empresa.Location = new System.Drawing.Point(57, 10);
            this.textBox_nombre_empresa.Name = "textBox_nombre_empresa";
            this.textBox_nombre_empresa.ReadOnly = true;
            this.textBox_nombre_empresa.Size = new System.Drawing.Size(348, 15);
            this.textBox_nombre_empresa.TabIndex = 17;
            // 
            // button_guardar
            // 
            this.button_guardar.BackColor = System.Drawing.Color.YellowGreen;
            this.button_guardar.Location = new System.Drawing.Point(145, 340);
            this.button_guardar.Name = "button_guardar";
            this.button_guardar.Size = new System.Drawing.Size(152, 30);
            this.button_guardar.TabIndex = 24;
            this.button_guardar.Text = "Actualizar configuración";
            this.button_guardar.UseVisualStyleBackColor = false;
            this.button_guardar.Click += new System.EventHandler(this.button_guardar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBox_service_name);
            this.groupBox1.Controls.Add(this.textBox_contrasena_oracle);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBox_usuario_oracle);
            this.groupBox1.Location = new System.Drawing.Point(20, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(256, 105);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos Usuario BD";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 13);
            this.label7.TabIndex = 36;
            this.label7.Text = "Alias BD";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 32;
            this.label4.Text = "Password Oracle";
            // 
            // textBox_service_name
            // 
            this.textBox_service_name.Location = new System.Drawing.Point(107, 68);
            this.textBox_service_name.Name = "textBox_service_name";
            this.textBox_service_name.Size = new System.Drawing.Size(134, 20);
            this.textBox_service_name.TabIndex = 35;
            // 
            // textBox_contrasena_oracle
            // 
            this.textBox_contrasena_oracle.Location = new System.Drawing.Point(107, 45);
            this.textBox_contrasena_oracle.Name = "textBox_contrasena_oracle";
            this.textBox_contrasena_oracle.Size = new System.Drawing.Size(134, 20);
            this.textBox_contrasena_oracle.TabIndex = 30;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 31;
            this.label3.Text = "Usuario Oracle";
            // 
            // textBox_usuario_oracle
            // 
            this.textBox_usuario_oracle.Location = new System.Drawing.Point(107, 22);
            this.textBox_usuario_oracle.Name = "textBox_usuario_oracle";
            this.textBox_usuario_oracle.Size = new System.Drawing.Size(134, 20);
            this.textBox_usuario_oracle.TabIndex = 29;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.textBox_contrasena_asp);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.textBox_usuario_asp);
            this.groupBox2.Location = new System.Drawing.Point(301, 102);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(256, 105);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Datos Usuario ASP";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 34;
            this.label5.Text = "Password ASP";
            // 
            // textBox_contrasena_asp
            // 
            this.textBox_contrasena_asp.Location = new System.Drawing.Point(145, 47);
            this.textBox_contrasena_asp.Name = "textBox_contrasena_asp";
            this.textBox_contrasena_asp.Size = new System.Drawing.Size(100, 20);
            this.textBox_contrasena_asp.TabIndex = 32;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 33;
            this.label6.Text = "Usuario ASP";
            // 
            // textBox_usuario_asp
            // 
            this.textBox_usuario_asp.Location = new System.Drawing.Point(145, 21);
            this.textBox_usuario_asp.Name = "textBox_usuario_asp";
            this.textBox_usuario_asp.Size = new System.Drawing.Size(100, 20);
            this.textBox_usuario_asp.TabIndex = 31;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.textBox_nombre_empresa);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(615, 63);
            this.panel1.TabIndex = 34;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(457, -1);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(107, 61);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(1, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(52, 51);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(57, 32);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(221, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Configuración Interface Coopsafa-asp";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.textBox_ip_proxy);
            this.groupBox3.Controls.Add(this.textBox_contrasena_proxy);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.textBox_usuario_proxy);
            this.groupBox3.Location = new System.Drawing.Point(140, 217);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(256, 105);
            this.groupBox3.TabIndex = 37;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Datos Servidor Proxy";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 36;
            this.label1.Text = "Ip:puerto";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 49);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 13);
            this.label9.TabIndex = 32;
            this.label9.Text = "Password Proxy";
            // 
            // textBox_ip_proxy
            // 
            this.textBox_ip_proxy.Location = new System.Drawing.Point(107, 68);
            this.textBox_ip_proxy.Name = "textBox_ip_proxy";
            this.textBox_ip_proxy.Size = new System.Drawing.Size(134, 20);
            this.textBox_ip_proxy.TabIndex = 35;
            // 
            // textBox_contrasena_proxy
            // 
            this.textBox_contrasena_proxy.Location = new System.Drawing.Point(107, 45);
            this.textBox_contrasena_proxy.Name = "textBox_contrasena_proxy";
            this.textBox_contrasena_proxy.Size = new System.Drawing.Size(134, 20);
            this.textBox_contrasena_proxy.TabIndex = 30;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(10, 26);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 13);
            this.label10.TabIndex = 31;
            this.label10.Text = "Usuario Proxy";
            // 
            // textBox_usuario_proxy
            // 
            this.textBox_usuario_proxy.Location = new System.Drawing.Point(107, 22);
            this.textBox_usuario_proxy.Name = "textBox_usuario_proxy";
            this.textBox_usuario_proxy.Size = new System.Drawing.Size(134, 20);
            this.textBox_usuario_proxy.TabIndex = 29;
            // 
            // asp_configuracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(568, 392);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.Cerrar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_empresa_remota);
            this.Controls.Add(this.button_guardar);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "asp_configuracion";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configuración General Interface";
            this.Load += new System.EventHandler(this.asp_configuracion_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Cerrar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_empresa_remota;
        private System.Windows.Forms.TextBox textBox_nombre_empresa;
        private System.Windows.Forms.Button button_guardar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_contrasena_oracle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_usuario_oracle;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_contrasena_asp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_usuario_asp;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_service_name;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox_ip_proxy;
        private System.Windows.Forms.TextBox textBox_contrasena_proxy;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox_usuario_proxy;
    }
}