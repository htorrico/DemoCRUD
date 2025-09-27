
using System.Data;
using Business;
using Entity;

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
            NegocioCategoria negocio = new NegocioCategoria();  
            negocio.Create(txtCategoria.Text);

            //DatosCategoria datos = new DatosCategoria();
            //datos.Create(txtCategoria.Text);

        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            //Listar

            NegocioCategoria negocio = new NegocioCategoria();
            List<Categoria> categorias = negocio.Read();
            //DatosCategoria datos = new DatosCategoria();
            //dataGridView1.DataSource = datos.Read();

        }

      

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
