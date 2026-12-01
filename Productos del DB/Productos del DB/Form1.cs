/*
 * Created by SharpDevelop.
 * User: CC2_PC48
 * Date: 30/11/2026
 * Time: 07:46 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos_del_DB
{
	/// <summary>
	/// Description of Form1.
	/// </summary>				
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void RegresarAlMenuToolStripMenuItemClick(object sender, EventArgs e)
		{
			MainForm back = new MainForm();
			back.Show();
			this.Close();
		}
		
		void AcercaDeToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form2 info = new Form2();
			info.Show();
			this.Hide();
		}
		
		void BaseDeDatosToolStripMenuItemClick(object sender, EventArgs e)
		{
			Productos list = new Productos();
			list.Show();
		}
		
		void PictureBox1Click(object sender, EventArgs e)
		{
			
		}
	}
}
