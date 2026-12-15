using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AirTicketsClient.Views
{
    public partial class FlightsView : UserControl
    {
        private readonly FlightsViewModel _viewModel;
        private readonly BindingSource _bindingSource = new();

        public FlightsView(FlightsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;

            SetupGrid();
            BindViewModel();
        }

        private void SetupGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.Id),
                HeaderText = "id",
                Width = 50
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.FlightCode),
                HeaderText = "Номер рейса",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.DepartureAirportIATACode),
                HeaderText = "Откуда",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.ArrivalAirportIATACode),
                HeaderText = "Куда",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.DepartureDateTime),
                HeaderText = "Время отправления",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.ArrivalDateTime),
                HeaderText = "Время прибытия",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.AirlineName),
                HeaderText = "Авиакомпания",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.PlaneManufacturerCountry),
                HeaderText = "",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                Width = 50
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.PlaneManufaturerName),
                HeaderText = "Самолет",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FlightRowDto.PlaneModelName),
                HeaderText = "",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void BindViewModel()
        {
            _bindingSource.DataSource = _viewModel.Flights;
            dataGridView1.DataSource = _bindingSource;

            loadingProgressBar.DataBindings.Add(
                nameof(Control.Visible),
                _viewModel,
                nameof(FlightsViewModel.IsLoading),
                false,
                DataSourceUpdateMode.OnPropertyChanged
            );

            Load += async (_, _) => await _viewModel.LoadAllCommand.ExecuteAsync(null);
        }
    }
}
