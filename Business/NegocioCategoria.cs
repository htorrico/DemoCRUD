using Data;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class NegocioCategoria
    {


        private int CalcularNuevoId()
        {
            DatosCategoria datosCategoria= new DatosCategoria();
            int cantidad = datosCategoria.Read().Count + 1;
            return cantidad;
            
        }

        public void Create(string name)
        {
            DatosCategoria datos = new DatosCategoria();
            int nuevoId = CalcularNuevoId();
            datos.Create(name, nuevoId);
        }

        public List<Categoria> Read()
        {
            DatosCategoria datos = new DatosCategoria();
            return datos.Read();
        }


    }
}
