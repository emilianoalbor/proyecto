using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoo
{
	public partial class PRODUCTOS : Form
	{
		public PRODUCTOS()
		{
			InitializeComponent();
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if (dgvTabla.CurrentRow != null && !dgvTabla.CurrentRow.IsNewRow)
			{
				dgvTabla.Rows.RemoveAt(dgvTabla.CurrentRow.Index);
			}
			else
			{
				MessageBox.Show("Selecciona fila que deseas eliminar.");
			}
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			AGREGAR_Y_MODIFICAR ventana = new AGREGAR_Y_MODIFICAR(this);
			ventana.ShowDialog();
		}
		
		void BtnModificarClick(object sender, EventArgs e)
		{
			if (dgvTabla.CurrentRow != null && !dgvTabla.CurrentRow.IsNewRow)
			{
				int indice = dgvTabla.CurrentRow.Index;
				AGREGAR_Y_MODIFICAR ventana = new AGREGAR_Y_MODIFICAR(this, indice);
				ventana.ShowDialog();
			}
			else
			{
				MessageBox.Show("Selecciona la fila que deseas modificar.");
			}
		}
	}
}
