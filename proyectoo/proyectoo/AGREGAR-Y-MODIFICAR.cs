using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoo
{
	public partial class AGREGAR_Y_MODIFICAR : Form
	{
		PRODUCTOS formPrincipal;
		int filaSeleccionada = -1;
		
		// Constructor para AGREGAR
		public AGREGAR_Y_MODIFICAR(PRODUCTOS frm)
		{
			InitializeComponent();
			formPrincipal = frm;
		}
		
		// Constructor para MODIFICAR
		public AGREGAR_Y_MODIFICAR(PRODUCTOS frm, int indiceFila)
		{
			InitializeComponent();
			formPrincipal = frm;
			filaSeleccionada = indiceFila;
			
			// Cargar datos usando validación clásica compatible con SharpDevelop
			if (formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[0].Value != null)
				txtClave.Text = formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[0].Value.ToString();
				
			if (formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[1].Value != null)
				txtNombre.Text = formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[1].Value.ToString();
				
			if (formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[2].Value != null)
				txtPrecio.Text = formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[2].Value.ToString();
			
			btnAgregar.Text = "Guardar";
		}
		
		void Button2Click(object sender, EventArgs e)
		{   
			this.Close();
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			if (filaSeleccionada == -1)
			{
				formPrincipal.dgvTabla.Rows.Add(
					txtClave.Text, 
					txtNombre.Text, 
					txtPrecio.Text
				);
			}
			else
			{
				formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[0].Value = txtClave.Text;
				formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[1].Value = txtNombre.Text;
				formPrincipal.dgvTabla.Rows[filaSeleccionada].Cells[2].Value = txtPrecio.Text;
			}
			
			this.Close();
		}
	}
}
