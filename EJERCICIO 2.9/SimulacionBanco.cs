using System;
using System.Collections.Generic;
using System.Threading;

namespace EJERCICIO_SIMULACION_BANCO
{
  
    public class SimulacionBanco
    {
        private Queue<string> filaDeClientes = new Queue<string>();

        public void AbrirBanco(int totalClientes)
        {
           
            LlenarFila(totalClientes);

            ProcesarFila();

        }

        private void LlenarFila(int total)
        {
            for (int i = 1; i <= total; i++)
            {
                string nombreCliente = $"CLIENTE #{i}";
                filaDeClientes.Enqueue(nombreCliente);
                Console.WriteLine($"LLEGADA {nombreCliente} SE UNE.");
            }
        }

        private void ProcesarFila()
        {
            while (filaDeClientes.Count > 0)
            {
                string clienteAtendido = filaDeClientes.Dequeue();

                Console.WriteLine($"ATENCIÓN {clienteAtendido} ESTA SIENDO ATENDIDO.");

                Thread.Sleep(500);

                Console.WriteLine($" SALIDA{clienteAtendido} HA COMPLETADO SU TRANSACCION.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SimulacionBanco banco = new SimulacionBanco();
            banco.AbrirBanco(5);
        }
    }
}