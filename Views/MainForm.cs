using AirTicketsClient.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace AirTicketsClient
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        private readonly MainViewModel _viewModel;
        private readonly IServiceProvider _serviceProvider;


        public MainForm(MainViewModel viewModel, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _serviceProvider = serviceProvider;

            btnFlights.Command = _viewModel.OpenFlightsCommand;

            _viewModel.Navigation.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(INavigationService.CurrentViewModel))
                    UpdateContent(_viewModel.Navigation.CurrentViewModel);
            };

            SetupMenuButtons();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UpdateContent(ObservableObject? vm)
        {
            mainSplitContainer.Panel2.Controls.Clear();
            if (vm == null) return;

            UserControl view = vm switch
            {
                FlightsViewModel => _serviceProvider.GetRequiredService<FlightsView>(),
                _ => throw new NotSupportedException($"View для {vm.GetType().Name} не найден.")
            };

            view.Dock = DockStyle.Fill;
            mainSplitContainer.Panel2.Controls.Add(view);
        }

        private void SetupMenuButtons()
        {
            menuFlowLayoutPanel.Resize += (s, e) => AdjustMenuButtonsWidth();

            AdjustMenuButtonsWidth();
        }

        private void AdjustMenuButtonsWidth()
        {
            menuFlowLayoutPanel.SuspendLayout();

            int availableWidth = menuFlowLayoutPanel.ClientSize.Width - menuFlowLayoutPanel.Padding.Horizontal;

            foreach (Control control in menuFlowLayoutPanel.Controls)
            {
                control.Width = availableWidth - control.Margin.Horizontal;
            }

            menuFlowLayoutPanel.ResumeLayout();
        }
    }
}
