/*
 * Creado por SharpDevelop.
 * Usuario: gabyv
 * Fecha: 30/11/2026
 * Hora: 07:39 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos_del_DB
{
	/// <summary>
	/// Description of Productos.
	/// </summary>
	public partial class Productos : Form
	{
		 int claveSiguiente = 1;
		 
		public Productos()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			btnAgregar.Click += BtnAgregarClick;
            btnEditar.Click += BtnEditarClick;
            btnEliminar.Click += BtnEliminarClick;
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			FrmEdit formulario = new FrmEdit(false, claveSiguiente.ToString(), "", "", "", "");
             if (formulario.ShowDialog() == DialogResult.OK)
             {
                 dgvProductos.Rows.Add(
                 claveSiguiente,
                 formulario.NombreProducto,
                 formulario.PrecioProducto,
                 formulario.DescuentoProducto,
                 formulario.StockProducto
              );
 
         claveSiguiente++;
              }
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			if (dgvProductos.SelectedRows.Count > 0)
           {
             int fila = dgvProductos.SelectedRows[0].Index;
 
 
             FrmEdit formulario = new FrmEdit(true,
             dgvProductos.Rows[fila].Cells[0].Value.ToString(),
             dgvProductos.Rows[fila].Cells[1].Value.ToString(),
             dgvProductos.Rows[fila].Cells[2].Value.ToString(),
             dgvProductos.Rows[fila].Cells[3].Value.ToString(),
             dgvProductos.Rows[fila].Cells[4].Value.ToString()
         );
 
 
             if (formulario.ShowDialog() == DialogResult.OK)
             {
                 dgvProductos.Rows[fila].Cells[1].Value = formulario.NombreProducto;
                 dgvProductos.Rows[fila].Cells[2].Value = formulario.PrecioProducto;
                 dgvProductos.Rows[fila].Cells[3].Value = formulario.DescuentoProducto;
                 dgvProductos.Rows[fila].Cells[4].Value = formulario.StockProducto;
             }
         }
		 }
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
		   if (dgvProductos.SelectedRows.Count > 0)
           {
             int fila = dgvProductos.SelectedRows[0].Index;
             DialogResult respuesta = MessageBox.Show("¿Desear eliminar el producto?","Eliminad", MessageBoxButtons.YesNo);
             
             if (respuesta == DialogResult.Yes)
             {
                 dgvProductos.Rows.RemoveAt(fila);
             }
           }
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			Form1 main = new Form1();
			this.Hide();
			main.Show();
		}
	}
}
