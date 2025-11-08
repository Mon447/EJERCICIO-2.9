using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace EJERCICIO_2._9
{
    
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
            lblEstado.Text = "INGRESE EL NUMERO DE PERSONAS.";
        }
        private void EscribirEnListBox(string mensaje)
        {
           
            if (lbxFila.InvokeRequired)
            {
                lbxFila.Invoke(new Action(() => EscribirEnListBox(mensaje)));
            }
            else
            {
                lbxFila.Items.Add(mensaje);
                lbxFila.TopIndex = lbxFila.Items.Count - 1; 
            }
        }

        private void ActualizarEstado(string mensaje)
        {
            if (lblEstado.InvokeRequired)
            {
                lblEstado.Invoke(new Action(() => ActualizarEstado(mensaje)));
            }
            else
            {
                lblEstado.Text = mensaje;
            }
        }
        private async void btnIniciarSimulacion_Click(object sender, EventArgs e)
        {
        
            if (!int.TryParse(txtNumClientes.Text, out int totalClientes) || totalClientes <= 0)
            {
                MessageBox.Show("INGRESE UN DATO POSITIVO.");
                return;
            }

            lbxFila.Items.Clear();
            btnIniciarSimulacion.Enabled = false; 

            await Task.Run(() => SimularAtencion(totalClientes));

            btnIniciarSimulacion.Enabled = true; 
            ActualizarEstado("BANCO CERRADO.");
        }


        private void SimularAtencion(int totalClientes)
        {
            
            Queue<string> fila = new Queue<string>();

            ActualizarEstado("BANCO ABIERTO");
            

            for (int i = 1; i <= totalClientes; i++)
            {
                string nombreCliente = $"CLIENTE {i}";
                fila.Enqueue(nombreCliente);
                EscribirEnListBox($"LLEGADA {nombreCliente}");
                Thread.Sleep(200);
            }

            ActualizarEstado("ATENCION EN PROCESO.");
            while (fila.Count > 0)
            {
                string clienteAtendido = fila.Dequeue();

                EscribirEnListBox($"ATENCIÓN {clienteAtendido} ESTA SIENDO ATENDIDO.");
                Thread.Sleep(1500);

                EscribirEnListBox($"SALIDA {clienteAtendido} HA COMPLETADO SU TRANSACCION.");
            }

            EscribirEnListBox(" FINALIZADA");
        }
    }
}