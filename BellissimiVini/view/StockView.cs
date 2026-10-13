using BellissimiVini.Models;
using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class StockView : Form
{
    private readonly StockViewModel _viewModel;
    private readonly DataGridView _bouteillesGrid;
    private readonly Label _statusLabel;

    public StockView(StockViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));

        groupBox1.Controls.Clear();
        groupBox1.Text = "Bouteilles";
        _bouteillesGrid = CreateBouteillesGrid();
        groupBox1.Controls.Add(_bouteillesGrid);

        _statusLabel = new Label
        {
            AutoSize = true,
            Location = new Point(groupBox1.Left + 4, groupBox1.Top - 26),
            ForeColor = Color.Firebrick
        };
        Controls.Add(_statusLabel);

        _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        btn_close.Click += (_, _) => Application.Exit();
        btn_back.Click += (_, _) => Close();
    }

    private static DataGridView CreateBouteillesGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false
        };

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.Id_Bouteille),
            HeaderText = "Identifiant",
            FillWeight = 12
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.CodeBarre),
            HeaderText = "Code-barres",
            FillWeight = 20
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.DateEntree),
            HeaderText = "Date d’entrée",
            DefaultCellStyle = { Format = "dd/MM/yyyy" },
            FillWeight = 18
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.Nom),
            HeaderText = "Nom",
            FillWeight = 22
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.Description),
            HeaderText = "Description",
            FillWeight = 38
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.Prix),
            HeaderText = "Prix",
            DefaultCellStyle = { Format = "C2" },
            FillWeight = 14
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.Region),
            HeaderText = "Région",
            FillWeight = 18
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Bouteille.Types),
            HeaderText = "Type(s)",
            FillWeight = 20
        });

        return grid;
    }

    private void ViewModel_PropertyChanged(object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StockViewModel.Bouteilles))
        {
            _bouteillesGrid.DataSource = _viewModel.Bouteilles;
        }

        if (e.PropertyName == nameof(StockViewModel.StatusMessage))
        {
            _statusLabel.Text = _viewModel.StatusMessage;
        }
    }

    private async void stock_Load(object sender, EventArgs e)
    {
        comboBox_Type.DataSource = _viewModel.SearchFields;
        comboBox_Type.SelectedIndex = 0;
        await _viewModel.LoadBouteillesCommand.ExecuteAsync(null);
    }

    private void comboBox_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBox_Type.SelectedItem is string selectedField)
        {
            _viewModel.SelectedSearchField = selectedField;
        }
    }

    private void textBox_recherche_TextChanged(object sender, EventArgs e)
    {
        _viewModel.SearchKeyword = textBox_recherche.Text;
    }

    private async void bouton_recherche_Click(object sender, EventArgs e)
    {
        await _viewModel.SearchCommand.ExecuteAsync(null);
    }

    private async void bouton_effacer_Click(object sender, EventArgs e)
    {
        textBox_recherche.Clear();
        comboBox_Type.SelectedIndex = 0;
        comboBox_Trie.SelectedIndex = -1;
        await _viewModel.ResetSearchCommand.ExecuteAsync(null);
    }
}
