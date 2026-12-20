using System.ComponentModel;
using Tyuiu.FilippovaVD.Sprint7.Project.V8.Lib;

namespace Tyuiu.FilippovaVD.Sprint7.Project.V8
{
    public partial class MainForm : Form
    {
        private readonly BindingList<Trip> allTrips = new();
        private readonly BindingSource source = new();
        private readonly TripService service = new();
        private readonly CsvTripRepository repository = new();

        private DataGridView grid = null!;
        private TextBox textBoxSearch_VD = null!;
        private ComboBox comboCondition_VD = null!;
        private Label labelStatus_VD = null!;
        private Label labelStats_VD = null!;

        private string? sortProperty;
        private bool sortAscending = true;

        public MainForm()
        {
            Name = "formMain_VD";
            Text = "Автотранспортное предприятие — учёт рейсов";

            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1400, 800);
            MinimumSize = new Size(1000, 600);

            Font = new Font("Segoe UI", 9);
            BackColor = Color.White;

            BuildInterface();

            source.DataSource = allTrips;
            grid.DataSource = source;

            AddDemoData();
            ApplyView();
        }

        private void BuildInterface()
        {
            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");

            fileMenu.DropDownItems.Add(
                "Открыть CSV",
                null,
                (_, _) => LoadCsv());

            fileMenu.DropDownItems.Add(
                "Сохранить CSV",
                null,
                (_, _) => SaveCsv());

            fileMenu.DropDownItems.Add(
                "Выход",
                null,
                (_, _) => Close());

            menu.Items.Add(fileMenu);

            Controls.Add(menu);
            MainMenuStrip = menu;

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 1,
                RowCount = 4
            };

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30));

            Controls.Add(root);
        }
    }
}
