using System;
using System.Drawing;
using System.Windows.Forms;

namespace _3NLIDTS_HermioneMoreno_04cIA
{
    public partial class Form1 : Form
    {
        // Controles
        private TextBox tbNombre, tbApellido, tbEdad, tbEstatura, tbTelefono;
        private RadioButton rbHombre, rbMujer;
        private Button btnGuardar, btnCancelar;

        public Form1()
        {
            InitializeComponent();  // <- sigue usando el diseñador
            CargarControles();      // <- nuestro diseño en código
        }

        private void CargarControles()
        {
            // Fuente general
            Font fuente = new Font("Segoe UI", 10);

            // Labels y cajas de texto
            Label lblNombre = new Label() { Text = "Nombre:", Location = new Point(30, 30), AutoSize = true, Font = fuente };
            tbNombre = new TextBox() { Location = new Point(150, 30), Width = 200 };

            Label lblApellido = new Label() { Text = "Apellidos:", Location = new Point(30, 70), AutoSize = true, Font = fuente };
            tbApellido = new TextBox() { Location = new Point(150, 70), Width = 200 };

            Label lblEdad = new Label() { Text = "Edad:", Location = new Point(30, 110), AutoSize = true, Font = fuente };
            tbEdad = new TextBox() { Location = new Point(150, 110), Width = 200 };

            Label lblEstatura = new Label() { Text = "Estatura (m):", Location = new Point(30, 150), AutoSize = true, Font = fuente };
            tbEstatura = new TextBox() { Location = new Point(150, 150), Width = 200 };

            Label lblTelefono = new Label() { Text = "Teléfono:", Location = new Point(30, 190), AutoSize = true, Font = fuente };
            tbTelefono = new TextBox() { Location = new Point(150, 190), Width = 200 };

            // Género
            Label lblGenero = new Label() { Text = "Género:", Location = new Point(30, 230), AutoSize = true, Font = fuente };
            rbHombre = new RadioButton() { Text = "Hombre", Location = new Point(150, 230), Font = fuente };
            rbMujer = new RadioButton() { Text = "Mujer", Location = new Point(250, 230), Font = fuente };

            // Botones
            btnGuardar = new Button()
            {
                Text = "Guardar",
                Location = new Point(100, 300),
                Size = new Size(100, 35),
                BackColor = Color.LightGreen,
                Font = fuente
            };
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar = new Button()
            {
                Text = "Cancelar",
                Location = new Point(220, 300),
                Size = new Size(100, 35),
                BackColor = Color.LightCoral,
                Font = fuente
            };
            btnCancelar.Click += btnCancelar_Click;

            // Agregar controles al formulario
            this.Controls.Add(lblNombre);
            this.Controls.Add(tbNombre);
            this.Controls.Add(lblApellido);
            this.Controls.Add(tbApellido);
            this.Controls.Add(lblEdad);
            this.Controls.Add(tbEdad);
            this.Controls.Add(lblEstatura);
            this.Controls.Add(tbEstatura);
            this.Controls.Add(lblTelefono);
            this.Controls.Add(tbTelefono);
            this.Controls.Add(lblGenero);
            this.Controls.Add(rbHombre);
            this.Controls.Add(rbMujer);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnCancelar);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tbEdad.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbApellido.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Nombre = tbNombre.Text;
            string Apellidos = tbApellido.Text;
            string Edad = tbEdad.Text;
            string Estatura = tbEstatura.Text;
            string Telefono = tbTelefono.Text;
            string Genero = "";

            if (rbHombre.Checked)
            {
                Genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                Genero = "Mujer";
            }

            string datos = $"Nombre: {Nombre}\r\nApellidos: {Apellidos}\r\n" +
                           $"Edad: {Edad}\r\nEstatura: {Estatura}\r\nTeléfono: {Telefono}\r\n" +
                           $"Género: {Genero}\r\n";

            MessageBox.Show(datos, "Valores Registrados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Aquí puedes agregar lógica al cargar el formulario si quieres
        }
    }
}
