using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace WF_consumir
{
    public partial class asp_configuracion : Form
    {
        public asp_configuracion()
        {
            InitializeComponent();
        }
        private void asp_configuracion_Load(object sender, EventArgs e)
        {
            recuperar_configuracion();
        }

        private void button_guardar_Click(object sender, EventArgs e)
        {            
            XmlWriter w = XmlWriter.Create("Config.xml");
            w.WriteStartElement("ASP_Config");
            w.WriteElementString("NombreEmpresa", textBox_nombre_empresa.Text);
            w.WriteElementString("NombreEmpresaRemota", textBox_empresa_remota.Text);
            w.WriteElementString("usuarioOracle", textBox_usuario_oracle.Text);
            w.WriteElementString("contrasenaOracle", textBox_contrasena_oracle.Text);
            w.WriteElementString("UsuarioASP", textBox_usuario_asp.Text);
            w.WriteElementString("passASP", textBox_contrasena_asp.Text);
            w.WriteElementString("ServiceName", textBox_service_name.Text);
            w.WriteElementString("UsuarioProxy",textBox_usuario_proxy.Text);
            w.WriteElementString("contrasenaProxy",textBox_contrasena_proxy.Text);
            w.WriteElementString("IpProxy", textBox_ip_proxy.Text);            
            w.WriteEndElement();
            w.Close();
            MessageBox.Show("Configuración actualizada satisfactoriamente !", "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void recuperar_configuracion()
        {
            try //Si el archivo *.xml no existe
            {
                XmlReader r = XmlReader.Create("Config.xml");
                r.ReadStartElement("ASP_Config");
                textBox_nombre_empresa.Text = r.ReadElementString();
                textBox_empresa_remota.Text = r.ReadElementString();
                textBox_usuario_oracle.Text = r.ReadElementString();
                textBox_contrasena_oracle.Text = r.ReadElementString();
                textBox_usuario_asp.Text = r.ReadElementString();
                textBox_contrasena_asp.Text = r.ReadElementString();
                textBox_service_name.Text = r.ReadElementString();
                textBox_usuario_proxy.Text= r.ReadElementString();
                textBox_contrasena_proxy.Text = r.ReadElementString();
                textBox_ip_proxy.Text = r.ReadElementString();
                r.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Desea salir de la configuración ?", "Interface Coopsafa - Aguas San Pedro ", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {

                this.Close();
            }
        }

        
        
    }
}
