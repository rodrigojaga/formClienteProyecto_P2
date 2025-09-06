using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace formClienteProyecto
{
    public class comunicacion
    {

        public void unionServidor()
        {
            carrito miCarrito = new carrito();

            try
            {
                // Dirección IP y puerto del servidor
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Loopback, 5000);

                // Crear socket TCP
                Socket cliente = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                cliente.Connect(endPoint);
                Console.WriteLine("Conectado al servidor.");

                // Enviar mensaje al servidor
                miCarrito.elegirMetodoPago(new pagarTarjetaCredito());
                string mensaje = miCarrito.hacerCompra(150.75);
                byte[] datos = Encoding.UTF8.GetBytes(mensaje);
                cliente.Send(datos);

                // Recibir respuesta
                byte[] buffer = new byte[1024];
                int recibido = cliente.Receive(buffer);
                string respuesta = Encoding.UTF8.GetString(buffer, 0, recibido);
                Console.WriteLine("Servidor dice: " + respuesta);

                cliente.Shutdown(SocketShutdown.Both);
                cliente.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

    }
}
