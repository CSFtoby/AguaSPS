using System;
using System.IO;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OracleClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Xml;






namespace WF_consumir
{
    public partial class frmTransAsp : Form
    {
        //Variables Publicas
        string vl_enter = "\n\r";
        string string_db;
        Service ws_asp = new Service();
        OracleConnection conn_bd;

        bool vl_semafaro = rojo;
        const bool rojo = false;
        const bool verde = true;            

        public frmTransAsp()
        {
            InitializeComponent();
        }

        //------------------------------------------------------
        private void verificar_peticiones()
        {
            try
            {
                if (vl_semafaro == verde)
                {
                    conn_bd.Open();

                    string sql = @"select secuencia,secuencia_movimiento_caja,usuario,codigo_agencia,fecha_agencia,numero_cliente, 
                                      tipo_operacion,numero_cuenta,numero_facturaultima,numero_transaccion, 
                                      to_char(fecha_agencia,'DD') as dia,to_char(fecha_agencia,'MM') as mes,to_char(fecha_agencia,'YYYY') as annio,monto_pagar
                                 from av_asp_envios 
                                Where enviado_b='N'
                                  and expirada_b='N'
                                  and rownum=1";

                    OracleCommand cmd = new OracleCommand(sql, conn_bd);
                    cmd.CommandType = CommandType.Text;
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        //manejo de peticion de consulta general, esta lleva dos  consultas la de informacion general y la de monto con la misma secuencia,
                        //ya que la funcion gral de asp no trae el codigo de estado que me indica si el cliente tiene saldo o no

                        p_semafaro(rojo);

                        if (dr["tipo_operacion"].ToString() == "CG") //Consulta de Informacion General
                        {
                            enviar_consulta_gral_asp(int.Parse(dr["secuencia"].ToString()), dr["usuario"].ToString(), dr["codigo_agencia"].ToString(), dr["tipo_operacion"].ToString(), int.Parse(dr["numero_cliente"].ToString()));
                            enviar_consultarmonto_porcliente_asp(int.Parse(dr["secuencia"].ToString()), dr["usuario"].ToString(), dr["codigo_agencia"].ToString(), dr["tipo_operacion"].ToString(), int.Parse(dr["numero_cliente"].ToString()));
                        }
                        //Manejo de peticion de consulta por monto
                        if (dr["tipo_operacion"].ToString() == "CM") //Consulta por Monto
                        {
                            enviar_consultarmonto_porcliente_asp(int.Parse(dr["secuencia"].ToString()), dr["usuario"].ToString(), dr["codigo_agencia"].ToString(), dr["tipo_operacion"].ToString(), int.Parse(dr["numero_cliente"].ToString()));
                        }

                        //Manejo de la petición de pago
                        if (dr["tipo_operacion"].ToString() == "PP") //Pago
                        {
                            enviar_pago_asp(int.Parse(dr["secuencia"].ToString()),
                                                      int.Parse(dr["secuencia_movimiento_caja"].ToString()),
                                                      dr["usuario"].ToString(),
                                                      dr["codigo_agencia"].ToString(),
                                                      DateTime.Parse(dr["fecha_agencia"].ToString()),
                                                      dr["tipo_operacion"].ToString(),
                                                      int.Parse(dr["numero_cliente"].ToString()),
                                                      int.Parse(dr["numero_cuenta"].ToString()),
                                                      int.Parse(dr["numero_facturaultima"].ToString()),
                                                      float.Parse(dr["monto_pagar"].ToString()),
                                                      int.Parse(dr["dia"].ToString()),
                                                      int.Parse(dr["mes"].ToString()),
                                                      int.Parse(dr["annio"].ToString()));
                        }

                        //Manejo de la petición de Reversion
                        if (dr["tipo_operacion"].ToString() == "RR") //Efectuar Reversion
                        {
                            try
                            {
                                enviar_reversion_asp(int.Parse(dr["secuencia"].ToString()),
                                                     int.Parse(dr["secuencia_movimiento_caja"].ToString()),
                                                     dr["usuario"].ToString(),
                                                     dr["codigo_agencia"].ToString(),
                                                     dr["tipo_operacion"].ToString(),
                                                     int.Parse(dr["numero_cliente"].ToString()),
                                                     int.Parse(dr["numero_transaccion"].ToString()));
                            }
                            catch (Exception ex)
                            {
                                //TextBox_log.AppendText(" Valor verificar_peticiones / enviar_reversion_asp " + ex.Message + vl_enter);
                                p_generar_log(" Valor verificar_peticiones / enviar_reversion_asp " + ex.Message);
                            }
                        }
                    }
                    dr.Close();
                    conn_bd.Close();
                }
            }
            catch (Exception ex)
            {
                p_semafaro(verde);
                if (conn_bd.State == ConnectionState.Open)
                    conn_bd.Close();

                //TextBox_log.AppendText(" Valor no encontrado en verificar_peticiones" + ex.Message + vl_enter);
                p_generar_log(" Valor no encontrado en verificar_peticiones" + ex.Message);

            }
        }
        //--------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            p_recuperar_configuracion();


            //Obteniendo la IP de la maquina donde corre el interface        
            textBox_iplocal.Text = LocalIPAddress();
            //Obteniendo el proxy de la red.
            WebClient client = new WebClient();
            WebProxy myProxy = new WebProxy();
            //---------
            //Aqui se obtiene el proxy, pero se deshabilita para que tome el dato del archivo de configuracion
            //myProxy = WebProxy.GetDefaultProxy();
            //textBox_urlproxy.Text = myProxy.Address.ToString();                        
            //---------
            //Dando las credenciales para accesar el proxy
            NetworkCredential nc = new NetworkCredential(textBox_usuario_proxy.Text, textBox_contrasena_proxy.Text, "");
            WebProxy pr = new WebProxy(textBox_urlproxy.Text);
            pr.Credentials = nc;

            //Asigando la conexión a la variable que contiene la referencia de cada webservices.
            //ws.Proxy = pr;
            //ws_gw.Proxy = pr;
            ws_asp.Proxy = pr;

        }
        //------------------------------------------------------
        private void button_iniciar_Click(object sender, EventArgs e)
        {
            timerHayConsultas.Enabled = true;
            button_iniciar.Enabled = false;
            button_detener.Enabled = true;
            button_salir.Enabled = false;

            p_obtener_string_conexion(out string_db);
            conn_bd = new OracleConnection(string_db);
            conn_bd.ConnectionString = string_db;

            p_expirar_petenciones_viejas();
            p_semafaro(verde);
            //TextBox_log.AppendText(DateTime.Now.ToString() + "Iniciando a escuchar peticiones de consulta ...! " + vl_enter);
            p_generar_log(DateTime.Now.ToString() + "Iniciando a escuchar peticiones de consulta ...! ");
        }
        //------------------------------------------------------
        private void button_salir_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Desea salir de la aplicación ?", "Interface Coopsafa - Aguas San Pedro ", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {

                this.Close();
            }
        }
        //------------------------------------------------------
        private void button_detener_Click(object sender, EventArgs e)
        {
            conn_bd.Close();
            //TextBox_log.AppendText(DateTime.Now.ToString() + " Listener del Interface detenido." + vl_enter);
            p_generar_log(DateTime.Now.ToString() + DateTime.Now.ToString() + " Listener del Interface detenido.");            
            timerHayConsultas.Enabled = false;
            button_iniciar.Enabled = true;
            button_detener.Enabled = false;
            button_salir.Enabled = true;
           

        }
        //------------------------------------------------------
        private void timerHayConsultas_Tick(object sender, EventArgs e)
        {
            verificar_peticiones();
        }        
        //---------------------------------------------------------------------------------------------------------
        private void enviar_reversion_asp(int pa_secuencia,
                                          int pa_secuencia_movimiento_caja,
                                          string pa_usuario,
                                          string pa_agencia,
                                          string pa_operacion,
                                          int pa_numero_cliente_asp,
                                          int pa_numero_transaccion)
        {
            
            //TextBox_log.AppendText(DateTime.Now.ToString() + " Iniciando Operacion => Reversion " + vl_enter);
            //TextBox_log.AppendText("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia + vl_enter);
            p_generar_log(DateTime.Now.ToString() + " Iniciando Operacion => Reversion ");
            p_generar_log("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia);
            DataSet ds_respuesta;
            try
            {
                //TextBox_log.AppendText("trama enviada : " + " NoTransaccion " + pa_numero_transaccion + vl_enter);
                p_generar_log("trama enviada : " + " NoTransaccion " + pa_numero_transaccion);
                ds_respuesta = ws_asp.EfectuarReversion(textBox_usuario_asp.Text, textBox_contrasena_asp.Text, pa_numero_transaccion);
                try
                {
                    string xmlDS = ds_respuesta.GetXml();
                    DataTable miTabla = ds_respuesta.Tables[0];                    
                    //TextBox_log.AppendText(xmlDS + vl_enter);
                    p_generar_log(xmlDS);
                    foreach (DataRow fila in miTabla.Rows)
                    {
                        if (pa_operacion == "RR")
                        {
                            actualizar_respuesta_reversion(int.Parse(pa_secuencia.ToString()),
                                                           int.Parse(fila["CodigoDeReversionRealizada"].ToString()),
                                                           int.Parse(fila["numeroDecliente"].ToString()),
                                                           fila["NumeroDeFactura"].ToString(),
                                                           float.Parse(fila["MontoTotal"].ToString()));
                        }
                    }
                }
                catch (Exception ex)
                {
                    //TextBox_log.AppendText(" Error en proc enviar_reversion_asp" + ex.Message + vl_enter);
                    p_generar_log(" Error en proc enviar_reversion_asp" + ex.Message);
                }
            }
            catch
            {
                //TextBox_log.AppendText(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro" + vl_enter);
                p_generar_log(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro");
            }
            p_semafaro(verde);
            act_peticion_como_enviada(pa_secuencia);
        }
        //---------------------------------------------------------------------------------------------------------
        private void enviar_pago_asp(int pa_secuencia,
                                     int pa_secuencia_movimiento_caja,
                                     string pa_usuario,
                                     string pa_agencia,
                                     DateTime pa_fecha_agencia,
                                     string pa_operacion,
                                     int pa_numero_cliente_asp,
                                     int pa_numero_cuenta,
                                     int pa_Factura,
                                     float pa_MontoPagar,
                                     int pa_Dia,
                                     int pa_Mes,
                                     int pa_Year)
        {
            //TextBox_log.AppendText(DateTime.Now.ToString() + " Iniciando Operacion => Pago " + vl_enter);
            //TextBox_log.AppendText("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia + vl_enter);
            p_generar_log(DateTime.Now.ToString() + " Iniciando Operacion => Pago ");
            p_generar_log("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia);
            DataSet ds_respuesta;
            try
            {
                //TextBox_log.AppendText("trama enviada : " + " NoCuenta " + pa_numero_cuenta + " NoFactura " + pa_Factura.ToString() + " MontoPagar" + pa_MontoPagar.ToString() + " Dia " + pa_Dia.ToString() + " Mes " + pa_Mes + " Year " + pa_Year + vl_enter);
                p_generar_log("trama enviada : " + " NoCuenta " + pa_numero_cuenta + " NoFactura " + pa_Factura.ToString() + " MontoPagar" + pa_MontoPagar.ToString() + " Dia " + pa_Dia.ToString() + " Mes " + pa_Mes + " Year " + pa_Year);
                ds_respuesta = ws_asp.PagarCuenta(textBox_usuario_asp.Text, textBox_contrasena_asp.Text, pa_numero_cuenta, pa_Factura, pa_MontoPagar, pa_Dia, pa_Mes, pa_Year);
                try
                {
                    string xmlDS = ds_respuesta.GetXml();
                    DataTable miTabla = ds_respuesta.Tables[0];
                    //TextBox_log.AppendText(xmlDS + vl_enter);
                    p_generar_log(xmlDS);
                    foreach (DataRow fila in miTabla.Rows)
                    {
                        if (pa_operacion == "PP")
                        {
                            actualizar_respuesta_pago(int.Parse(pa_secuencia.ToString()),
                                                     int.Parse(fila["CodigoDeTransaccion"].ToString()),
                                                     int.Parse(fila["NumeroUnicoDeTransaccion"].ToString()),
                                                     int.Parse(fila["numeroDecliente"].ToString()),
                                                     int.Parse(fila["NumeroDeFactura"].ToString()),
                                                     float.Parse(fila["MontoTotal"].ToString()),
                                                     float.Parse(fila["PorcentajePagado"].ToString()),
                                                     int.Parse(fila["MesFacturado"].ToString()),
                                                     fila["LecturaAnterior"].ToString(),
                                                     fila["LecturaActual"].ToString(),
                                                     int.Parse(fila["ConsumoMetrosCubicos"].ToString()),
                                                     int.Parse(fila["Medidor"].ToString()));
                            // Si la transaccion fue satisfactoria crea el registro de pago que luego la forma de ventanilla
                            // espera encontrar cuando se procese el pago
                            if (int.Parse(fila["CodigoDeTransaccion"].ToString()) == 1)
                            {
                                Insertas_pago_asp(int.Parse(pa_secuencia.ToString()),
                                                      pa_secuencia_movimiento_caja,
                                                      pa_agencia,
                                                      pa_fecha_agencia,
                                                      pa_usuario,
                                                      int.Parse(fila["CodigoDeTransaccion"].ToString()),
                                                      int.Parse(fila["NumeroUnicoDeTransaccion"].ToString()),
                                                      int.Parse(fila["numeroDecliente"].ToString()),
                                                      int.Parse(fila["NumeroDeFactura"].ToString()),
                                                      float.Parse(fila["MontoTotal"].ToString()),
                                                      float.Parse(fila["PorcentajePagado"].ToString()),
                                                      int.Parse(fila["MesFacturado"].ToString()),
                                                      fila["LecturaAnterior"].ToString(),
                                                      fila["LecturaActual"].ToString(),
                                                      int.Parse(fila["ConsumoMetrosCubicos"].ToString()),
                                                      int.Parse(fila["Medidor"].ToString()));
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    //TextBox_log.AppendText(" Error en proc enviar_pago_asp" + ex.Message + vl_enter);
                    p_generar_log(" Error en proc enviar_pago_asp" + ex.Message);
                }
            }
            catch
            {
                //TextBox_log.AppendText(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro" + vl_enter);
                p_generar_log(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro ");
            }
            p_semafaro(verde);
            act_peticion_como_enviada(pa_secuencia);
        }
        //------------------------------------------------------
        private void enviar_consultarmonto_porcliente_asp(int pa_secuencia, string pa_usuario, string pa_agencia, string pa_operacion, int pa_numero_cliente_asp)
        {
            //TextBox_log.AppendText(DateTime.Now.ToString() + " Iniciando Operacion => Consulta de Monto por No. cliente" + vl_enter);
            //TextBox_log.AppendText("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia + vl_enter);
            p_generar_log(DateTime.Now.ToString() + " Iniciando Operacion => Consulta de Monto por No. cliente");
            p_generar_log("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia);
            DataSet ds_respuesta;
            try
            {
                ds_respuesta = ws_asp.ConsultarMontoPorNumCliente(textBox_usuario_asp.Text, textBox_contrasena_asp.Text, pa_numero_cliente_asp);
                //TextBox_log.AppendText("trama enviada : NoCliente: " + pa_numero_cliente_asp.ToString() + vl_enter);
                p_generar_log("trama enviada : NoCliente: " + pa_numero_cliente_asp.ToString());
                try
                {
                    string xmlDS = ds_respuesta.GetXml();
                    DataTable miTabla = ds_respuesta.Tables[0];
                    //TextBox_log.AppendText(xmlDS + vl_enter);
                    p_generar_log(xmlDS);
                    foreach (DataRow fila in miTabla.Rows)
                    {
                        actualizar_respuesta_consulta_monto(int.Parse(pa_secuencia.ToString()),
                                                            int.Parse(fila["CodigoDeEstado"].ToString()),
                                                            int.Parse(fila["NumeroDeCliente"].ToString()),
                                                            fila["NumeroDeFactura"].ToString(),
                                                            fila["Nombre"].ToString(),
                                                            fila["Dirección"].ToString(),
                                                            fila["NumeroTelefono"].ToString(),
                                                            float.Parse(fila["MontoTotal"].ToString()));
                    }
                }
                catch (Exception ex)
                {
                    //TextBox_log.AppendText(" Error en proc enviar_consulta_asp :" + ex.Message + vl_enter);
                    p_generar_log(" Error en proc enviar_consulta_asp :" + ex.Message);
                }
            }
            catch
            {
                //TextBox_log.AppendText(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro" + vl_enter);
                p_generar_log(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro");
            }
            p_semafaro(verde);
            act_peticion_como_enviada(pa_secuencia);
        }
        //------------------------------------------------------
        private void enviar_consulta_gral_asp(int pa_secuencia, string pa_usuario, string pa_agencia, string pa_operacion, int pa_numero_cliente_asp)
        {
            //TextBox_log.AppendText(DateTime.Now.ToString() + " Iniciando Operacion => Consulta Informacion General " + vl_enter);
            //TextBox_log.AppendText("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia + vl_enter);

            p_generar_log(DateTime.Now.ToString() + " Iniciando Operacion => Consulta Informacion General ");
            p_generar_log("Secuencia >= " + pa_secuencia.ToString() + " Usuario/Agencia >= " + pa_usuario + " / " + pa_agencia);

            DataSet ds_respuesta;
            try
            {
                //TextBox_log.AppendText("trama enviada : NoCliente : " + pa_numero_cliente_asp.ToString() + vl_enter);
                p_generar_log("trama enviada : NoCliente : " + pa_numero_cliente_asp.ToString());
                ds_respuesta = ws_asp.InformacionGeneralClientePorNumeroCliente(textBox_usuario_asp.Text, textBox_contrasena_asp.Text, pa_numero_cliente_asp);
                try
                {
                    string xmlDS = ds_respuesta.GetXml();
                    DataTable miTabla = ds_respuesta.Tables[0];
                    //TextBox_log.AppendText(xmlDS + vl_enter);
                    p_generar_log(xmlDS);

                    foreach (DataRow fila in miTabla.Rows)
                    {
                        actualizar_respuesta_consulta_gral_asp(int.Parse(pa_secuencia.ToString()),
                                                      int.Parse(fila["NumeroDeCuenta"].ToString()),
                                                      int.Parse(fila["NumeroDeMedidor"].ToString()),
                                                      fila["NumeroFacturaUltima"].ToString(),
                                                      fila["NombreCliente"].ToString(),
                                                      fila["Dirección"].ToString(),
                                                      fila["NumeroTelefono"].ToString(),
                                                      fila["DiaMesAñoFacturado"].ToString(),
                                                      fila["LecturaAnterio"].ToString(),
                                                      fila["LecturaActual"].ToString(),
                                                      fila["Consumo"].ToString(),
                                                      fila["FechaDeCorteUltima"].ToString(),
                                                      fila["NumeroLetraVencidaUltima"].ToString(),
                                                      fila["FechaUltimaLetraVencida"].ToString(),
                                                      float.Parse(fila["SaldoPorServicios"].ToString()),
                                                      float.Parse(fila["SaldoPorCorte"].ToString()),
                                                      float.Parse(fila["SaldoPorMulta"].ToString()),
                                                      float.Parse(fila["SaldoLetras"].ToString()),
                                                      float.Parse(fila["SaldoDIMA"].ToString()),
                                                      float.Parse(fila["MontoTotal"].ToString()));

                    }
                }
                catch (Exception ex)
                {
                    //TextBox_log.AppendText(" Error en proc enviar_consulta_asp :" + ex.Message + vl_enter);
                    p_generar_log(" Error en proc enviar_consulta_asp :" + ex.Message);
                }
            }
            catch
            {
                //TextBox_log.AppendText(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro" + vl_enter);
                p_generar_log(DateTime.Now.ToString() + " Ha occurido un error de comunicación con el WebServices de Aguas de San Pedro");
            }
        }
        //---------------------------------------ACTUALIZACIONES DE LOS ENVIOS EN AV_ASP_ENVIOS-------------------------------------------------------
        //---------------------------------------------------------------------------------------------------------------------------------
        private void actualizar_respuesta_reversion(int pa_secuencia,
                                                    int pa_codigo_estado,
                                                    int pa_numero_cliente,
                                                    string pa_numero_factura,
                                                    float pa_monto_total)
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                conn.Open();
                string sql = "UPDATE av_asp_envios set ";
                sql = sql + "        enviado_b='S',";
                sql = sql + "        codigo_transaccion  =:p_codigo_transaccion,"; //es lo mismo que codigodeestado
                sql = sql + "        numero_cliente      =:p_numero_cliente,";
                sql = sql + "        numero_facturaultima=:p_numero_factura,";
                sql = sql + "        monto_pagar         =:p_monto_total";
                sql = sql + "  where enviado_b is not null ";
                sql = sql + "    and secuencia=:p_sec";
                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_codigo_transaccion = new OracleParameter("p_codigo_transaccion", OracleType.Int32);
                cmd.Parameters.Add(p_codigo_transaccion);
                p_codigo_transaccion.Direction = ParameterDirection.Input;
                p_codigo_transaccion.Value = pa_codigo_estado;

                OracleParameter p_numero_cliente = new OracleParameter("p_numero_cliente", OracleType.Int32);
                cmd.Parameters.Add(p_numero_cliente);
                p_numero_cliente.Direction = ParameterDirection.Input;
                p_numero_cliente.Value = pa_numero_cliente;

                OracleParameter p_numero_factura = new OracleParameter("p_numero_factura", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_numero_factura);
                p_numero_factura.Direction = ParameterDirection.Input;
                p_numero_factura.Value = pa_numero_factura;

                OracleParameter p_monto_total = new OracleParameter("p_monto_total", OracleType.Number);
                cmd.Parameters.Add(p_monto_total);
                p_monto_total.Direction = ParameterDirection.Input;
                p_monto_total.Value = pa_monto_total;


                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;


                OracleDataReader dr = cmd.ExecuteReader();

                dr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText(" Error en proc actualizar_respuesta_reversion :" + ex.Message + vl_enter);
                p_generar_log(" Error en proc actualizar_respuesta_reversion :" + ex.Message);
            }
        }
        //--------------------------------------------------------------------------------------------------------------------------------------------
        private void actualizar_respuesta_consulta_gral_asp(int pa_secuencia,
                                                   int pa_numero_cuenta,
                                                   int pa_numero_medidor,
                                                   string pa_numero_facturaultima,
                                                   string pa_nombre_cliente,
                                                   string pa_direccion,
                                                   string pa_numerotelefono,
                                                   string pa_fechafacturacion,
                                                   string pa_lecturaanterior,
                                                   string pa_lecturaactual,
                                                   string pa_consumo,
                                                   string pa_fecha_ultimacorte,
                                                   string pa_numero_letravencida,
                                                   string pa_fecha_ultimaletravencida,
                                                   float pa_saldos_porservicios,
                                                   float pa_saldo_porcorte,
                                                   float pa_saldo_pormulta,
                                                   float pa_saldo_letras,
                                                   float pa_saldo_dima,
                                                   float pa_saldo_total)
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                conn.Open();
                string sql = "UPDATE av_asp_envios set ";
                sql = sql + "        enviado_b='S',";
                sql = sql + "        numero_cuenta=:p_numero_cuenta,";
                sql = sql + "        numero_medidor=:p_numero_medidor,";
                sql = sql + "        numero_facturaultima=:p_numero_facturaultima,";
                sql = sql + "        nombre_cliente=:p_nombre_cliente,";
                sql = sql + "        direccion=:p_direccion, ";
                sql = sql + "        numero_telefono=:p_numero_telefono, ";
                sql = sql + "        fecha_facturacion=:p_fechafacturacion, ";
                sql = sql + "        lectura_anterior=:p_lecturaanterior, ";
                sql = sql + "        lectura_actual=:p_lecturaactual, ";
                sql = sql + "        consumo=:p_consumo, ";
                sql = sql + "        fecha_ultimacorte=:p_fecha_ultimacorte, ";
                sql = sql + "        numero_letravencida=:p_numero_letravencida, ";
                sql = sql + "        fecha_ultimaletravencida=:p_fecha_ultimaletravencida, ";
                sql = sql + "        saldo_porservicio=:p_saldo_porservicios, ";
                sql = sql + "        saldo_porcorte=:p_saldo_porcorte, ";
                sql = sql + "        saldo_pormulta=:p_saldo_pormulta, ";
                sql = sql + "        saldo_letras=:p_saldo_letras, ";
                sql = sql + "        saldo_DIMA=:p_saldo_dima, ";
                sql = sql + "        saldo_total=:p_saldo_total ";
                sql = sql + "  where enviado_b='N' ";
                sql = sql + "    and secuencia=:p_sec";
                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_numero_cuenta = new OracleParameter("p_numero_cuenta", OracleType.Int32);
                cmd.Parameters.Add(p_numero_cuenta);
                p_numero_cuenta.Direction = ParameterDirection.Input;
                p_numero_cuenta.Value = pa_numero_cuenta;

                OracleParameter p_numero_medidor = new OracleParameter("p_numero_medidor", OracleType.Int32);
                cmd.Parameters.Add(p_numero_medidor);
                p_numero_medidor.Direction = ParameterDirection.Input;
                p_numero_medidor.Value = pa_numero_medidor;

                OracleParameter p_numero_facturaultima = new OracleParameter("p_numero_facturaultima", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_numero_facturaultima);
                p_numero_facturaultima.Direction = ParameterDirection.Input;
                p_numero_facturaultima.Value = pa_numero_facturaultima;

                OracleParameter p_nombre_cliente = new OracleParameter("p_nombre_cliente", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_nombre_cliente);
                p_nombre_cliente.Direction = ParameterDirection.Input;
                p_nombre_cliente.Value = pa_nombre_cliente;

                OracleParameter p_direccion = new OracleParameter("p_direccion", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_direccion);
                p_direccion.Direction = ParameterDirection.Input;
                p_direccion.Value = pa_direccion;

                OracleParameter p_numero_telefono = new OracleParameter("p_numero_telefono", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_numero_telefono);
                p_numero_telefono.Direction = ParameterDirection.Input;
                p_numero_telefono.Value = pa_numerotelefono;

                OracleParameter p_fechafacturacion = new OracleParameter("p_fechafacturacion", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_fechafacturacion);
                p_fechafacturacion.Direction = ParameterDirection.Input;
                p_fechafacturacion.Value = pa_fechafacturacion;

                OracleParameter p_lecturaanterior = new OracleParameter("p_lecturaanterior", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_lecturaanterior);
                p_lecturaanterior.Direction = ParameterDirection.Input;
                p_lecturaanterior.Value = pa_lecturaanterior;

                OracleParameter p_lecturaactual = new OracleParameter("p_lecturaactual", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_lecturaactual);
                p_lecturaactual.Direction = ParameterDirection.Input;
                p_lecturaactual.Value = pa_lecturaactual;

                OracleParameter p_consumo = new OracleParameter("p_consumo", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_consumo);
                p_consumo.Direction = ParameterDirection.Input;
                p_consumo.Value = pa_consumo;

                OracleParameter p_fecha_ultimacorte = new OracleParameter("p_fecha_ultimacorte", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_fecha_ultimacorte);
                p_fecha_ultimacorte.Direction = ParameterDirection.Input;
                p_fecha_ultimacorte.Value = pa_fecha_ultimacorte;

                OracleParameter p_numero_letravencida = new OracleParameter("p_numero_letravencida", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_numero_letravencida);
                p_numero_letravencida.Direction = ParameterDirection.Input;
                p_numero_letravencida.Value = pa_numero_letravencida;

                OracleParameter p_fecha_ultimaletravencida = new OracleParameter("p_fecha_ultimaletravencida", OracleType.Number);
                cmd.Parameters.Add(p_fecha_ultimaletravencida);
                p_fecha_ultimaletravencida.Direction = ParameterDirection.Input;
                p_fecha_ultimaletravencida.Value = pa_fecha_ultimaletravencida;

                OracleParameter p_saldo_porservicios = new OracleParameter("p_saldo_porservicios", OracleType.Number);
                cmd.Parameters.Add(p_saldo_porservicios);
                p_saldo_porservicios.Direction = ParameterDirection.Input;
                p_saldo_porservicios.Value = pa_saldos_porservicios;

                OracleParameter p_saldo_porcorte = new OracleParameter("p_saldo_porcorte", OracleType.Number);
                cmd.Parameters.Add(p_saldo_porcorte);
                p_saldo_porcorte.Direction = ParameterDirection.Input;
                p_saldo_porcorte.Value = pa_saldo_porcorte;

                OracleParameter p_saldo_pormulta = new OracleParameter("p_saldo_pormulta", OracleType.Number);
                cmd.Parameters.Add(p_saldo_pormulta);
                p_saldo_pormulta.Direction = ParameterDirection.Input;
                p_saldo_pormulta.Value = pa_saldo_pormulta;

                OracleParameter p_saldo_letras = new OracleParameter("p_saldo_letras", OracleType.Number);
                cmd.Parameters.Add(p_saldo_letras);
                p_saldo_letras.Direction = ParameterDirection.Input;
                p_saldo_letras.Value = pa_saldo_pormulta;

                OracleParameter p_saldo_dima = new OracleParameter("p_saldo_dima", OracleType.Number);
                cmd.Parameters.Add(p_saldo_dima);
                p_saldo_dima.Direction = ParameterDirection.Input;
                p_saldo_dima.Value = pa_saldo_pormulta;

                OracleParameter p_saldo_total = new OracleParameter("p_saldo_total", OracleType.Number);
                cmd.Parameters.Add(p_saldo_total);
                p_saldo_total.Direction = ParameterDirection.Input;
                p_saldo_total.Value = pa_saldo_total;


                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleDataReader dr = cmd.ExecuteReader();

                dr.Close();

                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText(" Error en proc actualizar_respuesta_consulta :" + ex.Message + vl_enter);
                p_generar_log(" Error en proc actualizar_respuesta_consulta :" + ex.Message);
            }
        }
        //---------------------------------------------------------------------------------------------------------------------------------
        private void actualizar_respuesta_consulta_monto(int pa_secuencia,
                                                         int pa_codigo_estado,
                                                         int pa_numero_cliente,
                                                         string pa_numero_factura,
                                                         string pa_nombre_cliente,
                                                         string pa_direccion,
                                                         string pa_numerotelefono,
                                                         float pa_saldo_total)
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                conn.Open();
                string sql = "UPDATE av_asp_envios set ";
                sql = sql + "        enviado_b='S',";
                sql = sql + "        codigo_transaccion  =:p_codigo_transaccion,"; //es lo mismo que codigodeestado
                sql = sql + "        numero_cliente      =:p_numero_cliente,";
                sql = sql + "        numero_facturaultima=:p_numero_factura,";
                sql = sql + "        nombre_cliente      =:p_nombre_cliente,";
                sql = sql + "        direccion           =:p_direccion, ";
                sql = sql + "        numero_telefono     =:p_numero_telefono, ";
                sql = sql + "        saldo_total         =:p_saldo_total ";
                sql = sql + "  where enviado_b is not null ";
                sql = sql + "    and secuencia=:p_sec";
                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_codigo_transaccion = new OracleParameter("p_codigo_transaccion", OracleType.Int32);
                cmd.Parameters.Add(p_codigo_transaccion);
                p_codigo_transaccion.Direction = ParameterDirection.Input;
                p_codigo_transaccion.Value = pa_codigo_estado;

                OracleParameter p_numero_cliente = new OracleParameter("p_numero_cliente", OracleType.Int32);
                cmd.Parameters.Add(p_numero_cliente);
                p_numero_cliente.Direction = ParameterDirection.Input;
                p_numero_cliente.Value = pa_numero_cliente;

                OracleParameter p_numero_factura = new OracleParameter("p_numero_factura", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_numero_factura);
                p_numero_factura.Direction = ParameterDirection.Input;
                p_numero_factura.Value = pa_numero_factura;

                OracleParameter p_nombre_cliente = new OracleParameter("p_nombre_cliente", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_nombre_cliente);
                p_nombre_cliente.Direction = ParameterDirection.Input;
                p_nombre_cliente.Value = pa_nombre_cliente;

                OracleParameter p_direccion = new OracleParameter("p_direccion", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_direccion);
                p_direccion.Direction = ParameterDirection.Input;
                p_direccion.Value = pa_direccion;

                OracleParameter p_numero_telefono = new OracleParameter("p_numero_telefono", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_numero_telefono);
                p_numero_telefono.Direction = ParameterDirection.Input;
                p_numero_telefono.Value = pa_numerotelefono;


                OracleParameter p_saldo_total = new OracleParameter("p_saldo_total", OracleType.Number);
                cmd.Parameters.Add(p_saldo_total);
                p_saldo_total.Direction = ParameterDirection.Input;
                p_saldo_total.Value = pa_saldo_total;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;


                OracleDataReader dr = cmd.ExecuteReader();

                dr.Close();

                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText(" Error en proc actualizar_respuesta_consulta_monto :" + ex.Message + vl_enter);
                p_generar_log(" Error en proc actualizar_respuesta_consulta_monto :" + ex.Message);
            }
        }
        //----------------------------------------------------------------------------------        
        private void actualizar_respuesta_pago(int pa_secuencia,
                                               int pa_codigo_transaccion,
                                               int pa_unico_transaccion,
                                               int pa_numero_cliente,
                                               int pa_numero_factura,
                                               float pa_monto_total,
                                               float pa_porcentaje_pagado,
                                               int pa_mes_facturado,
                                               string pa_lecturaanterior,
                                               string pa_lecturaactual,
                                               int pa_consumo,
                                               int pa_medidor)
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                conn.Open();
                string sql = "UPDATE av_asp_envios set ";
                sql = sql + "        enviado_b='S',";
                sql = sql + "        numero_medidor=:p_numero_medidor,";
                sql = sql + "        lectura_anterior=:p_lecturaanterior, ";
                sql = sql + "        lectura_actual=:p_lecturaactual, ";
                sql = sql + "        codigo_transaccion=:p_codigo_transaccion, ";
                sql = sql + "        consumo=:p_consumo ";
                sql = sql + "  where enviado_b='N' ";
                sql = sql + "    and secuencia=:p_sec";
                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;



                OracleParameter p_numero_medidor = new OracleParameter("p_numero_medidor", OracleType.Int32);
                cmd.Parameters.Add(p_numero_medidor);
                p_numero_medidor.Direction = ParameterDirection.Input;
                p_numero_medidor.Value = pa_medidor;

                OracleParameter p_codigo_transaccion = new OracleParameter("p_codigo_transaccion", OracleType.Int32);
                cmd.Parameters.Add(p_codigo_transaccion);
                p_codigo_transaccion.Direction = ParameterDirection.Input;
                p_codigo_transaccion.Value = pa_codigo_transaccion;

                OracleParameter p_lecturaanterior = new OracleParameter("p_lecturaanterior", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_lecturaanterior);
                p_lecturaanterior.Direction = ParameterDirection.Input;
                p_lecturaanterior.Value = pa_lecturaanterior;

                OracleParameter p_lecturaactual = new OracleParameter("p_lecturaactual", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_lecturaactual);
                p_lecturaactual.Direction = ParameterDirection.Input;
                p_lecturaactual.Value = pa_lecturaactual;

                OracleParameter p_consumo = new OracleParameter("p_consumo", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_consumo);
                p_consumo.Direction = ParameterDirection.Input;
                p_consumo.Value = pa_consumo;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleDataReader dr = cmd.ExecuteReader();

                dr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText(" Error en proce actualizar_respuesta_pago :" + ex.Message + vl_enter);
                p_generar_log(" Error en proce actualizar_respuesta_pago :" + ex.Message);
            }
        }
        //------------------------------------------------------------------------------------
        private void Insertas_pago_asp(int pa_secuencia,
                                              int pa_secuencia_movimiento_caja,
                                              string pa_agencia,
                                              DateTime pa_fecha_agencia,
                                              string pa_usuario,
                                              int pa_codigo_transaccion,
                                              int pa_numero_unico_transaccion,
                                              int pa_numero_cliente,
                                              int pa_numero_factura,
                                              float pa_monto_total,
                                              float pa_porcentaje_pagado,
                                              int pa_mes_facturado,
                                              string pa_lecturaanterior,
                                              string pa_lecturaactual,
                                              int pa_consumo,
                                              int pa_medidor)
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                conn.Open();

                string sql = "INSERT INTO av_pagos_asp (secuencia,secuencia_movimiento_caja,codigo_agencia,usuario,fecha,codigo_transaccion,numero_transaccion,numero_cliente, ";
                sql = sql + "       numero_factura,monto_total,porcentaje_pagado, mes_facturado,lectura_anterior,lectura_actual,consumo,medidor )";
                sql = sql + "   VALUES (:p_sec,:p_secuencia_movimiento_caja,:p_agencia,:p_usuario,:p_fecha_agencia,:p_codigo_transaccion,:p_numero_transaccion,:p_numero_cliente,:p_numero_factura, ";
                sql = sql + "       :p_monto_total,:p_porcentaje_pagado,:p_mes_facturado,:p_lecturaanterior,:p_lecturaactual,:p_consumo,:p_medidor )";

                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleParameter p_secuencia_movimiento_caja = new OracleParameter("p_secuencia_movimiento_caja", OracleType.Int32);
                cmd.Parameters.Add(p_secuencia_movimiento_caja);
                p_secuencia_movimiento_caja.Direction = ParameterDirection.Input;
                p_secuencia_movimiento_caja.Value = pa_secuencia_movimiento_caja;

                OracleParameter p_agencia = new OracleParameter("p_agencia", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_agencia);
                p_agencia.Direction = ParameterDirection.Input;
                p_agencia.Value = pa_agencia;

                OracleParameter p_fecha_agencia = new OracleParameter("p_fecha_agencia", OracleType.DateTime);
                cmd.Parameters.Add(p_fecha_agencia);
                p_fecha_agencia.Direction = ParameterDirection.Input;
                p_fecha_agencia.Value = pa_fecha_agencia;

                OracleParameter p_usuario = new OracleParameter("p_usuario", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_usuario);
                p_usuario.Direction = ParameterDirection.Input;
                p_usuario.Value = pa_usuario;

                OracleParameter p_codigo_transaccion = new OracleParameter("p_codigo_transaccion", OracleType.Int32);
                cmd.Parameters.Add(p_codigo_transaccion);
                p_codigo_transaccion.Direction = ParameterDirection.Input;
                p_codigo_transaccion.Value = pa_codigo_transaccion;


                OracleParameter p_numero_transaccion = new OracleParameter("p_numero_transaccion", OracleType.Int32);
                cmd.Parameters.Add(p_numero_transaccion);
                p_numero_transaccion.Direction = ParameterDirection.Input;
                p_numero_transaccion.Value = pa_numero_unico_transaccion;

                OracleParameter p_numero_cliente = new OracleParameter("p_numero_cliente", OracleType.Int32);
                cmd.Parameters.Add(p_numero_cliente);
                p_numero_cliente.Direction = ParameterDirection.Input;
                p_numero_cliente.Value = pa_numero_cliente;

                OracleParameter p_numero_factura = new OracleParameter("p_numero_factura", OracleType.Int32);
                cmd.Parameters.Add(p_numero_factura);
                p_numero_factura.Direction = ParameterDirection.Input;
                p_numero_factura.Value = pa_numero_factura;

                OracleParameter p_monto_total = new OracleParameter("p_monto_total", OracleType.Number);
                cmd.Parameters.Add(p_monto_total);
                p_monto_total.Direction = ParameterDirection.Input;
                p_monto_total.Value = pa_monto_total;

                OracleParameter p_porcentaje_pagado = new OracleParameter("p_porcentaje_pagado", OracleType.Number);
                cmd.Parameters.Add(p_porcentaje_pagado);
                p_porcentaje_pagado.Direction = ParameterDirection.Input;
                p_porcentaje_pagado.Value = pa_porcentaje_pagado;

                OracleParameter p_mes_facturado = new OracleParameter("p_mes_facturado", OracleType.Int32);
                cmd.Parameters.Add(p_mes_facturado);
                p_mes_facturado.Direction = ParameterDirection.Input;
                p_mes_facturado.Value = pa_mes_facturado;

                OracleParameter p_lecturaanterior = new OracleParameter("p_lecturaanterior", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_lecturaanterior);
                p_lecturaanterior.Direction = ParameterDirection.Input;
                p_lecturaanterior.Value = pa_lecturaanterior;

                OracleParameter p_lecturaactual = new OracleParameter("p_lecturaactual", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_lecturaactual);
                p_lecturaactual.Direction = ParameterDirection.Input;
                p_lecturaactual.Value = pa_lecturaactual;

                OracleParameter p_consumo = new OracleParameter("p_consumo", OracleType.VarChar, 50);
                cmd.Parameters.Add(p_consumo);
                p_consumo.Direction = ParameterDirection.Input;
                p_consumo.Value = pa_consumo;

                OracleParameter p_medidor = new OracleParameter("p_medidor", OracleType.Int32);
                cmd.Parameters.Add(p_medidor);
                p_medidor.Direction = ParameterDirection.Input;
                p_medidor.Value = pa_medidor;

                OracleDataReader dr = cmd.ExecuteReader();

                dr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText(" Error en proce Insertas_pago_asp :" + ex.Message + vl_enter);
                p_generar_log(" Error en proce Insertas_pago_asp :" + ex.Message);
            }
        }
        //--------------------------------------------------------------------------------------
        private void p_expirar_petenciones_viejas()
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                if (conn.State.ToString().ToUpper() == "CLOSED")
                {
                    conn.Open();
                }
                string sql = @"UPDATE av_asp_envios set 
                                     expirada_b='S'
                              where enviado_b='N' and expirada_b='N'";

                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText(DateTime.Now.ToString() + " Transacciones viejas expiradas..");
                p_generar_log(DateTime.Now.ToString() + " Transacciones viejas expiradas..");
                
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                //TextBox_log.AppendText("Error en p_expirar_petenciones_viejas() : " + ex.Message);
                p_generar_log("Error en p_expirar_petenciones_viejas() : " + ex.Message);

            }
        }
        //
        private void act_peticion_como_enviada(int pa_secuencia)
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                string sql = @"UPDATE av_asp_envios set 
                                      enviado_b  ='S'
                               where secuencia=:p_sec";

                OracleCommand cmd = new OracleCommand(sql, conn);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;
                OracleDataReader dr = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                p_generar_log("Error en act_peticion_como_enviada : " + ex.Message);

            }
        }
        //---------------------------------------------------------------------------------------------------------//
        private void establecer_conexion()
        {
            string string_db;
            p_obtener_string_conexion(out string_db);
            OracleConnection conn = new OracleConnection(string_db);
            conn.ConnectionString = string_db;
        }
        //------------------------------------------------------
        private void p_obtener_string_conexion(out string pa_string)
        {
            string vl_string = "Data Source=" + textBox_service_name.Text + ";Persist Security Info=True;User ID=" + textBox_usuario_oracle.Text + ";Password=" + textBox_contrasena_oracle.Text;
            pa_string = vl_string;
        }
        //-----------------------------------------------------------
        private void dataset_to_file_csv(DataSet ds, String path)
        {
            String[] texto;
            texto = new String[ds.Tables[0].Rows.Count + 1];
            //Rellenamos la cabecera del fichero
            texto[0] = String.Empty;
            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            {
                texto[0] += ds.Tables[0].Columns[i].ColumnName + ";";
            }
            //Rellenamos el detalle del fichero
            String linea;
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                linea = String.Empty;
                for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                {
                    linea += ds.Tables[0].Rows[i][j].ToString() + ";";
                }
                texto[i + 1] = linea;
            }
            File.WriteAllLines(path + ".csv", texto);
        }
        //-----------------------------------------------------------
        //private void Log_to_file()
        //{

        //    string vl_file = @"c:\asp\logs\trace_" + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString() + ".log";
        //    string fic = vl_file;
        //    string texto = TextBox_log.Text;

        //    System.IO.StreamWriter sw = new System.IO.StreamWriter(fic);
        //    sw.WriteLine(texto);
        //    sw.Close();
        //}
        //------------------------------------------------------
        public string LocalIPAddress()
        {
            IPHostEntry host;
            string localIP = "";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    localIP = ip.ToString();
                }
            }
            return localIP;
        }
        //------------------------------------------------------
        private void p_recuperar_configuracion()
        {
            try //Si el archivo *.xml no existe
            {
                try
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
                    textBox_usuario_proxy.Text = r.ReadElementString();
                    textBox_contrasena_proxy.Text = r.ReadElementString();
                    textBox_urlproxy.Text = r.ReadElementString();
                    r.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se encontró el archivo de configuración del Inteface de Aguas de San Pedro", "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //------------------------------------------------------
        private void opacidad(object sender, EventArgs e)
        {
            int vl_diez = 0;
            int vl_o = 10;
            for (int x = 0; x <= 100000; x++)
            {
                if (vl_diez >= 10000)
                {
                    vl_diez = 0;
                    this.Opacity = vl_o;
                    vl_o = vl_o + 10;
                }
                else
                {
                    vl_diez++;
                }
            }
        }
        //-----------------------------------------------------------------
        private void button_configuracion_Click(object sender, EventArgs e)
        {
            asp_configuracion form = new asp_configuracion();
            form.ShowDialog(); //Formulario modal
        }
        //------------------------------------------------------------------
        private void button_about_Click(object sender, EventArgs e)
        {
            asp_AboutBox form = new asp_AboutBox();
            form.ShowDialog(); //Formulario modal
        }
        //------------------------------------------------------
        private void p_semafaro(bool pa_color)
        {
            if (pa_color == verde)
            {
                vl_semafaro = verde;                
            }
            if (pa_color == rojo)
            {
                vl_semafaro = rojo;                
            }
        }
        //-------------------------------------------------------
        private void p_generar_log(string pa_texto)
        {
            string vl_file = Application.StartupPath + "\\logs\\" + "ASP_" + DateTime.Now.ToString("ddMMyyyy") + ".trc";
            TextBox_log.AppendText(pa_texto + vl_enter);
            TextBox_log.SelectionStart = TextBox_log.Text.Length;
            TextBox_log.ScrollToCaret();
            TextBox_log.Refresh();
            if (File.Exists(vl_file))
            {
                StreamWriter sw;
                sw = File.AppendText(vl_file);
                sw.WriteLine(pa_texto);
                sw.Close();
            }
            else
            {
                StreamWriter sw = new StreamWriter(vl_file);
                sw.Close();
                sw.Dispose();
                sw = File.AppendText(vl_file);
                sw.WriteLine(pa_texto);
                sw.Close();
            }
        }
    }
}
