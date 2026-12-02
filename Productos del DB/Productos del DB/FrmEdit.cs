/*
 * Creado por SharpDevelop.
 * Usuario: gabyv
 * Fecha: 30/11/2026
 * Hora: 07:53 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos_del_DB
{
	/// <summary>
	/// Description of FrmEdit.
	/// </summary>
	public partial class FrmEdit : Form
	{
		public string ClaveProducto;
        public string NombreProducto;
        public string PrecioProducto;
        public string DescuentoProducto;
        public string StockProducto;
        
		public FrmEdit()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			btnGuardar.Click += BtnGuardarClick;
            btnSalir.Click += BtnSalirClick;
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		public FrmEdit(bool editar, string clave, string nombre, string precio, string descuento, string stock):this()
        {
            txtClave.Text = clave;
            txtNombre.Text = nombre;
            txtPrecio.Text = precio;
            txtDescuento.Text = descuento;
            txtStock.Text = stock;
             
            if (editar == true)
            {
               this.Text = "Editar producto";
            }
            else
            {
               this.Text = "Agregar producto";
            }
        }
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if (txtNombre.Text == "" || txtPrecio.Text == "" || txtDescuento.Text == "" || txtStock.Text == "")
         	{
             	MessageBox.Show("Completad todos los campos");
         	}
         	else
         	{
             	ClaveProducto = txtClave.Text;
             	NombreProducto = txtNombre.Text;
             	PrecioProducto = txtPrecio.Text;
             	DescuentoProducto = txtDescuento.Text;
             	StockProducto = txtStock.Text;
 
 
            	this.DialogResult = DialogResult.OK;
             	this.Close();
            }		
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			this.Close();
		}
		
		void TxtPrecioTextChanged(object sender, EventArgs e)
		{
			
		}
	}
}
