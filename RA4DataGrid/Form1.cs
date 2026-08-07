using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RA4DataGrid
{
    public partial class frmPersona : Form
    {
        public frmPersona()
        {
            InitializeComponent();
        }
        List<Persona> Listapersona = new List<Persona>();

        void limpiar()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtAño.Clear();
            txtNombres.Focus();
        }

        void Ingresar()
        {
            Listapersona.Add(new Persona()
            {
                Nombres = txtNombres.Text,
                Apellidos = txtApellidos.Text,
                Telefono = int.Parse(txtTelefono.Text),
                Año = int.Parse(txtAño.Text)
            });
            MessageBox.Show("Persona Registrada");
            limpiar();
        }
        
        void Imprimir()
        {
            dgvPersona.DataSource = null;
            dgvPersona.DataSource = Listapersona;
        }
        //LINQ lenguage Integrated Query

        void Filtrar()
        {
            string CadenaBuscar = txtFiltro.Text.ToLower();
            List<Persona> Resultado = Listapersona.Where(x => x.Nombres.ToLower().StartsWith(CadenaBuscar)).ToList(); 
            dgvPersona.DataSource = null;
            dgvPersona.DataSource = Resultado;
        }


        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Ingresar();
        }

        private void txtAño_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                Ingresar();
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }
    }
}
