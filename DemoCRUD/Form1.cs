using Microsoft.Data.SqlClient;
using System.Data;
using Data;

namespace DemoCRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

   
        private void btnSave_Click(object sender, EventArgs e)
        {
            DatosCategoria datos = new DatosCategoria();
            datos.Create(txtCategoria.Text);

        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            //Listar

            DatosCategoria datos = new DatosCategoria();
            dataGridView1.DataSource = datos.Read();

        }

      

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
