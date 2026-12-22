using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using Tyuiu.FilippovaVD.Sprint7.Project.V8.Lib;

namespace Tyuiu.FilippovaVD.Sprint7.Project.V8;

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

        SetRussianColumnHeaders();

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

        Label title = new Label
        {
            Text = "УЧЁТ АВТОТРАНСПОРТНЫХ РЕЙСОВ",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.DarkBlue,
            AutoSize = true,
            Location = new Point(5, 10)
        };

        root.Controls.Add(title, 0, 0);

        FlowLayoutPanel toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true
        };

        toolbar.Controls.Add(MakeButton(
            "Добавить",
            "buttonAddTrip_VD",
            (_, _) => AddTrip()));

        toolbar.Controls.Add(MakeButton(
            "Изменить",
            "buttonEditTrip_VD",
            (_, _) => EditTrip()));

        toolbar.Controls.Add(MakeButton(
            "Удалить",
            "buttonDeleteTrip_VD",
            (_, _) => DeleteTrip()));

        toolbar.Controls.Add(MakeButton(
            "Открыть CSV",
            "buttonOpenCsv_VD",
            (_, _) => LoadCsv()));

        toolbar.Controls.Add(MakeButton(
            "Сохранить CSV",
            "buttonSaveCsv_VD",
            (_, _) => SaveCsv()));

        toolbar.Controls.Add(MakeButton(
            "Статистика",
            "buttonStatistics_VD",
            (_, _) => ShowStatistics()));

        root.Controls.Add(toolbar, 0, 1);

        TableLayoutPanel content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };

        content.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 45)); content.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        content.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 100));

        root.Controls.Add(content, 0, 2);

        FlowLayoutPanel filter = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false
        };

        filter.Controls.Add(new Label
        {
            Text = "Поиск:",
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 0)
        });

        textBoxSearch_VD = new TextBox
        {
            Name = "textBoxSearch_VD",
            Width = 250,
            PlaceholderText = "Введите данные для поиска"
        };

        textBoxSearch_VD.TextChanged +=
            (_, _) => ApplyView();

        filter.Controls.Add(textBoxSearch_VD);

        filter.Controls.Add(new Label
        {
            Text = "Состояние:",
            AutoSize = true,
            Padding = new Padding(10, 8, 0, 0)
        });

        comboCondition_VD = new ComboBox
        {
            Name = "comboCondition_VD",
            Width = 160,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        comboCondition_VD.Items.AddRange(new object[]
        {
            "Все состояния",
            "Исправен",
            "На ремонте",
            "Неисправен"
        });

        comboCondition_VD.SelectedIndex = 0;

        comboCondition_VD.SelectedIndexChanged +=
            (_, _) => ApplyView();

        filter.Controls.Add(comboCondition_VD);

        content.Controls.Add(filter, 0, 0);

        grid = new DataGridView
        {
            Name = "dataGridViewTrips_VD",
            Dock = DockStyle.Fill,

            AutoGenerateColumns = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,

            ReadOnly = true,

            SelectionMode =
                DataGridViewSelectionMode.FullRowSelect,

            MultiSelect = false,

            AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells,

            BackgroundColor = Color.White,
            RowHeadersVisible = false
        };

        grid.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.ColumnIndex < 0)
                return;

            string property =
                grid.Columns[e.ColumnIndex].DataPropertyName;

            if (string.IsNullOrWhiteSpace(property))
                return;

            if (sortProperty == property)
                sortAscending = !sortAscending;
            else
            {
                sortProperty = property;
                sortAscending = true;
            }

            ApplyView();
        };

        content.Controls.Add(grid, 0, 1);

        labelStats_VD = new Label
        {
            Name = "labelStats_VD",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10),
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(8)
        };

        content.Controls.Add(labelStats_VD, 0, 2);

        StatusStrip status = new StatusStrip();

        labelStatus_VD = new Label
        {
            Text = "Готово",
            AutoSize = true
        };

        status.Items.Add(
            new ToolStripStatusLabel("Проект: Tyuiu.FilippovaVD.Sprint7.Project.V8"));

        status.Items.Add(
            new ToolStripStatusLabel { Spring = true });

        status.Items.Add(
            new ToolStripControlHost(labelStatus_VD));

        root.Controls.Add(status, 0, 3);
    }

    private Button MakeButton(
        string text,
        string name,
        EventHandler click)
    {
        Button button = new Button
        {
            Name = name,
            Text = text,
            Width = 120,
            Height = 35,
            Margin = new Padding(4)
        };

        button.Click += click;

        return button;
    }

    private void AddDemoData()
    {
        allTrips.Add(new Trip
        {
            CarNumber = "А123ВС72",
            CarBrand = "ГАЗель Next",
            TechnicalCondition = "Исправен",
            CarLocation = "Тюмень",

            AverageSpeed = 50,
            LoadCapacity = 5,
            FuelConsumptionPer100Km = 18,

            DriverPersonnelNumber = "001",
            DriverFullName = "Иванов Иван Иванович",

            DriverBirthDate = new DateTime(1988, 4, 12),
            DriverExperienceYears = 12,
            DriverSalary = 65000,

            DepartureDate = DateTime.Today.AddDays(-2),
            ArrivalDate = DateTime.Today.AddDays(-2),

            Destination = "Тобольск",
            DistanceKm = 245,
            FuelUsedLitres = 30.6m,
            CargoMassTons = 1.1m
        });

        allTrips.Add(new Trip
        {
            CarNumber = "В456ОР72",
            CarBrand = "КАМАЗ",
            TechnicalCondition = "Исправен",
            CarLocation = "Тюмень",

            AverageSpeed = 60,
            LoadCapacity = 10,
            FuelConsumptionPer100Km = 25,

            DriverPersonnelNumber = "002",
            DriverFullName = "Петров Пётр Сергеевич",

            DriverBirthDate = new DateTime(1982, 8, 3),
            DriverExperienceYears = 18,
            DriverSalary = 82000,

            DepartureDate = DateTime.Today.AddDays(-1),
            ArrivalDate = DateTime.Today,

            Destination = "Ишим",
            DistanceKm = 310,
            FuelUsedLitres = 86.8m,
            CargoMassTons = 7.5m
        });
    }

    private void ApplyView()
    {
        var filtered = service.Search(
            allTrips,
            textBoxSearch_VD.Text);

        filtered = service.FilterByCondition(
            filtered,
            comboCondition_VD.SelectedItem?.ToString()
                ?? "Все состояния");

        if (!string.IsNullOrEmpty(sortProperty))
        {
            var property = typeof(Trip).GetProperty(sortProperty);

            if (property != null)
            {
                filtered = sortAscending
                    ? filtered.OrderBy(t =>
                        property.GetValue(t)).ToList()
                    : filtered.OrderByDescending(t =>
                        property.GetValue(t)).ToList();
            }
        }

        source.DataSource = new BindingList<Trip>(filtered);

        UpdateStatistics(filtered);

        labelStatus_VD.Text =
            $"Записей: {filtered.Count} из {allTrips.Count}";
    }

    private void UpdateStatistics(IEnumerable<Trip>? items = null)
    {
        var statistics = service.GetStatistics(items ?? allTrips);

        labelStats_VD.Text =
            $"Количество рейсов: {statistics.Count}\n" +
            $"Общий пробег: {statistics.TotalDistance:N2} км\n" +
            $"Средний пробег: {statistics.AverageDistance:N2} км\n" +
            $"Топливо: {statistics.TotalFuel:N2} л\n" +
            $"Масса груза: {statistics.TotalCargo:N2} т";
    }

    private Trip? SelectedTrip()
    {
        return grid.CurrentRow?.DataBoundItem as Trip;
    }

    private void AddTrip()
    {
        using TripEditForm dialog = new TripEditForm();

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            allTrips.Add(dialog.ResultTrip);
            ApplyView();
        }
    }

    private void EditTrip()
    {
        Trip? trip = SelectedTrip();

        if (trip == null)
        {
            MessageBox.Show("Выберите рейс в таблице.");
            return;
        }

        using TripEditForm dialog = new TripEditForm(trip);

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            int index = allTrips.IndexOf(trip);

            if (index >= 0)
                allTrips[index] = dialog.ResultTrip;

            ApplyView();
        }
    }

    private void DeleteTrip()
    {
        Trip? trip = SelectedTrip();

        if (trip == null)
        {
            MessageBox.Show("Выберите рейс в таблице.");
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Удалить выбранный рейс?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            allTrips.Remove(trip);
            ApplyView();
        }
    }

    private void LoadCsv()
    {
        using OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "CSV-файлы (*.csv)|*.csv"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var loaded = repository.Load(dialog.FileName);

            allTrips.Clear();

            foreach (Trip trip in loaded)
                allTrips.Add(trip);

            ApplyView();

            MessageBox.Show("Данные успешно загружены.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка загрузки файла:\n" + ex.Message);
        }
    }

    private void SaveCsv()
    {
        using SaveFileDialog dialog = new SaveFileDialog
        {
            Filter = "CSV-файлы (*.csv)|*.csv",
            FileName = "Рейсы.csv"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            repository.Save(dialog.FileName, allTrips);

            MessageBox.Show("Данные успешно сохранены.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка сохранения:\n" + ex.Message);
        }
    }

    private void ShowStatistics()
    {
        var s = service.GetStatistics(allTrips);

        MessageBox.Show(
            $"Количество рейсов: {s.Count}\n" +
            $"Общий пробег: {s.TotalDistance:N2} км\n" +
            $"Средний пробег: {s.AverageDistance:N2} км\n" +
            $"Минимальный пробег: {s.MinDistance:N2} км\n" +
            $"Максимальный пробег: {s.MaxDistance:N2} км\n" +
            $"Расход топлива: {s.TotalFuel:N2} л\n" +
            $"Масса груза: {s.TotalCargo:N2} т",
            "Статистика",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
    public class TripEditForm : Form
    {
        private TextBox[] fields = new TextBox[15];

        private DateTimePicker birthDate = new DateTimePicker();
        private DateTimePicker departureDate = new DateTimePicker();
        private DateTimePicker arrivalDate = new DateTimePicker();

        public Trip ResultTrip { get; private set; }

        public TripEditForm() : this(new Trip())
        {
        }

        public TripEditForm(Trip trip)
        {
            ResultTrip = trip;

            Text = "Добавление / редактирование рейса";
            Size = new Size(650, 850);
            MinimumSize = new Size(550, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            BuildForm();
            LoadTrip();
        }

        private void BuildForm()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                AutoScroll = true,
                Padding = new Padding(15)
            };

            panel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40));

            panel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60));

            Controls.Add(panel);

            string[] names =
            {
            "Государственный номер",
            "Марка автомобиля",
            "Техническое состояние",
            "Местонахождение автомобиля",
            "Средняя скорость",
            "Грузоподъёмность",
            "Расход топлива на 100 км",
            "Табельный номер водителя",
            "ФИО водителя",
            "Стаж водителя (лет)",
            "Заработная плата",
            "Место назначения",
            "Расстояние (км)",
            "Использовано топлива (л)",
            "Масса груза (т)"
        };

            for (int i = 0; i < names.Length; i++)
            {
                AddTextRow(panel, names[i], i);
            }

            AddDateRow(panel, "Дата рождения водителя", birthDate);
            AddDateRow(panel, "Дата отправления", departureDate);
            AddDateRow(panel, "Дата прибытия", arrivalDate);

            Button saveButton = new Button
            {
                Text = "Сохранить",
                Height = 40,
                Dock = DockStyle.Fill,
                BackColor = Color.LightSteelBlue
            };

            saveButton.Click += SaveTrip;

            panel.RowCount++;
            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            panel.Controls.Add(saveButton, 1, panel.RowCount - 1);
        }

        private void AddTextRow(
            TableLayoutPanel panel,
            string title,
            int index)
        {
            int row = panel.RowCount;

            panel.RowCount++;
            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            Label label = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            fields[index] = new TextBox
            {
                Dock = DockStyle.Fill
            };

            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(fields[index], 1, row);
        }

        private void AddDateRow(
            TableLayoutPanel panel,
            string title,
            DateTimePicker picker)
        {
            int row = panel.RowCount;

            panel.RowCount++;
            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            Label label = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            picker.Format = DateTimePickerFormat.Short;
            picker.Dock = DockStyle.Fill;

            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(picker, 1, row);
        }

        private void LoadTrip()
        {
            fields[0].Text = ResultTrip.CarNumber;
            fields[1].Text = ResultTrip.CarBrand; fields[2].Text = ResultTrip.TechnicalCondition;
            fields[3].Text = ResultTrip.CarLocation;

            fields[4].Text = ResultTrip.AverageSpeed.ToString();
            fields[5].Text = ResultTrip.LoadCapacity.ToString();
            fields[6].Text = ResultTrip.FuelConsumptionPer100Km.ToString();

            fields[7].Text = ResultTrip.DriverPersonnelNumber;
            fields[8].Text = ResultTrip.DriverFullName;

            fields[9].Text = ResultTrip.DriverExperienceYears.ToString();
            fields[10].Text = ResultTrip.DriverSalary.ToString();

            fields[11].Text = ResultTrip.Destination;
            fields[12].Text = ResultTrip.DistanceKm.ToString();
            fields[13].Text = ResultTrip.FuelUsedLitres.ToString();
            fields[14].Text = ResultTrip.CargoMassTons.ToString();

            birthDate.Value = ResultTrip.DriverBirthDate;
            departureDate.Value = ResultTrip.DepartureDate;
            arrivalDate.Value = ResultTrip.ArrivalDate;
        }

        private void SaveTrip(object? sender, EventArgs e)
        {
            try
            {
                Trip trip = new Trip
                {
                    CarNumber = fields[0].Text,
                    CarBrand = fields[1].Text,
                    TechnicalCondition = fields[2].Text,
                    CarLocation = fields[3].Text,

                    AverageSpeed = ReadDecimal(4),
                    LoadCapacity = ReadDecimal(5),
                    FuelConsumptionPer100Km = ReadDecimal(6),

                    DriverPersonnelNumber = fields[7].Text,
                    DriverFullName = fields[8].Text,

                    DriverBirthDate = birthDate.Value.Date,

                    DriverExperienceYears = int.Parse(fields[9].Text),
                    DriverSalary = ReadDecimal(10),

                    Destination = fields[11].Text,
                    DistanceKm = ReadDecimal(12),
                    FuelUsedLitres = ReadDecimal(13),
                    CargoMassTons = ReadDecimal(14),

                    DepartureDate = departureDate.Value.Date,
                    ArrivalDate = arrivalDate.Value.Date
                };

                ResultTrip = trip;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch
            {
                MessageBox.Show(
                    "Проверьте правильность введённых числовых значений.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private decimal ReadDecimal(int index)
        {
            if (decimal.TryParse(
                fields[index].Text,
                out decimal value))
            {
                return value;
            }

            throw new FormatException();
        }
    }
    private void SetRussianColumnHeaders()
    {
        string[,] headers =
        {
        { "CarNumber", "Государственный номер" },
        { "CarBrand", "Марка автомобиля" },
        { "TechnicalCondition", "Техническое состояние" },
        { "CarLocation", "Местонахождение" },
        { "AverageSpeed", "Средняя скорость" },
        { "LoadCapacity", "Грузоподъёмность" },
        { "FuelConsumptionPer100Km", "Расход топлива на 100 км" },
        { "DriverPersonnelNumber", "Табельный номер водителя" },
        { "DriverFullName", "ФИО водителя" },
        { "DriverBirthDate", "Дата рождения водителя" },
        { "DriverExperienceYears", "Стаж водителя (лет)" },
        { "DriverSalary", "Заработная плата" },
        { "DepartureDate", "Дата отправления" },
        { "ArrivalDate", "Дата прибытия" },
        { "Destination", "Место назначения" },
        { "DistanceKm", "Расстояние (км)" },
        { "FuelUsedLitres", "Использовано топлива (л)" },
        { "CargoMassTons", "Масса груза (т)" }
    };

        foreach (DataGridViewColumn column in grid.Columns)
        {
            for (int i = 0; i < headers.GetLength(0); i++)
            {
                if (column.Name == headers[i, 0])
                {
                    column.HeaderText = headers[i, 1];
                    break;
                }
            }
        }
    }
}