using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace formClienteProyecto
{
    public class pagarTarjetaCredito : IPago
    {
        public string pagar(double monto)
        {
            return $"Se hizo un pago de Q{monto} con tarjeta ";
        }
    }

    public class pagarTarjetaDebito : IPago
    {
        public string pagar(double monto)
        {
            return $"Se hizo un pago de Q{monto} con tarjeta de debito";
        }
    }

    public class pagarEfectivo : IPago
    {
        public string pagar(double monto)
        {
            return $"Se hizo un pago de Q{monto} en efectivo";
        }
    }

    public class pagarCheque : IPago
    {
        public string pagar(double monto)
        {
            return $"Se hizo un pago de Q{monto} con cheque";
        }
    }

    public class carrito
    {

        private IPago metodoPago;

        public void elegirMetodoPago(IPago metodoPago)
        {
            this.metodoPago = metodoPago;
        }

        public string hacerCompra(double monto)
        {
            if (metodoPago == null)
            {
                return ("No se ha seleccionado un método de pago.");
            }

            string resultado = metodoPago.pagar(monto);
            return (resultado);

        }

    }
}
