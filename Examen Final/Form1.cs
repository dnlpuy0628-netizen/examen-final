using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class frmReservas : Form
    {
        public frmReservas()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        { 

            cmbTipo.Items.Add("sencilla");
            cmbTipo.Items.Add("doble");
            cmbTipo.Items.Add("suit");

            

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        int registros = 0;
        decimal acumulado = 0;
        //opciones
        decimal sencilla = 2000m;
        decimal doble = 3200m;
        decimal suit = 5500m;
        
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            registros++;
            //validar huesped
            string huesped = txtHuesped.Text;
            if (huesped=="")
            {
                errorProviderHuesped.SetError(txtHuesped, "se necesita un nombre y que sea valido");
                lblReservas.Text = "";
                registros = 0;
            }
            else
            {
                errorProviderHuesped.Clear();
            }
            //Validar telefono
            string numero = txtTelefono.Text.Trim();
            if (numero=="")
            {
                errorProviderTelefono.SetError(txtTelefono, "se necesita un numero telefonico");
                lblReservas.Text = "";
                registros = 0;
            }
            else
            {
                errorProviderTelefono.Clear();
            }
            //validar habitacion
            int habitacion;
            if(!int.TryParse(txtHabitacion.Text, out habitacion))
            {
                errorProviderHabitacion.SetError(txtHabitacion, "escriba su numero de habitacion(entre 101 y 120)");
                lblReservas.Text = "";
                registros = 0;
            }
            else
            {
                errorProviderHabitacion.Clear();
            }
            //Validar tipos
            if (cmbTipo.SelectedIndex == -1)
            {
                errorProviderSeleccion.SetError(cmbTipo, "ELIJA UN TIPO DE HABITACION");
                lblReservas.Text = "";
                registros = 0;
            }
            else
            {
                errorProviderSeleccion.Clear();
            }
            //Validar noches
            int noches;
            if (!int.TryParse(txtNoches.Text, out noches))
            {
                errorProviderNoches.SetError(txtNoches, "escriba el numero (entero) de noches que desea");
                lblReservas.Text = "";
                registros = 0;
            }
            else
            {
                errorProviderNoches.Clear();
            }
            //calculos
            decimal importe = 0;
            acumulado = 0;
            decimal ITBIS = 0.18m * importe;
            decimal total = importe + ITBIS;
            if (cmbTipo.Text == "sencilla")
            {
                importe = sencilla*noches;


            }
            else if (cmbTipo.Text == "doble")
            {
                importe = doble*noches;

            }
            else if(cmbTipo.Text == "suit")
            {
                importe = suit*noches;

            }
            //descuentos
            
            decimal descuento = 0;
            if (noches >= 5)
            {
                descuento = importe * 0.10m;
            }
            decimal ITBIS = 0.18m * importe;
            decimal totalFinal = total - descuento;
            lblImporte.Text = $"Importe: {importe:N2} | ITBIS: {ITBIS:N2} | Total: {totalFinal:N2}";
            acumulado += totalFinal;
            lblReservas.Text = $"Ingresos: {registros} | Total acumulado: {acumulado:N2}";
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        private void lblImporte_Click(object sender, EventArgs e)
        {
           
        }

        private void txtNoches_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHabitacion.Text = "";
            txtHuesped.Text = "";
            txtNoches.Text = "";
            txtTelefono.Text = "";
            lblImporte.Text = "";
            
            
        }
    }
}
