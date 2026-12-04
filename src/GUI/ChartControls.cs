using System.Drawing.Drawing2D;
using DTO;

namespace GUI;

/// <summary>
/// Biểu đồ cột chồng: Doanh thu Tiền giờ vs. Dịch vụ theo từng ngày.
/// </summary>
public class StackedRevenueChart : Control
{
    private List<DoanhThuNgayDTO> _data = [];

    public StackedRevenueChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void SetData(List<DoanhThuNgayDTO> data)
    {
        _data = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var axisFont = new Font("Segoe UI", 8.5F);
        using var valueFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        using var gridPen = new Pen(Color.FromArgb(230, 234, 240));
        using var axisPen = new Pen(Color.Gray);
        using var brushGio = new SolidBrush(Color.FromArgb(47, 102, 176));
        using var brushDv = new SolidBrush(Color.FromArgb(245, 130, 49));

        g.DrawString("BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)", titleFont, Brushes.Navy, 12, 8);

        // Legend
        g.FillRectangle(brushGio, 14, 34, 14, 10);
        g.DrawString("Tiền giờ chơi", axisFont, Brushes.DimGray, 32, 31);
        g.FillRectangle(brushDv, 135, 34, 14, 10);
        g.DrawString("Tiền dịch vụ & đồ uống", axisFont, Brushes.DimGray, 153, 31);

        if (_data.Count == 0)
        {
            g.DrawString("Chưa có dữ liệu trong khoảng thời gian đã chọn.", axisFont, Brushes.Gray, 20, Height / 2);
            return;
        }

        int left = 62, right = 18, top = 58, bottom = 36;
        int chartW = Math.Max(50, Width - left - right);
        int chartH = Math.Max(50, Height - top - bottom);

        decimal maxVal = _data.Max(x => x.TienGio + x.TienDichVu);
        if (maxVal <= 0) maxVal = 100000;
        decimal scaleMax = Math.Ceiling(maxVal / 100000m) * 100000m;

        // Horizontal grid lines
        for (int i = 0; i <= 4; i++)
        {
            int y = top + chartH - (chartH * i / 4);
            g.DrawLine(gridPen, left, y, left + chartW, y);
            decimal tickVal = scaleMax * i / 4;
            string tickText = tickVal >= 1_000_000 ? $"{tickVal / 1_000_000m:0.#}tr" : $"{tickVal / 1_000m:0}k";
            var sz = g.MeasureString(tickText, axisFont);
            g.DrawString(tickText, axisFont, Brushes.DimGray, left - sz.Width - 6, y - sz.Height / 2);
        }

        g.DrawLine(axisPen, left, top, left, top + chartH);
        g.DrawLine(axisPen, left, top + chartH, left + chartW, top + chartH);

        int count = _data.Count;
        float slotW = (float)chartW / count;
        float barW = Math.Min(46f, slotW * 0.58f);

        for (int i = 0; i < count; i++)
        {
            var item = _data[i];
            float x = left + i * slotW + (slotW - barW) / 2f;

            float hGio = (float)(item.TienGio / scaleMax) * chartH;
            float hDv = (float)(item.TienDichVu / scaleMax) * chartH;

            float yGio = top + chartH - hGio;
            float yDv = yGio - hDv;

            if (hGio > 0) g.FillRectangle(brushGio, x, yGio, barW, hGio);
            if (hDv > 0) g.FillRectangle(brushDv, x, yDv, barW, hDv);

            decimal total = item.TienGio + item.TienDichVu;
            string valLbl = total >= 1_000_000 ? $"{total / 1_000_000m:0.0}tr" : $"{total / 1_000m:0}k";
            var vSz = g.MeasureString(valLbl, valueFont);
            g.DrawString(valLbl, valueFont, Brushes.Black, x + (barW - vSz.Width) / 2f, Math.Max(top - 16, yDv - 16));

            string dayLbl = item.Ngay.ToString("dd/MM");
            var dSz = g.MeasureString(dayLbl, axisFont);
            g.DrawString(dayLbl, axisFont, Brushes.Black, x + (barW - dSz.Width) / 2f, top + chartH + 6);
        }
    }
}

/// <summary>
/// Biểu đồ tròn: Tỷ trọng doanh thu theo loại bàn (Pool, Carom, Snooker).
/// </summary>
public class TableTypePieChart : Control
{
    private List<TyTrongLoaiBanDTO> _data = [];
    private static readonly Color[] Palette =
    [
        Color.FromArgb(65, 114, 196),
        Color.FromArgb(112, 173, 71),
        Color.FromArgb(255, 192, 0),
        Color.FromArgb(237, 125, 49)
    ];

    public TableTypePieChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void SetData(List<TyTrongLoaiBanDTO> data)
    {
        _data = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var textFont = new Font("Segoe UI", 8.5F);
        g.DrawString("TỶ TRỌNG DOANH THU THEO LOẠI BÀN", titleFont, Brushes.Navy, 12, 8);

        decimal total = _data.Sum(x => x.DoanhThu);
        if (_data.Count == 0 || total <= 0)
        {
            g.DrawString("Chưa có dữ liệu.", textFont, Brushes.Gray, 20, Height / 2);
            return;
        }

        int diameter = Math.Max(80, Math.Min(Height - 75, Width - 180));
        var pieRect = new Rectangle(18, 46, diameter, diameter);
        float startAngle = -90f;

        int legendX = pieRect.Right + 16;
        int legendY = 54;

        for (int i = 0; i < _data.Count; i++)
        {
            var item = _data[i];
            float sweep = (float)(item.DoanhThu / total) * 360f;
            Color c = Palette[i % Palette.Length];

            using var brush = new SolidBrush(c);
            g.FillPie(brush, pieRect, startAngle, sweep);
            g.DrawPie(Pens.White, pieRect, startAngle, sweep);
            startAngle += sweep;

            double pct = (double)(item.DoanhThu / total * 100m);
            g.FillRectangle(brush, legendX, legendY + i * 36, 14, 14);
            g.DrawString($"{item.LoaiBan}", new Font("Segoe UI", 8.5F, FontStyle.Bold), Brushes.Black, legendX + 20, legendY + i * 36 - 2);
            g.DrawString($"{pct:F1}% ({item.DoanhThu:N0}đ)", textFont, Brushes.DimGray, legendX + 20, legendY + i * 36 + 13);
        }
    }
}

/// <summary>
/// Biểu đồ cột ngang: Top 5 dịch vụ & đồ uống bán chạy nhất.
/// </summary>
public class HorizontalBarChart : Control
{
    private List<TopDichVuDTO> _data = [];
    private static readonly Color[] Palette =
    [
        Color.FromArgb(220, 53, 69),
        Color.FromArgb(245, 130, 49),
        Color.FromArgb(65, 114, 196),
        Color.FromArgb(52, 152, 219),
        Color.FromArgb(108, 117, 125)
    ];

    public HorizontalBarChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void SetData(List<TopDichVuDTO> data)
    {
        _data = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var textFont = new Font("Segoe UI", 8.5F);
        using var boldFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);

        g.DrawString("TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT", titleFont, Brushes.Navy, 12, 8);

        if (_data.Count == 0)
        {
            g.DrawString("Chưa có dữ liệu bán hàng.", textFont, Brushes.Gray, 20, Height / 2);
            return;
        }

        int left = 160, right = 70, top = 42, bottom = 18;
        int chartW = Math.Max(50, Width - left - right);
        int chartH = Math.Max(50, Height - top - bottom);
        int maxQty = Math.Max(1, _data.Max(x => x.TongSoLuong));

        float rowH = (float)chartH / _data.Count;
        float barH = Math.Min(26f, rowH * 0.62f);

        for (int i = 0; i < _data.Count; i++)
        {
            var item = _data[i];
            float y = top + i * rowH + (rowH - barH) / 2f;
            float w = (float)item.TongSoLuong / maxQty * chartW;

            using var brush = new SolidBrush(Palette[i % Palette.Length]);
            g.FillRectangle(brush, left, y, w, barH);

            var nameRect = new RectangleF(8, y, left - 14, barH);
            using var sf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(item.TenDV, textFont, Brushes.Black, nameRect, sf);

            g.DrawString($"{item.TongSoLuong}", boldFont, Brushes.Black, left + w + 6, y + (barH - 15) / 2f);
        }
    }
}

/// <summary>
/// Biểu đồ cột đứng: Phân bố lượt khách theo khung giờ trong ngày.
/// </summary>
public class PeakHoursChart : Control
{
    private List<KhungGioDTO> _data = [];
    private static readonly Color[] Palette =
    [
        Color.FromArgb(149, 165, 166),
        Color.FromArgb(52, 152, 219),
        Color.FromArgb(220, 53, 69)
    ];

    public PeakHoursChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void SetData(List<KhungGioDTO> data)
    {
        _data = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var textFont = new Font("Segoe UI", 8.5F);
        using var boldFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);

        g.DrawString("PHÂN BỐ LƯỢT KHÁCH THEO KHUNG GIỜ", titleFont, Brushes.Navy, 12, 8);

        if (_data.Count == 0)
        {
            g.DrawString("Chưa có dữ liệu.", textFont, Brushes.Gray, 20, Height / 2);
            return;
        }

        int left = 40, right = 20, top = 46, bottom = 42;
        int chartW = Math.Max(50, Width - left - right);
        int chartH = Math.Max(50, Height - top - bottom);
        int maxVal = Math.Max(1, _data.Max(x => x.SoLuotMo));

        g.DrawLine(Pens.Gray, left, top, left, top + chartH);
        g.DrawLine(Pens.Gray, left, top + chartH, left + chartW, top + chartH);

        float slotW = (float)chartW / _data.Count;
        float barW = Math.Min(64f, slotW * 0.52f);

        for (int i = 0; i < _data.Count; i++)
        {
            var item = _data[i];
            float x = left + i * slotW + (slotW - barW) / 2f;
            float h = (float)item.SoLuotMo / maxVal * (chartH - 18);
            float y = top + chartH - h;

            using var brush = new SolidBrush(Palette[i % Palette.Length]);
            g.FillRectangle(brush, x, y, barW, h);

            string vText = $"{item.SoLuotMo} lượt";
            var vSz = g.MeasureString(vText, boldFont);
            g.DrawString(vText, boldFont, Brushes.Black, x + (barW - vSz.Width) / 2f, y - 18);

            var lSz = g.MeasureString(item.KhungGio, textFont);
            g.DrawString(item.KhungGio, textFont, Brushes.Black, x + (barW - lSz.Width) / 2f, top + chartH + 8);
        }
    }
}
