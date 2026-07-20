using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen.Helpers
{
    public class FormScaler
    {
        private readonly Form _form;
        private readonly Size _originalFormSize;
        private readonly Dictionary<Control, (Size size, Point location, Font font)> _originalControls = new Dictionary<Control, (Size, Point, Font)>();

        public FormScaler(Form form)
        {
            _form = form;
            _originalFormSize = form.Size;
            GuardarEstadoControles(form);
        }

        private void GuardarEstadoControles(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Panel || control is GroupBox || control is TableLayoutPanel || control is FlowLayoutPanel)
                {
                    GuardarEstadoControles(control);
                }
                else
                {
                    _originalControls[control] = (control.Size, control.Location, control.Font);
                }
            }
        }

        public void AplicarEscala()
        {
            // Calcular factores de escala
            float scaleX = (float)_form.ClientSize.Width / _originalFormSize.Width;
            float scaleY = (float)_form.ClientSize.Height / _originalFormSize.Height;
            float scale = Math.Min(scaleX, scaleY);

            // Escalar controles
            foreach (var kvp in _originalControls)
            {
                Control control = kvp.Key;
                var (originalSize, originalLocation, originalFont) = kvp.Value;

                if (control != null && !control.IsDisposed)
                {
                    control.Size = new Size(
                        (int)(originalSize.Width * scale),
                        (int)(originalSize.Height * scale)
                    );
                    control.Location = new Point(
                        (int)(originalLocation.X * scale),
                        (int)(originalLocation.Y * scale)
                    );

                    if (originalFont != null)
                    {
                        control.Font = new Font(
                            originalFont.FontFamily,
                            originalFont.Size * scale,
                            originalFont.Style
                        );
                    }
                }
            }
        }
    }
}