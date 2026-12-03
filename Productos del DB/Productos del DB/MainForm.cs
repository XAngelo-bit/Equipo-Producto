/*
 * Created by SharpDevelop.
 * User: CC2_PC48
 * Date: 30/11/2026
 * Time: 07:28 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Productos_del_DB
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void MainFormLoad(object sender, EventArgs e)
		{
			
		}
		
		void Label2Click(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			if(textBox1.Text.ToString() == "1234" && textBox2.Text != "")
			{
				Form1 main = new Form1();
				main.Show();
				this.Hide();
			}
			else{
				MessageBox.Show("La Contraseña es incorrecta y/o falta el Usuario","Error de Acceso",MessageBoxButtons.OK,MessageBoxIcon.Error);
				textBox1.Clear();
				textBox2.Clear();
			}
		}
	}
}
