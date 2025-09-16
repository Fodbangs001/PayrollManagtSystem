using System;
using System.Windows.Forms;

namespace PayrollManagtSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            // Wire navigation events
            clientsMenuItem.Click += (_, _) => OpenModule(new ClientsForm());
            casesMenuItem.Click += (_, _) => OpenModule(new CasesForm());
            appointmentsMenuItem.Click += (_, _) => OpenModule(new AppointmentsForm());
            paymentsMenuItem.Click += (_, _) => OpenModule(new PaymentsForm());
            // Quick action buttons
            btnAddClient.Click += (_, _) => OpenModule(new ClientsForm());
            btnNewCase.Click += (_, _) => OpenModule(new CasesForm());
            btnAppointments.Click += (_, _) => OpenModule(new AppointmentsForm());
            btnAddPayment.Click += (_, _) => OpenModule(new PaymentsForm());
        }

        private void OpenModule(Form moduleForm)
        {
            moduleForm.StartPosition = FormStartPosition.CenterParent;
            moduleForm.Owner = this;
            moduleForm.Show();
        }

        private void LogoutMenuItem_Click(object? sender, EventArgs e)
        {
            // Return to login
            Owner?.Show();
            Close();
        }

        private void DashboardForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // Ensure application exits if dashboard was main window
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }
    }
}
