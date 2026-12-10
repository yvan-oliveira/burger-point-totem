using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class BotaoArredondado : Button
{
    public BotaoArredondado()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;

        BackColor = Color.FromArgb(245, 175, 55);
        ForeColor = Color.Black;

        Cursor = Cursors.Hand;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        int raio = 5;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        GraphicsPath path = new GraphicsPath();

        path.AddArc(0, 0, raio * 2, raio * 2, 180, 90);
        path.AddArc(Width - raio * 2, 0, raio * 2, raio * 2, 270, 90);
        path.AddArc(Width - raio * 2, Height - raio * 2, raio * 2, raio * 2, 0, 90);
        path.AddArc(0, Height - raio * 2, raio * 2, raio * 2, 90, 90);

        path.CloseFigure();

        this.Region = new Region(path);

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