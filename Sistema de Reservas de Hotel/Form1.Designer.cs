namespace Sistema_de_Reservas_de_Hotel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnRegistrar = new Button();
            btnSalida = new Button();
            dataReservas = new DataGridView();
            label2 = new Label();
            btnReservar = new Button();
            btnConsulta = new Button();
            txtNombre = new TextBox();
            comboBox1 = new ComboBox();
            lblHabitacion = new Label();
            l = new Label();
            monthCalendar1 = new MonthCalendar();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataReservas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 0;
            label1.Text = "Hotel Costa Azul";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(563, 456);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 1;
            btnRegistrar.Text = "Check In";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnSalida
            // 
            btnSalida.Location = new Point(769, 456);
            btnSalida.Name = "btnSalida";
            btnSalida.Size = new Size(94, 29);
            btnSalida.TabIndex = 2;
            btnSalida.Text = "Check Out";
            btnSalida.UseVisualStyleBackColor = true;
            btnSalida.Click += btnSalida_Click;
            // 
            // dataReservas
            // 
            dataReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataReservas.Location = new Point(371, 12);
            dataReservas.Name = "dataReservas";
            dataReservas.RowHeadersWidth = 51;
            dataReservas.Size = new Size(492, 319);
            dataReservas.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 41);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 5;
            label2.Text = "Nombre:";
            // 
            // btnReservar
            // 
            btnReservar.Location = new Point(12, 456);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(94, 29);
            btnReservar.TabIndex = 6;
            btnReservar.Text = "Reservar";
            btnReservar.UseVisualStyleBackColor = true;
            btnReservar.Click += btnReservar_Click;
            // 
            // btnConsulta
            // 
            btnConsulta.Location = new Point(112, 456);
            btnConsulta.Name = "btnConsulta";
            btnConsulta.Size = new Size(94, 29);
            btnConsulta.TabIndex = 7;
            btnConsulta.Text = "Consulta";
            btnConsulta.UseVisualStyleBackColor = true;
            btnConsulta.Click += btnConsulta_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(266, 27);
            txtNombre.TabIndex = 8;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Habitacion Sencilla", "Habitacion Doble", "Habitacion Suite" });
            comboBox1.Location = new Point(12, 155);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(194, 28);
            comboBox1.TabIndex = 9;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblHabitacion
            // 
            lblHabitacion.AutoSize = true;
            lblHabitacion.Location = new Point(12, 117);
            lblHabitacion.Name = "lblHabitacion";
            lblHabitacion.Size = new Size(82, 20);
            lblHabitacion.TabIndex = 10;
            lblHabitacion.Text = "Habitacion";
            // 
            // l
            // 
            l.AutoSize = true;
            l.Location = new Point(12, 211);
            l.Name = "l";
            l.Size = new Size(150, 20);
            l.TabIndex = 11;
            l.Text = "Cantidad de Noches: ";
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(12, 240);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 12;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(212, 456);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar Reservacion";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(875, 497);
            Controls.Add(btnCancelar);
            Controls.Add(monthCalendar1);
            Controls.Add(l);
            Controls.Add(lblHabitacion);
            Controls.Add(comboBox1);
            Controls.Add(txtNombre);
            Controls.Add(btnConsulta);
            Controls.Add(btnReservar);
            Controls.Add(label2);
            Controls.Add(dataReservas);
            Controls.Add(btnSalida);
            Controls.Add(btnRegistrar);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Costa Azul Sistema de Reservaciones";
            ((System.ComponentModel.ISupportInitialize)dataReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnRegistrar;
        private Button btnSalida;
        private DataGridView dataReservas;
        private Label label2;
        private Button btnReservar;
        private Button btnConsulta;
        private TextBox txtNombre;
        private ComboBox comboBox1;
        private Label lblHabitacion;
        private Label l;
        private MonthCalendar monthCalendar1;
        private Button btnCancelar;
    }
}
