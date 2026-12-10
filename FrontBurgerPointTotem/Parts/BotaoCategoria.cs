
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class BotaoCategoria : Button
{
    public BotaoCategoria()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        int raio = Height / 2;

        GraphicsPath path = new GraphicsPath();

        path.AddArc(0, 0, raio * 2, Height, 90, 180);
        path.AddArc(Width - raio * 2, 0, raio * 2, Height, 270, 180);
        path.CloseFigure();

        Region = new Region(path);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (SolidBrush brush = new SolidBrush(BackColor))
        {
            e.Graphics.FillPath(brush, path);
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            ClientRectangle,
            ForeColor,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter
        );

        path.Dispose();
    }
}
