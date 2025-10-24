namespace WF_consumir
{
    partial class frmTransAsp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTransAsp));
            this.button_iniciar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox_iplocal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_urlproxy = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.TextBox_log = new System.Windows.Forms.RichTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.button_detener = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button_salir = new System.Windows.Forms.Button();
            this.timerHayConsultas = new System.Windows.Forms.Timer(this.components);
            this.button_configuracion = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textBox_nombre_empresa = new System.Windows.Forms.TextBox();
            this.textBox_empresa_remota = new System.Windows.Forms.TextBox();
            this.textBox_usuario_oracle = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_oracle = new System.Windows.Forms.TextBox();
            this.textBox_usuario_asp = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_asp = new System.Windows.Forms.TextBox();
            this.textBox_service_name = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_usuario_proxy = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_proxy = new System.Windows.Forms.TextBox();
            this.button_about = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button_iniciar
            // 
            this.button_iniciar.BackColor = System.Drawing.Color.YellowGreen;
            this.button_iniciar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_iniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_iniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_iniciar.ForeColor = System.Drawing.Color.Black;
            this.button_iniciar.Image = ((System.Drawing.Image)(resources.GetObject("button_iniciar.Image")));
            this.button_iniciar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_iniciar.Location = new System.Drawing.Point(648, 13);
            this.button_iniciar.Name = "button_iniciar";
            this.button_iniciar.Size = new System.Drawing.Size(153, 45);
            this.button_iniciar.TabIndex = 1;
            this.button_iniciar.Text = "Iniciar Listener";
            this.button_iniciar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_iniciar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_iniciar.UseVisualStyleBackColor = false;
            this.button_iniciar.Click += new System.EventHandler(this.button_iniciar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox_iplocal);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox_urlproxy);
            this.groupBox1.Location = new System.Drawing.Point(9, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(302, 124);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos de Red ";
            // 
            // textBox_iplocal
            // 
            this.textBox_iplocal.Location = new System.Drawing.Point(23, 82);
            this.textBox_iplocal.Name = "textBox_iplocal";
            this.textBox_iplocal.ReadOnly = true;
            this.textBox_iplocal.Size = new System.Drawing.Size(179, 20);
            this.textBox_iplocal.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Ip PC :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Servidor Proxy :";
            // 
            // textBox_urlproxy
            // 
            this.textBox_urlproxy.Location = new System.Drawing.Point(23, 39);
            this.textBox_urlproxy.Name = "textBox_urlproxy";
            this.textBox_urlproxy.ReadOnly = true;
            this.textBox_urlproxy.Size = new System.Drawing.Size(179, 20);
            this.textBox_urlproxy.TabIndex = 5;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Enabled = false;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(818, 37);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(96, 99);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // TextBox_log
            // 
            this.TextBox_log.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TextBox_log.Location = new System.Drawing.Point(12, 227);
            this.TextBox_log.Name = "TextBox_log";
            this.TextBox_log.Size = new System.Drawing.Size(1085, 408);
            this.TextBox_log.TabIndex = 16;
            this.TextBox_log.Text = "";
            // 
            // groupBox2
            // 
            this.groupBox2.CausesValidation = false;
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.textBox6);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox2.Location = new System.Drawing.Point(319, 22);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(305, 124);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Datos de Red ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Servidor WebServices";
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(8, 50);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(283, 20);
            this.textBox6.TabIndex = 5;
            this.textBox6.Text = "http://200.30.178.70/service.asmx";
            // 
            // button_detener
            // 
            this.button_detener.BackColor = System.Drawing.Color.YellowGreen;
            this.button_detener.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_detener.Enabled = false;
            this.button_detener.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_detener.ForeColor = System.Drawing.Color.Black;
            this.button_detener.Image = ((System.Drawing.Image)(resources.GetObject("button_detener.Image")));
            this.button_detener.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_detener.Location = new System.Drawing.Point(648, 58);
            this.button_detener.Name = "button_detener";
            this.button_detener.Size = new System.Drawing.Size(153, 45);
            this.button_detener.TabIndex = 18;
            this.button_detener.Text = "Detener Listener";
            this.button_detener.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_detener.UseVisualStyleBackColor = false;
            this.button_detener.Click += new System.EventHandler(this.button_detener_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 204);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(164, 20);
            this.label5.TabIndex = 19;
            this.label5.Text = "Log de Intercambio";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(820, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(239, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "Interface de Comunicación  :";
            // 
            // button_salir
            // 
            this.button_salir.BackColor = System.Drawing.Color.YellowGreen;
            this.button_salir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_salir.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_salir.ForeColor = System.Drawing.Color.Black;
            this.button_salir.Image = ((System.Drawing.Image)(resources.GetObject("button_salir.Image")));
            this.button_salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_salir.Location = new System.Drawing.Point(648, 103);
            this.button_salir.Name = "button_salir";
            this.button_salir.Size = new System.Drawing.Size(153, 45);
            this.button_salir.TabIndex = 21;
            this.button_salir.Text = "Salir";
            this.button_salir.UseVisualStyleBackColor = false;
            this.button_salir.Click += new System.EventHandler(this.button_salir_Click);
            // 
            // timerHayConsultas
            // 
            this.timerHayConsultas.Interval = 3000;
            this.timerHayConsultas.Tick += new System.EventHandler(this.timerHayConsultas_Tick);
            // 
            // button_configuracion
            // 
            this.button_configuracion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_configuracion.BackColor = System.Drawing.Color.YellowGreen;
            this.button_configuracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_configuracion.Location = new System.Drawing.Point(824, 152);
            this.button_configuracion.Name = "button_configuracion";
            this.button_configuracion.Size = new System.Drawing.Size(135, 35);
            this.button_configuracion.TabIndex = 22;
            this.button_configuracion.Text = "Configuración";
            this.button_configuracion.UseVisualStyleBackColor = false;
            this.button_configuracion.Click += new System.EventHandler(this.button_configuracion_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Enabled = false;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(920, 32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(177, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // textBox_nombre_empresa
            // 
            this.textBox_nombre_empresa.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_nombre_empresa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_nombre_empresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_nombre_empresa.Location = new System.Drawing.Point(11, 6);
            this.textBox_nombre_empresa.Name = "textBox_nombre_empresa";
            this.textBox_nombre_empresa.ReadOnly = true;
            this.textBox_nombre_empresa.Size = new System.Drawing.Size(291, 13);
            this.textBox_nombre_empresa.TabIndex = 23;
            // 
            // textBox_empresa_remota
            // 
            this.textBox_empresa_remota.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_empresa_remota.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_empresa_remota.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_empresa_remota.Location = new System.Drawing.Point(317, 6);
            this.textBox_empresa_remota.Name = "textBox_empresa_remota";
            this.textBox_empresa_remota.ReadOnly = true;
            this.textBox_empresa_remota.Size = new System.Drawing.Size(304, 13);
            this.textBox_empresa_remota.TabIndex = 24;
            // 
            // textBox_usuario_oracle
            // 
            this.textBox_usuario_oracle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_usuario_oracle.Location = new System.Drawing.Point(591, 641);
            this.textBox_usuario_oracle.Name = "textBox_usuario_oracle";
            this.textBox_usuario_oracle.ReadOnly = true;
            this.textBox_usuario_oracle.Size = new System.Drawing.Size(133, 13);
            this.textBox_usuario_oracle.TabIndex = 25;
            this.textBox_usuario_oracle.Visible = false;
            // 
            // textBox_contrasena_oracle
            // 
            this.textBox_contrasena_oracle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_contrasena_oracle.Location = new System.Drawing.Point(591, 660);
            this.textBox_contrasena_oracle.Name = "textBox_contrasena_oracle";
            this.textBox_contrasena_oracle.ReadOnly = true;
            this.textBox_contrasena_oracle.Size = new System.Drawing.Size(133, 13);
            this.textBox_contrasena_oracle.TabIndex = 26;
            this.textBox_contrasena_oracle.Visible = false;
            // 
            // textBox_usuario_asp
            // 
            this.textBox_usuario_asp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_usuario_asp.Location = new System.Drawing.Point(730, 641);
            this.textBox_usuario_asp.Name = "textBox_usuario_asp";
            this.textBox_usuario_asp.ReadOnly = true;
            this.textBox_usuario_asp.Size = new System.Drawing.Size(133, 13);
            this.textBox_usuario_asp.TabIndex = 27;
            this.textBox_usuario_asp.Visible = false;
            // 
            // textBox_contrasena_asp
            // 
            this.textBox_contrasena_asp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_contrasena_asp.Location = new System.Drawing.Point(730, 660);
            this.textBox_contrasena_asp.Name = "textBox_contrasena_asp";
            this.textBox_contrasena_asp.ReadOnly = true;
            this.textBox_contrasena_asp.Size = new System.Drawing.Size(133, 13);
            this.textBox_contrasena_asp.TabIndex = 28;
            this.textBox_contrasena_asp.Visible = false;
            // 
            // textBox_service_name
            // 
            this.textBox_service_name.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_service_name.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_service_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_service_name.Location = new System.Drawing.Point(112, 151);
            this.textBox_service_name.Name = "textBox_service_name";
            this.textBox_service_name.ReadOnly = true;
            this.textBox_service_name.Size = new System.Drawing.Size(133, 28);
            this.textBox_service_name.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 18);
            this.label2.TabIndex = 30;
            this.label2.Text = "Conectado a :";
            // 
            // textBox_usuario_proxy
            // 
            this.textBox_usuario_proxy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_usuario_proxy.Location = new System.Drawing.Point(869, 641);
            this.textBox_usuario_proxy.Name = "textBox_usuario_proxy";
            this.textBox_usuario_proxy.ReadOnly = true;
            this.textBox_usuario_proxy.Size = new System.Drawing.Size(133, 13);
            this.textBox_usuario_proxy.TabIndex = 31;
            this.textBox_usuario_proxy.Visible = false;
            // 
            // textBox_contrasena_proxy
            // 
            this.textBox_contrasena_proxy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_contrasena_proxy.Location = new System.Drawing.Point(869, 660);
            this.textBox_contrasena_proxy.Name = "textBox_contrasena_proxy";
            this.textBox_contrasena_proxy.ReadOnly = true;
            this.textBox_contrasena_proxy.Size = new System.Drawing.Size(133, 13);
            this.textBox_contrasena_proxy.TabIndex = 32;
            this.textBox_contrasena_proxy.Visible = false;
            // 
            // button_about
            // 
            this.button_about.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_about.BackColor = System.Drawing.Color.YellowGreen;
            this.button_about.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_about.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_about.ForeColor = System.Drawing.Color.Black;
            this.button_about.Location = new System.Drawing.Point(962, 152);
            this.button_about.Name = "button_about";
            this.button_about.Size = new System.Drawing.Size(135, 35);
            this.button_about.TabIndex = 43;
            this.button_about.Text = "&Acerca del Producto";
            this.button_about.UseVisualStyleBackColor = false;
            this.button_about.Click += new System.EventHandler(this.button_about_Click);
            // 
            // frmTransAsp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1106, 691);
            this.Controls.Add(this.button_about);
            this.Controls.Add(this.textBox_contrasena_proxy);
            this.Controls.Add(this.textBox_usuario_proxy);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_service_name);
            this.Controls.Add(this.textBox_contrasena_asp);
            this.Controls.Add(this.textBox_usuario_asp);
            this.Controls.Add(this.textBox_contrasena_oracle);
            this.Controls.Add(this.textBox_usuario_oracle);
            this.Controls.Add(this.textBox_empresa_remota);
            this.Controls.Add(this.textBox_nombre_empresa);
            this.Controls.Add(this.button_configuracion);
            this.Controls.Add(this.button_salir);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button_detener);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.TextBox_log);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button_iniciar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmTransAsp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Intefase Coopsa - Asp (Actualizado el 18/01/2013)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.opacidad);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_iniciar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_urlproxy;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_iplocal;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.RichTextBox TextBox_log;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Button button_detener;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button_salir;
        private System.Windows.Forms.Timer timerHayConsultas;
        private System.Windows.Forms.Button button_configuracion;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textBox_nombre_empresa;
        private System.Windows.Forms.TextBox textBox_empresa_remota;
        private System.Windows.Forms.TextBox textBox_usuario_oracle;
        private System.Windows.Forms.TextBox textBox_contrasena_oracle;
        private System.Windows.Forms.TextBox textBox_usuario_asp;
        private System.Windows.Forms.TextBox textBox_contrasena_asp;
        private System.Windows.Forms.TextBox textBox_service_name;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_usuario_proxy;
        private System.Windows.Forms.TextBox textBox_contrasena_proxy;
        private System.Windows.Forms.Button button_about;
    }
}

