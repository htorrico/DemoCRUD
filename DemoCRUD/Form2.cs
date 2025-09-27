using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoCRUD
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private const string _connectionString =
          @"Server=HUGO\SQLEXPRESS01;Database=Neptuno;Trusted_Connection=True;TrustServerCertificate=True;";


        private void btnGet_Click(object sender, EventArgs e)
        {
            //DatosCategoria datos = new DatosCategoria();

            //dataGridView1.DataSource = datos.Read();
        }

       
    }
}
