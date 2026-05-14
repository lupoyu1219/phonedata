using System.Text;

namespace PhoneDataWinForms;

public sealed class MainForm : Form
{
    private readonly TextBox _txtPhone = new() { Width = 220 };
    private readonly Button _btnQuery = new() { Text = "查詢", Width = 100 };
    private readonly Label _lblVirtual = new() { AutoSize = true, Font = new Font("Microsoft JhengHei", 10, FontStyle.Bold) };
    private readonly TextBox _txtResult = new()
    {
        Multiline = true,
        ReadOnly = true,
        Width = 420,
        Height = 180,
        ScrollBars = ScrollBars.Vertical
    };

    private readonly PhoneDataLookup _lookup;

    public MainForm(PhoneDataLookup lookup)
    {
        _lookup = lookup;
        Text = "Phone.dat 手機號碼查詢 (C# WinForms)";
        Width = 480;
        Height = 340;
        StartPosition = FormStartPosition.CenterScreen;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12),
            AutoSize = true
        };

        layout.Controls.Add(new Label { Text = "輸入手機號碼：", AutoSize = true }, 0, 0);
        layout.Controls.Add(_txtPhone, 1, 0);
        layout.Controls.Add(_btnQuery, 1, 1);
        layout.Controls.Add(_lblVirtual, 1, 2);
        layout.Controls.Add(_txtResult, 0, 3);
        layout.SetColumnSpan(_txtResult, 2);

        Controls.Add(layout);

        _btnQuery.Click += (_, _) => QueryPhone();
        _txtPhone.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                QueryPhone();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        };
    }

    private void QueryPhone()
    {
        try
        {
            var number = _txtPhone.Text.Trim();
            var result = _lookup.Find(number);

            _lblVirtual.Text = result.IsVirtualOperator
                ? "⚠ 此號段為虛擬運營商"
                : "✅ 此號段非虛擬運營商";
            _lblVirtual.ForeColor = result.IsVirtualOperator ? Color.OrangeRed : Color.ForestGreen;

            var sb = new StringBuilder();
            sb.AppendLine($"PhoneNum: {result.PhoneNum}");
            sb.AppendLine($"Province: {result.Province}");
            sb.AppendLine($"City: {result.City}");
            sb.AppendLine($"ZipCode: {result.ZipCode}");
            sb.AppendLine($"AreaZone: {result.AreaZone}");
            sb.AppendLine($"CardType: {result.CardType}");
            _txtResult.Text = sb.ToString();
        }
        catch (Exception ex)
        {
            _lblVirtual.Text = "";
            _txtResult.Text = "查詢失敗：" + ex.Message;
        }
    }
}
