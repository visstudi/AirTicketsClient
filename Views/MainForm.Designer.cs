namespace AirTicketsClient
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            topMenuStrip = new MenuStrip();
            mainSplitContainer = new SplitContainer();
            menuFlowLayoutPanel = new FlowLayoutPanel();
            btnFlights = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).BeginInit();
            mainSplitContainer.Panel1.SuspendLayout();
            mainSplitContainer.Panel2.SuspendLayout();
            mainSplitContainer.SuspendLayout();
            menuFlowLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topMenuStrip
            // 
            topMenuStrip.Location = new Point(0, 0);
            topMenuStrip.Name = "topMenuStrip";
            topMenuStrip.Size = new Size(1264, 24);
            topMenuStrip.TabIndex = 0;
            topMenuStrip.Text = "menuStrip1";
            // 
            // mainSplitContainer
            // 
            mainSplitContainer.Dock = DockStyle.Fill;
            mainSplitContainer.Location = new Point(0, 24);
            mainSplitContainer.Name = "mainSplitContainer";
            // 
            // mainSplitContainer.Panel1
            // 
            mainSplitContainer.Panel1.Controls.Add(menuFlowLayoutPanel);
            // 
            // mainSplitContainer.Panel2
            // 
            mainSplitContainer.Panel2.Controls.Add(label1);
            mainSplitContainer.Size = new Size(1264, 657);
            mainSplitContainer.SplitterDistance = 138;
            mainSplitContainer.TabIndex = 1;
            // 
            // menuFlowLayoutPanel
            // 
            menuFlowLayoutPanel.AutoScroll = true;
            menuFlowLayoutPanel.Controls.Add(btnFlights);
            menuFlowLayoutPanel.Controls.Add(button2);
            menuFlowLayoutPanel.Controls.Add(button3);
            menuFlowLayoutPanel.Controls.Add(button4);
            menuFlowLayoutPanel.Controls.Add(button5);
            menuFlowLayoutPanel.Dock = DockStyle.Fill;
            menuFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            menuFlowLayoutPanel.Location = new Point(0, 0);
            menuFlowLayoutPanel.Name = "menuFlowLayoutPanel";
            menuFlowLayoutPanel.Size = new Size(138, 657);
            menuFlowLayoutPanel.TabIndex = 0;
            menuFlowLayoutPanel.WrapContents = false;
            // 
            // btnFlights
            // 
            btnFlights.Location = new Point(3, 3);
            btnFlights.Name = "btnFlights";
            btnFlights.Size = new Size(59, 25);
            btnFlights.TabIndex = 0;
            btnFlights.Text = "Рейсы";
            btnFlights.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(3, 34);
            button2.Name = "button2";
            button2.Size = new Size(59, 25);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(3, 65);
            button3.Name = "button3";
            button3.Size = new Size(59, 25);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(3, 96);
            button4.Name = "button4";
            button4.Size = new Size(59, 25);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(3, 127);
            button5.Name = "button5";
            button5.Size = new Size(59, 25);
            button5.TabIndex = 4;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1122, 657);
            label1.TabIndex = 0;
            label1.Text = "Выберите экран";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(mainSplitContainer);
            Controls.Add(topMenuStrip);
            MainMenuStrip = topMenuStrip;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AirTickets Client";
            Load += Form1_Load;
            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplitContainer).EndInit();
            mainSplitContainer.ResumeLayout(false);
            menuFlowLayoutPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip topMenuStrip;
        private SplitContainer mainSplitContainer;
        private FlowLayoutPanel menuFlowLayoutPanel;
        private Button btnFlights;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label label1;
    }
}
