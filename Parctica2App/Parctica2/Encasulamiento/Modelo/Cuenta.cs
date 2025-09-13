using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parctica2.Encasulamiento.Modelo
{
    public class Cuenta
    {
        private double saldo;

        public double Saldo
        {
            get { return saldo; }
            set { saldo = value; }
        }

        private void Despositar(double monto)
        {
            Saldo += monto;
            MessageBox.Show("Desposito realizado con exito");
        }

        private void Retirar(double monto)
        {
            if (monto <= Saldo)
            {
                Saldo -= monto;
                MessageBox.Show("Retiro realizado con exito");
            }
            else
            {
                MessageBox.Show("Salso insuficiente");
            }
        }

        public void RealizarDepositar(double monto)
        {
            Despositar(monto);
        }

        public void RealizarRetiro(double monto) 
        {
            Retirar(monto);
        }

        public void SaldoActual()
        {
            MessageBox.Show($"Su saldo actual es de {Saldo}");
        }


    } 
}
