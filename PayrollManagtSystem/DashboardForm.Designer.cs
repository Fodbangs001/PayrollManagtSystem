namespace PayrollManagtSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelStatsContainer;
        private System.Windows.Forms.Panel panelTotalClients;
        private System.Windows.Forms.Panel panelActiveCases;
        private System.Windows.Forms.Panel panelPendingCases;
        private System.Windows.Forms.Panel panelQuickActionsCard;
        private System.Windows.Forms.Label lblTotalClientsValue;
        private System.Windows.Forms.Label lblTotalClientsTitle;
        private System.Windows.Forms.Label lblActiveCasesValue;
        private System.Windows.Forms.Label lblActiveCasesTitle;
        private System.Windows.Forms.Label lblPendingCasesValue;
        private System.Windows.Forms.Label lblPendingCasesTitle;
        private System.Windows.Forms.Label lblQuickActionsCardTitle;
        private System.Windows.Forms.Panel panelQuickActions;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnNewCase;
        private System.Windows.Forms.Button btnAddPayment;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStripMenuItem dashboardMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem casesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem appointmentsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paymentsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutMenuItem;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            panelStatsContainer = new Panel();
            panelTotalClients = new Panel();
            lblTotalClientsValue = new Label();
            lblTotalClientsTitle = new Label();
            panelActiveCases = new Panel();
            lblActiveCasesValue = new Label();
            lblActiveCasesTitle = new Label();
            panelPendingCases = new Panel();
            lblPendingCasesValue = new Label();
            lblPendingCasesTitle = new Label();
            panelQuickActionsCard = new Panel();
            panelQuickActions = new Panel();
            btnAddClient = new Button();
            btnNewCase = new Button();
            btnAddPayment = new Button();
            btnAppointments = new Button();
            lblQuickActionsCardTitle = new Label();
            mainMenu = new MenuStrip();
            dashboardMenuItem = new ToolStripMenuItem();
            clientsMenuItem = new ToolStripMenuItem();
            casesMenuItem = new ToolStripMenuItem();
            appointmentsMenuItem = new ToolStripMenuItem();
            paymentsMenuItem = new ToolStripMenuItem();
            logoutMenuItem = new ToolStripMenuItem();
            panelHeader.SuspendLayout();
            panelStatsContainer.SuspendLayout();
            panelTotalClients.SuspendLayout();
            panelActiveCases.SuspendLayout();
            panelPendingCases.SuspendLayout();
            panelQuickActionsCard.SuspendLayout();
            panelQuickActions.SuspendLayout();
            mainMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.BackColor = Color.FromArgb(18, 18, 18);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Location = new Point(0, 28);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 60);
            panelHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.Location = new Point(24, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(157, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";
            // 
            // panelStatsContainer
            // 
            panelStatsContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelStatsContainer.BackColor = Color.FromArgb(15, 15, 15);
            panelStatsContainer.Controls.Add(panelTotalClients);
            panelStatsContainer.Controls.Add(panelActiveCases);
            panelStatsContainer.Controls.Add(panelPendingCases);
            panelStatsContainer.Controls.Add(panelQuickActionsCard);
            panelStatsContainer.Location = new Point(24, 104);
            panelStatsContainer.Name = "panelStatsContainer";
            panelStatsContainer.Size = new Size(1050, 210);
            panelStatsContainer.TabIndex = 2;
            // 
            // panelTotalClients
            // 
            panelTotalClients.BackColor = Color.FromArgb(30, 30, 30);
            panelTotalClients.BorderStyle = BorderStyle.FixedSingle;
            panelTotalClients.Controls.Add(lblTotalClientsValue);
            panelTotalClients.Controls.Add(lblTotalClientsTitle);
            panelTotalClients.Location = new Point(10, 10);
            panelTotalClients.Name = "panelTotalClients";
            panelTotalClients.Size = new Size(240, 90);
            panelTotalClients.TabIndex = 0;
            // 
            // lblTotalClientsValue
            // 
            lblTotalClientsValue.AutoSize = true;
            lblTotalClientsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalClientsValue.ForeColor = Color.Gold;
            lblTotalClientsValue.Location = new Point(12, 8);
            lblTotalClientsValue.Name = "lblTotalClientsValue";
            lblTotalClientsValue.Size = new Size(40, 46);
            lblTotalClientsValue.TabIndex = 1;
            lblTotalClientsValue.Text = "0";
            // 
            // lblTotalClientsTitle
            // 
            lblTotalClientsTitle.AutoSize = true;
            lblTotalClientsTitle.Font = new Font("Segoe UI", 10F);
            lblTotalClientsTitle.ForeColor = Color.Gainsboro;
            lblTotalClientsTitle.Location = new Point(14, 54);
            lblTotalClientsTitle.Name = "lblTotalClientsTitle";
            lblTotalClientsTitle.Size = new Size(102, 23);
            lblTotalClientsTitle.TabIndex = 0;
            lblTotalClientsTitle.Text = "Total Clients";
            // 
            // panelActiveCases
            // 
            panelActiveCases.BackColor = Color.FromArgb(30, 30, 30);
            panelActiveCases.BorderStyle = BorderStyle.FixedSingle;
            panelActiveCases.Controls.Add(lblActiveCasesValue);
            panelActiveCases.Controls.Add(lblActiveCasesTitle);
            panelActiveCases.Location = new Point(270, 10);
            panelActiveCases.Name = "panelActiveCases";
            panelActiveCases.Size = new Size(240, 90);
            panelActiveCases.TabIndex = 1;
            // 
            // lblActiveCasesValue
            // 
            lblActiveCasesValue.AutoSize = true;
            lblActiveCasesValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblActiveCasesValue.ForeColor = Color.Gold;
            lblActiveCasesValue.Location = new Point(12, 8);
            lblActiveCasesValue.Name = "lblActiveCasesValue";
            lblActiveCasesValue.Size = new Size(40, 46);
            lblActiveCasesValue.TabIndex = 1;
            lblActiveCasesValue.Text = "0";
            // 
            // lblActiveCasesTitle
            // 
            lblActiveCasesTitle.AutoSize = true;
            lblActiveCasesTitle.Font = new Font("Segoe UI", 10F);
            lblActiveCasesTitle.ForeColor = Color.Gainsboro;
            lblActiveCasesTitle.Location = new Point(14, 54);
            lblActiveCasesTitle.Name = "lblActiveCasesTitle";
            lblActiveCasesTitle.Size = new Size(104, 23);
            lblActiveCasesTitle.TabIndex = 0;
            lblActiveCasesTitle.Text = "Active Cases";
            // 
            // panelPendingCases
            // 
            panelPendingCases.BackColor = Color.FromArgb(30, 30, 30);
            panelPendingCases.BorderStyle = BorderStyle.FixedSingle;
            panelPendingCases.Controls.Add(lblPendingCasesValue);
            panelPendingCases.Controls.Add(lblPendingCasesTitle);
            panelPendingCases.Location = new Point(530, 10);
            panelPendingCases.Name = "panelPendingCases";
            panelPendingCases.Size = new Size(240, 90);
            panelPendingCases.TabIndex = 2;
            // 
            // lblPendingCasesValue
            // 
            lblPendingCasesValue.AutoSize = true;
            lblPendingCasesValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblPendingCasesValue.ForeColor = Color.Gold;
            lblPendingCasesValue.Location = new Point(12, 8);
            lblPendingCasesValue.Name = "lblPendingCasesValue";
            lblPendingCasesValue.Size = new Size(40, 46);
            lblPendingCasesValue.TabIndex = 1;
            lblPendingCasesValue.Text = "0";
            // 
            // lblPendingCasesTitle
            // 
            lblPendingCasesTitle.AutoSize = true;
            lblPendingCasesTitle.Font = new Font("Segoe UI", 10F);
            lblPendingCasesTitle.ForeColor = Color.Gainsboro;
            lblPendingCasesTitle.Location = new Point(14, 54);
            lblPendingCasesTitle.Name = "lblPendingCasesTitle";
            lblPendingCasesTitle.Size = new Size(120, 23);
            lblPendingCasesTitle.TabIndex = 0;
            lblPendingCasesTitle.Text = "Pending Cases";
            // 
            // panelQuickActionsCard
            // 
            panelQuickActionsCard.BackColor = Color.FromArgb(30, 30, 30);
            panelQuickActionsCard.BorderStyle = BorderStyle.FixedSingle;
            panelQuickActionsCard.Controls.Add(panelQuickActions);
            panelQuickActionsCard.Controls.Add(lblQuickActionsCardTitle);
            panelQuickActionsCard.Location = new Point(10, 110);
            panelQuickActionsCard.Name = "panelQuickActionsCard";
            panelQuickActionsCard.Size = new Size(760, 90);
            panelQuickActionsCard.TabIndex = 3;
            // 
            // panelQuickActions
            // 
            panelQuickActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelQuickActions.Controls.Add(btnAddClient);
            panelQuickActions.Controls.Add(btnNewCase);
            panelQuickActions.Controls.Add(btnAddPayment);
            panelQuickActions.Controls.Add(btnAppointments);
            panelQuickActions.Location = new Point(12, 35);
            panelQuickActions.Name = "panelQuickActions";
            panelQuickActions.Size = new Size(730, 45);
            panelQuickActions.TabIndex = 1;
            // 
            // btnAddClient
            // 
            btnAddClient.BackColor = Color.Goldenrod;
            btnAddClient.FlatAppearance.BorderSize = 0;
            btnAddClient.FlatStyle = FlatStyle.Flat;
            btnAddClient.ForeColor = Color.Black;
            btnAddClient.Location = new Point(0, 0);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(110, 40);
            btnAddClient.TabIndex = 0;
            btnAddClient.Text = "Add Client";
            btnAddClient.UseVisualStyleBackColor = false;
            // 
            // btnNewCase
            // 
            btnNewCase.BackColor = Color.Teal;
            btnNewCase.FlatAppearance.BorderSize = 0;
            btnNewCase.FlatStyle = FlatStyle.Flat;
            btnNewCase.ForeColor = Color.White;
            btnNewCase.Location = new Point(120, 0);
            btnNewCase.Name = "btnNewCase";
            btnNewCase.Size = new Size(110, 40);
            btnNewCase.TabIndex = 1;
            btnNewCase.Text = "New Case";
            btnNewCase.UseVisualStyleBackColor = false;
            // 
            // btnAddPayment
            // 
            btnAddPayment.BackColor = Color.MidnightBlue;
            btnAddPayment.FlatAppearance.BorderSize = 0;
            btnAddPayment.FlatStyle = FlatStyle.Flat;
            btnAddPayment.ForeColor = Color.White;
            btnAddPayment.Location = new Point(240, 0);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(130, 40);
            btnAddPayment.TabIndex = 2;
            btnAddPayment.Text = "Add Payment";
            btnAddPayment.UseVisualStyleBackColor = false;
            // 
            // btnAppointments
            // 
            btnAppointments.BackColor = Color.DimGray;
            btnAppointments.FlatAppearance.BorderSize = 0;
            btnAppointments.FlatStyle = FlatStyle.Flat;
            btnAppointments.ForeColor = Color.White;
            btnAppointments.Location = new Point(380, 0);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(140, 40);
            btnAppointments.TabIndex = 3;
            btnAppointments.Text = "Appointments";
            btnAppointments.UseVisualStyleBackColor = false;
            // 
            // lblQuickActionsCardTitle
            // 
            lblQuickActionsCardTitle.AutoSize = true;
            lblQuickActionsCardTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQuickActionsCardTitle.ForeColor = Color.Gold;
            lblQuickActionsCardTitle.Location = new Point(12, 8);
            lblQuickActionsCardTitle.Name = "lblQuickActionsCardTitle";
            lblQuickActionsCardTitle.Size = new Size(120, 23);
            lblQuickActionsCardTitle.TabIndex = 0;
            lblQuickActionsCardTitle.Text = "Quick Actions";
            // 
            // mainMenu
            // 
            mainMenu.BackColor = Color.FromArgb(25, 25, 25);
            mainMenu.ForeColor = Color.Gainsboro;
            mainMenu.ImageScalingSize = new Size(20, 20);
            mainMenu.Items.AddRange(new ToolStripItem[] { dashboardMenuItem, clientsMenuItem, casesMenuItem, appointmentsMenuItem, paymentsMenuItem, logoutMenuItem });
            mainMenu.Location = new Point(0, 0);
            mainMenu.Name = "mainMenu";
            mainMenu.Size = new Size(1100, 28);
            mainMenu.TabIndex = 0;
            mainMenu.Text = "menuStrip1";
            // 
            // dashboardMenuItem
            // 
            dashboardMenuItem.Name = "dashboardMenuItem";
            dashboardMenuItem.Size = new Size(96, 24);
            dashboardMenuItem.Text = "Dashboard";
            // 
            // clientsMenuItem
            // 
            clientsMenuItem.Name = "clientsMenuItem";
            clientsMenuItem.Size = new Size(67, 24);
            clientsMenuItem.Text = "Clients";
            // 
            // casesMenuItem
            // 
            casesMenuItem.Name = "casesMenuItem";
            casesMenuItem.Size = new Size(60, 24);
            casesMenuItem.Text = "Cases";
            // 
            // appointmentsMenuItem
            // 
            appointmentsMenuItem.Name = "appointmentsMenuItem";
            appointmentsMenuItem.Size = new Size(117, 24);
            appointmentsMenuItem.Text = "Appointments";
            // 
            // paymentsMenuItem
            // 
            paymentsMenuItem.Name = "paymentsMenuItem";
            paymentsMenuItem.Size = new Size(85, 24);
            paymentsMenuItem.Text = "Payments";
            // 
            // logoutMenuItem
            // 
            logoutMenuItem.Alignment = ToolStripItemAlignment.Right;
            logoutMenuItem.Name = "logoutMenuItem";
            logoutMenuItem.Size = new Size(70, 24);
            logoutMenuItem.Text = "Logout";
            logoutMenuItem.Click += LogoutMenuItem_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(12, 12, 12);
            ClientSize = new Size(1100, 650);
            Controls.Add(panelStatsContainer);
            Controls.Add(panelHeader);
            Controls.Add(mainMenu);
            ForeColor = Color.White;
            MainMenuStrip = mainMenu;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            FormClosed += DashboardForm_FormClosed;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelStatsContainer.ResumeLayout(false);
            panelTotalClients.ResumeLayout(false);
            panelTotalClients.PerformLayout();
            panelActiveCases.ResumeLayout(false);
            panelActiveCases.PerformLayout();
            panelPendingCases.ResumeLayout(false);
            panelPendingCases.PerformLayout();
            panelQuickActionsCard.ResumeLayout(false);
            panelQuickActionsCard.PerformLayout();
            panelQuickActions.ResumeLayout(false);
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
