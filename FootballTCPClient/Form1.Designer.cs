namespace FootballTCPClient
{
    partial class Form1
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
            OutputGrid = new DataGridView();
            UpdateData = new Button();
            Input = new TextBox();
            ((System.ComponentModel.ISupportInitialize)OutputGrid).BeginInit();
            SuspendLayout();
            // 
            // OutputGrid
            // 
            OutputGrid.AllowUserToAddRows = false;
            OutputGrid.AllowUserToDeleteRows = false;
            OutputGrid.AllowUserToResizeColumns = false;
            OutputGrid.AllowUserToResizeRows = false;
            OutputGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OutputGrid.Location = new Point(155, 113);
            OutputGrid.Name = "OutputGrid";
            OutputGrid.ReadOnly = true;
            OutputGrid.RowHeadersWidth = 51;
            OutputGrid.Size = new Size(633, 325);
            OutputGrid.TabIndex = 0;
            OutputGrid.CellContentClick += OutputGrid_CellContentClick;
            // 
            // UpdateData
            // 
            UpdateData.Location = new Point(602, 27);
            UpdateData.Name = "UpdateData";
            UpdateData.Size = new Size(186, 67);
            UpdateData.TabIndex = 1;
            UpdateData.Text = "Update Data";
            UpdateData.UseVisualStyleBackColor = true;
            UpdateData.Click += UpdateData_Click;
            // 
            // Input
            // 
            Input.Location = new Point(155, 32);
            Input.Name = "Input";
            Input.Size = new Size(447, 27);
            Input.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Input);
            Controls.Add(UpdateData);
            Controls.Add(OutputGrid);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)OutputGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private DataGridView OutputGrid;
        private Button UpdateData;
        private TextBox Input;
    }
}
