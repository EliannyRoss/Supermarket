using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class IntermedioForm : Form
    {
        public IntermedioForm()
        {
            InitializeComponent();
        }

        private void buttonVentas_Click(object sender, EventArgs e)
        {
            VentasForm ventas = new VentasForm();
            ventas.ShowDialog();
        }

        private void buttonInventario_Click(object sender, EventArgs e)
        {
            InventarioForm inventario = new InventarioForm();
            inventario.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
