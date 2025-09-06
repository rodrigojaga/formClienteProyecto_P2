using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace formClienteProyecto
{
    public partial class Form1 : Form
    {
        int total = 0;
        
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Loopback, 5000);

        
        Socket cliente = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);


        public Form1()
        {
            InitializeComponent();

            preUse();


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string mensaje = txtSalida.Text;
            mensaje += " Q2500 - PC\r\n";
            txtSalida.Text = mensaje;
            total += 2500;

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            string mensaje = txtSalida.Text;
            mensaje += " Q500 - MOUSE\r\n";
            txtSalida.Text = mensaje;
            total += 500;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string mensaje = txtSalida.Text;
            mensaje += " Q85999 - SERVIDOR DELL\r\n";
            txtSalida.Text = mensaje;
            total += 85999;
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            comunicacion();

        }

        private void comunicacion()
        {
            carrito canasta = new carrito();

            try
            {
                // seleccionar método de pago
                object seleccion = comboBox1.SelectedItem;
                ETipoPagos pagoSelec = (ETipoPagos)seleccion;

                switch (pagoSelec)
                {
                    case ETipoPagos.CREDITO:
                        canasta.elegirMetodoPago(new pagarTarjetaCredito());
                        break;
                    case ETipoPagos.DEBITO:
                        canasta.elegirMetodoPago(new pagarTarjetaDebito());
                        break;
                    case ETipoPagos.CHEQUE:
                        canasta.elegirMetodoPago(new pagarCheque());
                        break;
                    case ETipoPagos.EFECTIVO:
                        canasta.elegirMetodoPago(new pagarEfectivo());
                        break;
                }

                string mensaje = "COMPRA_FINAL:" + canasta.hacerCompra(total);
                byte[] datos = Encoding.UTF8.GetBytes(mensaje);
                cliente.Send(datos);

                byte[] buffer = new byte[1024];
                int recibido = cliente.Receive(buffer);
                string respuesta = Encoding.UTF8.GetString(buffer, 0, recibido);
                txtSalida.Text = "Servidor dice: " + respuesta;

                
                cliente.Shutdown(SocketShutdown.Both);
                cliente.Close();
            }
            catch (Exception ex)
            {
                txtSalida.Text = "Error: " + ex.Message;
            }
        }

        private void preUse()
        {
            //foreach (ETipoPagos tPago in Enum.GetValues(typeof(ETipoPagos)))
            //{
            //    // Convertir el valor a una cadena y añadirlo al ComboBox.
            //    comboBox1.Items.Add(tPago.ToString());
            //}

            txtSalida.Height = 300;
            txtSalida.Multiline = true;
            txtSalida.ScrollBars = ScrollBars.Vertical;
            txtSalida.ReadOnly = true;

            comboBox1.DataSource = Enum.GetValues(typeof(ETipoPagos));
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!cliente.Connected)
                {
                    cliente.Connect(endPoint); 
                }

                string mensaje = $"Cambio de método de pago {comboBox1.SelectedItem}";
                byte[] datos = Encoding.UTF8.GetBytes(mensaje);
                cliente.Send(datos);
            }
            catch (Exception ex)
            {
                txtSalida.Text = "Error: " + ex.Message;
            }
        }
    }
}
