using MetroFramework;
using MetroFramework.Forms;
using System;
using System.Windows.Forms;

namespace Almacen
{
    /// <summary>
    /// Prompt modal para capturar el motivo de un ajuste manual de
    /// cantidad en CajonesVaciosPicolargoForm (agregado o restado).
    /// El motivo es obligatorio y se guarda en
    /// movimientos_cajones_vacios_picolargo.
    /// </summary>
    public partial class FrmMotivoMovimiento : MetroForm
    {
        public string Motivo { get; private set; } = string.Empty;

        public FrmMotivoMovimiento(string mensaje, string ejemplo)
        {
            InitializeComponent();

            this.Text = "Motivo del ajuste";
            this.Style = MetroColorStyle.Blue;
            this.StartPosition = FormStartPosition.CenterParent;

            lblMensaje.Text = mensaje;
            lblEjemplo.Text = ejemplo;

            txtMotivo.Focus();
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MetroMessageBox.Show(this,
                    "Describa la razón del ajuste.\n\nEl motivo es obligatorio para registrar el movimiento.",
                    "Motivo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotivo.Focus();
                return;
            }

            Motivo = txtMotivo.Text.Trim();
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
