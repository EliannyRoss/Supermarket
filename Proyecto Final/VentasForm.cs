using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics.SymbolStore;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyecto_Final.ProductoDataSetTableAdapters;

namespace Proyecto_Final
{
    public partial class VentasForm : Form
    {
        int prodNum;
        decimal prodPrecio, subtotal, tax, total;
        String prodNombre;

        public VentasForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonEliCarr_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(textBoxNumProd.Text, out prodNum))
                {
                    int count;
                    count = (int)this.productoTableAdapter.CountProducto();
                    if (prodNum > 1 && prodNum < count)
                    {
                        prodNombre = this.productoTableAdapter.NombreProducto(prodNum);
                        prodPrecio = (decimal)this.productoTableAdapter.PrecioProducto(prodNum);
                        subtotal = subtotal - prodPrecio;
                        //tax 10
                        tax = (10 * subtotal) / 100;
                        total = tax + subtotal;
                        labelSubtotal.Text = subtotal.ToString("c");
                        labelTax.Text = tax.ToString("c");
                        labelTotal.Text = total.ToString("c");
                        foreach (var item in listBoxCarrito.Items)
                        {
                            if (item.ToString().StartsWith(textBoxNumProd.Text))
                            {
                                listBoxCarrito.Items.Remove(item);
                                break;
                            }
                        }
                        
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }

                }
                else
                {
                    MessageBox.Show("Ingrese un número válido.");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void buttonVenta_Click(object sender, EventArgs e)
        {
            try
            {
                this.ventasTableAdapter.Insert(DateTime.Now, total);
                this.ventasDataSet.AcceptChanges();
                listBoxCarrito.Items.Clear();
                labelSubtotal.Text = "";
                labelTotal.Text = "";
                labelTax.Text = "";
                textBoxNumProd.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            
            
            
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonAggCarr_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(textBoxNumProd.Text, out prodNum))
                {
                    int count;
                    count = (int)this.productoTableAdapter.CountProducto();
                    if (prodNum > 1 && prodNum < count)
                    {
                        prodNombre = this.productoTableAdapter.NombreProducto(prodNum);
                        prodPrecio = (decimal)this.productoTableAdapter.PrecioProducto(prodNum);
                        subtotal = subtotal + prodPrecio;
                        //tax 10
                        tax = (10 * subtotal) / 100;
                        total = tax + subtotal;

                        listBoxCarrito.Items.Add(prodNum + " " + prodNombre + " " + prodPrecio);


                        labelSubtotal.Text = subtotal.ToString("c");
                        labelTax.Text = tax.ToString("c");
                        labelTotal.Text = total.ToString("c");
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }

                }
                else
                {
                    MessageBox.Show("Ingrese un número válido.");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void productoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.productoDataSet);

        }

        private void VentasForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'ventasDataSet.Ventas' table. You can move, or remove it, as needed.
            this.ventasTableAdapter.Fill(this.ventasDataSet.Ventas);
            // TODO: This line of code loads data into the 'productoDataSet.Producto' table. You can move, or remove it, as needed.
            this.productoTableAdapter.Fill(this.productoDataSet.Producto);

        }
    }
}
