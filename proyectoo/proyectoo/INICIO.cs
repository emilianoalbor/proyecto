/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC03
 * Fecha: 01/12/2026
 * Hora: 07:55 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoo
{
	/// <summary>
	/// Description of INICIO.
	/// </summary>
	public partial class INICIO : Form
	{
		public INICIO()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			PRODUCTOS t = new PRODUCTOS();
			t.Show();
			this.Hide();
		}
	}
}
