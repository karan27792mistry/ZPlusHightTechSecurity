using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ModernComboBox : ComboBox
{
    private Color _borderColor = Color.DodgerBlue;
    private Color _buttonColor = Color.DodgerBlue;
    private int _borderSize = 2;

    public ModernComboBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
        BackColor = Color.White;
        ForeColor = Color.Black;
    }

    [Category("Appearance")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color ButtonColor
    {
        get => _buttonColor;
        set { _buttonColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public int BorderSize
    {
        get => _borderSize;
        set { _borderSize = value; Invalidate(); }
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        // background based on selection
        Color bgColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
            ? Color.FromArgb(230, 240, 255)
            : Color.White;

        using (SolidBrush bgBrush = new SolidBrush(bgColor))
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

        // text color
        using (SolidBrush textBrush = new SolidBrush(Color.Black))
            e.Graphics.DrawString(Items[e.Index].ToString(), Font, textBrush, e.Bounds);

        e.DrawFocusRectangle();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using (Pen p = new Pen(_borderColor, _borderSize))
        {
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            e.Graphics.DrawRectangle(p, rect);
        }
    }
}
