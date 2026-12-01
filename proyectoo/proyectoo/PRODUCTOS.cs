/*
 * Created by SharpDevelop.
 * User: CC2_PC01
 * Date: 01/12/2026
 * Time: 08:16 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoo
{
	/// <summary>
	/// Description of PRODUCTOS.
	/// </summary>
	public partial class PRODUCTOS : Form
	{
		public PRODUCTOS()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			MessageBox.Show("deseas eliminar");
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			//AGREGAR-Y-MODIFICAR e = new AGREGAR-Y--MODIFICAR;
			//e.Show();
			//this.Hide();
		}
	}
}
