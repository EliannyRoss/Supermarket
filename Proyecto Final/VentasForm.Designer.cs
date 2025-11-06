namespace Proyecto_Final
{
    partial class VentasForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxNumProd = new System.Windows.Forms.TextBox();
            this.buttonAggCarr = new System.Windows.Forms.Button();
            this.listBoxCarrito = new System.Windows.Forms.ListBox();
            this.groupBoxCarrito = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelTax = new System.Windows.Forms.Label();
            this.labelTotal = new System.Windows.Forms.Label();
            this.labelSubtotal = new System.Windows.Forms.Label();
            this.buttonEliCarr = new System.Windows.Forms.Button();
            this.buttonVenta = new System.Windows.Forms.Button();
            this.productoDataSet = new Proyecto_Final.ProductoDataSet();
            this.productoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productoTableAdapter = new Proyecto_Final.ProductoDataSetTableAdapters.ProductoTableAdapter();
            this.tableAdapterManager = new Proyecto_Final.ProductoDataSetTableAdapters.TableAdapterManager();
            this.productoTableAdapter1 = new Proyecto_Final.ProductoDataSetTableAdapters.ProductoTableAdapter();
            this.ventasDataSet = new Proyecto_Final.VentasDataSet();
            this.ventasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ventasTableAdapter = new Proyecto_Final.VentasDataSetTableAdapters.VentasTableAdapter();
            this.tableAdapterManager1 = new Proyecto_Final.VentasDataSetTableAdapters.TableAdapterManager();
            this.ventasTableAdapter1 = new Proyecto_Final.VentasDataSetTableAdapters.VentasTableAdapter();
            this.buttonExit = new System.Windows.Forms.Button();
            this.ventasTableAdapter2 = new Proyecto_Final.VentasDataSetTableAdapters.VentasTableAdapter();
            this.ventasDataSet1 = new Proyecto_Final.VentasDataSet();
            this.groupBoxCarrito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productoDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.label1.Location = new System.Drawing.Point(45, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Numero del producto:";
            // 
            // textBoxNumProd
            // 
            this.textBoxNumProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNumProd.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.textBoxNumProd.Location = new System.Drawing.Point(252, 61);
            this.textBoxNumProd.Name = "textBoxNumProd";
            this.textBoxNumProd.Size = new System.Drawing.Size(100, 22);
            this.textBoxNumProd.TabIndex = 1;
            // 
            // buttonAggCarr
            // 
            this.buttonAggCarr.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAggCarr.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.buttonAggCarr.Location = new System.Drawing.Point(104, 89);
            this.buttonAggCarr.Name = "buttonAggCarr";
            this.buttonAggCarr.Size = new System.Drawing.Size(87, 44);
            this.buttonAggCarr.TabIndex = 2;
            this.buttonAggCarr.Text = "Agregar al carrito";
            this.buttonAggCarr.UseVisualStyleBackColor = true;
            this.buttonAggCarr.Click += new System.EventHandler(this.buttonAggCarr_Click);
            // 
            // listBoxCarrito
            // 
            this.listBoxCarrito.FormattingEnabled = true;
            this.listBoxCarrito.ItemHeight = 16;
            this.listBoxCarrito.Location = new System.Drawing.Point(6, 37);
            this.listBoxCarrito.Name = "listBoxCarrito";
            this.listBoxCarrito.Size = new System.Drawing.Size(174, 100);
            this.listBoxCarrito.TabIndex = 3;
            // 
            // groupBoxCarrito
            // 
            this.groupBoxCarrito.Controls.Add(this.label4);
            this.groupBoxCarrito.Controls.Add(this.label3);
            this.groupBoxCarrito.Controls.Add(this.label2);
            this.groupBoxCarrito.Controls.Add(this.labelTax);
            this.groupBoxCarrito.Controls.Add(this.labelTotal);
            this.groupBoxCarrito.Controls.Add(this.labelSubtotal);
            this.groupBoxCarrito.Controls.Add(this.listBoxCarrito);
            this.groupBoxCarrito.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxCarrito.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.groupBoxCarrito.Location = new System.Drawing.Point(37, 159);
            this.groupBoxCarrito.Name = "groupBoxCarrito";
            this.groupBoxCarrito.Size = new System.Drawing.Size(300, 302);
            this.groupBoxCarrito.TabIndex = 4;
            this.groupBoxCarrito.TabStop = false;
            this.groupBoxCarrito.Text = "Carrito";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(49, 249);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Total:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 208);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Taxes:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 167);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "SubTotal:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelTax
            // 
            this.labelTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTax.Location = new System.Drawing.Point(139, 208);
            this.labelTax.Name = "labelTax";
            this.labelTax.Size = new System.Drawing.Size(109, 26);
            this.labelTax.TabIndex = 6;
            // 
            // labelTotal
            // 
            this.labelTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTotal.Location = new System.Drawing.Point(139, 249);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(109, 26);
            this.labelTotal.TabIndex = 5;
            // 
            // labelSubtotal
            // 
            this.labelSubtotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelSubtotal.Location = new System.Drawing.Point(139, 167);
            this.labelSubtotal.Name = "labelSubtotal";
            this.labelSubtotal.Size = new System.Drawing.Size(109, 26);
            this.labelSubtotal.TabIndex = 4;
            // 
            // buttonEliCarr
            // 
            this.buttonEliCarr.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonEliCarr.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.buttonEliCarr.Location = new System.Drawing.Point(198, 89);
            this.buttonEliCarr.Name = "buttonEliCarr";
            this.buttonEliCarr.Size = new System.Drawing.Size(87, 44);
            this.buttonEliCarr.TabIndex = 5;
            this.buttonEliCarr.Text = "Eliminar del carrito";
            this.buttonEliCarr.UseVisualStyleBackColor = true;
            this.buttonEliCarr.Click += new System.EventHandler(this.buttonEliCarr_Click);
            // 
            // buttonVenta
            // 
            this.buttonVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVenta.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.buttonVenta.Location = new System.Drawing.Point(124, 467);
            this.buttonVenta.Name = "buttonVenta";
            this.buttonVenta.Size = new System.Drawing.Size(132, 44);
            this.buttonVenta.TabIndex = 6;
            this.buttonVenta.Text = "Procesar venta";
            this.buttonVenta.UseVisualStyleBackColor = true;
            this.buttonVenta.Click += new System.EventHandler(this.buttonVenta_Click);
            // 
            // productoDataSet
            // 
            this.productoDataSet.DataSetName = "ProductoDataSet";
            this.productoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productoBindingSource
            // 
            this.productoBindingSource.DataMember = "Producto";
            this.productoBindingSource.DataSource = this.productoDataSet;
            // 
            // productoTableAdapter
            // 
            this.productoTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ProductoTableAdapter = this.productoTableAdapter;
            this.tableAdapterManager.UpdateOrder = Proyecto_Final.ProductoDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // productoTableAdapter1
            // 
            this.productoTableAdapter1.ClearBeforeFill = true;
            // 
            // ventasDataSet
            // 
            this.ventasDataSet.DataSetName = "VentasDataSet";
            this.ventasDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ventasBindingSource
            // 
            this.ventasBindingSource.DataMember = "Ventas";
            this.ventasBindingSource.DataSource = this.ventasDataSet;
            // 
            // ventasTableAdapter
            // 
            this.ventasTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager1
            // 
            this.tableAdapterManager1.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager1.UpdateOrder = Proyecto_Final.VentasDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager1.VentasTableAdapter = this.ventasTableAdapter;
            // 
            // ventasTableAdapter1
            // 
            this.ventasTableAdapter1.ClearBeforeFill = true;
            // 
            // buttonExit
            // 
            this.buttonExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExit.ForeColor = System.Drawing.Color.Crimson;
            this.buttonExit.Location = new System.Drawing.Point(322, 483);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(73, 29);
            this.buttonExit.TabIndex = 7;
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // ventasTableAdapter2
            // 
            this.ventasTableAdapter2.ClearBeforeFill = true;
            // 
            // ventasDataSet1
            // 
            this.ventasDataSet1.DataSetName = "VentasDataSet";
            this.ventasDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // VentasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.ClientSize = new System.Drawing.Size(407, 524);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonVenta);
            this.Controls.Add(this.buttonEliCarr);
            this.Controls.Add(this.groupBoxCarrito);
            this.Controls.Add(this.buttonAggCarr);
            this.Controls.Add(this.textBoxNumProd);
            this.Controls.Add(this.label1);
            this.Name = "VentasForm";
            this.Text = "VentasForm";
            this.Load += new System.EventHandler(this.VentasForm_Load);
            this.groupBoxCarrito.ResumeLayout(false);
            this.groupBoxCarrito.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productoDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasDataSet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxNumProd;
        private System.Windows.Forms.Button buttonAggCarr;
        private System.Windows.Forms.ListBox listBoxCarrito;
        private System.Windows.Forms.GroupBox groupBoxCarrito;
        private System.Windows.Forms.Label labelTax;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Label labelSubtotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonEliCarr;
        private System.Windows.Forms.Button buttonVenta;
        private ProductoDataSet productoDataSet;
        private System.Windows.Forms.BindingSource productoBindingSource;
        private ProductoDataSetTableAdapters.ProductoTableAdapter productoTableAdapter;
        private ProductoDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private VentasDataSet ventasDataSet;
        private System.Windows.Forms.BindingSource ventasBindingSource;
        private VentasDataSetTableAdapters.VentasTableAdapter ventasTableAdapter;
        private VentasDataSetTableAdapters.TableAdapterManager tableAdapterManager1;
        private ProductoDataSetTableAdapters.ProductoTableAdapter productoTableAdapter1;
        private VentasDataSetTableAdapters.VentasTableAdapter ventasTableAdapter1;
        private System.Windows.Forms.Button buttonExit;
        private VentasDataSetTableAdapters.VentasTableAdapter ventasTableAdapter2;
        private VentasDataSet ventasDataSet1;
    }
}