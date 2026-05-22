using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio13TiendaInternet
{
    public class Libro : Producto
    {
        public string Editorial { get; set; }
        public string Categoria { get; set; }
        public string Autor { get; set; }
    }
}
