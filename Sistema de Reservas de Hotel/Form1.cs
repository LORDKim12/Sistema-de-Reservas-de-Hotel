using System.Windows.Forms;

namespace Sistema_de_Reservas_de_Hotel
{
    public partial class Form1 : Form
    {
        List<Reservacion> reservas = new List<Reservacion>();

        int tarifaDiaria = 1500;

        public Form1()
        {
            InitializeComponent();
            monthCalendar1.MaxSelectionCount = 30;

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnReservar_Click(object sender, EventArgs e)
        {
            DateTime ingreso = monthCalendar1.SelectionStart;
            DateTime salida = monthCalendar1.SelectionEnd;



            if (string.IsNullOrEmpty(txtNombre.Text) || comboBox1.SelectedIndex == -1
                || salida < ingreso) { MessageBox.Show("Favor de llenar los espacios solicitados"); }
            else if (reservas.Count < 21)

            {


                Reservacion reserva = new Reservacion
                {
                    Nombre = txtNombre.Text,
                    Habitacion = comboBox1.SelectedItem.ToString(),
                    Nocheinicial = ingreso,
                    Nochefinal = salida,
                    Disponibilidad = "Reservada"


                };
                reservas.Add(reserva);
                MessageBox.Show("Reservacion exitosa");
                txtNombre.Clear();
                RefrescarTabla();
            }
            else
            {
                MessageBox.Show("No hay habitaciones disponibles");
            }
        }
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dataReservas.DataSource = new BindingSource { DataSource = reservas };
            RefrescarTabla();
        }
        private void RefrescarTabla()
        {
            dataReservas.DataSource = null;
            dataReservas.DataSource = reservas;
            dataReservas.Refresh();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            int diasHospedados = (monthCalendar1.SelectionEnd - monthCalendar1.SelectionStart).Days + 1;
            Reservacion reserva = ObtenerReservaSeleccionada();
            if (reserva == null)
            {
                MessageBox.Show("Selecciona una reservación para hacer check-in.");

                return;
            }
            MessageBox.Show($"El total a pagar por {diasHospedados} noches es: ${diasHospedados * tarifaDiaria}", "Total", MessageBoxButtons.OK);


            reserva.Disponibilidad = "Ocupada";

            RefrescarTabla();

            MessageBox.Show("Check-in realizado con exito");
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            string nombreBuscado = txtNombre.Text.Trim();

            foreach (Reservacion reserva in reservas)
            {
                if (txtNombre.Text == reserva.Nombre)
                {
                    MessageBox.Show($"Reservación encontrada:\nNombre: {reserva.Nombre}\nHabitación: {reserva.Habitacion}\nFecha de Ingreso: {reserva.Nocheinicial.ToShortDateString()}\nFecha de Salida: {reserva.Nochefinal.ToShortDateString()}\nDisponibilidad: {reserva.Disponibilidad}");
                    return;
                }
            }


        }
        private Reservacion ObtenerReservaSeleccionada()
        {
            if (dataReservas.CurrentRow == null)
                return null;

            return dataReservas.CurrentRow.DataBoundItem as Reservacion;

        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            Reservacion reserva = ObtenerReservaSeleccionada();
            if (reserva == null)
            {
                MessageBox.Show("Selecciona una reservación para hacer check out.");

                return;
            }


            reserva.Disponibilidad = "En Limpieza";


            RefrescarTabla();

            MessageBox.Show("Check out realizado con exito");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Reservacion reserva = ObtenerReservaSeleccionada();
            if (reserva == null)
            {
                MessageBox.Show("Selecciona una reservación para cancelacion.");

                return;
            }
                reserva.Disponibilidad = "Cancelada";

                reservas.Remove(reserva);
                RefrescarTabla();
              

                MessageBox.Show("Cancelacion realizada con exito");
            
        }
    }
}
