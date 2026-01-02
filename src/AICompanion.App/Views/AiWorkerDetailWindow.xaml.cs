using System.Windows;
using AICompanion.App.Models;

namespace AICompanion.App.Views;

public partial class AiWorkerDetailWindow : Window
{
    public AiWorkerDetailWindow(AiWorker worker)
    {
        InitializeComponent();

        TxtName.Text = worker.Name;
        TxtWorkerId.Text = $"ID: {worker.WorkerId}";
        TxtTeam.Text = $"Team: {worker.TeamName}";
        TxtStatus.Text = worker.Status;
        TxtEnergy.Text = $"{worker.EnergyLevel}%";
        TxtCurrentTask.Text = worker.AssignedTask?.Title ?? "No task assigned";
    }
}
