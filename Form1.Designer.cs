namespace UnitConvertor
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            comboConversionType = new ComboBox();
            label2 = new Label();
            comboFromUnit = new ComboBox();
            comboToUnit = new ComboBox();
            txtInput = new TextBox();
            btnConvert = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnSwap = new Button();
            btnReset = new Button();
            lblResult = new TextBox();
            btnCopy = new Button();
            timerCopy = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(100, 180, 255);
            label1.Location = new Point(184, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(183, 32);
            label1.TabIndex = 0;
            label1.Text = "Unit Converter";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // comboConversionType
            // 
            comboConversionType.BackColor = Color.FromArgb(55, 60, 70);
            comboConversionType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboConversionType.FlatStyle = FlatStyle.Flat;
            comboConversionType.ForeColor = Color.White;
            comboConversionType.FormattingEnabled = true;
            comboConversionType.Location = new Point(138, 98);
            comboConversionType.Margin = new Padding(4);
            comboConversionType.Name = "comboConversionType";
            comboConversionType.Size = new Size(138, 28);
            comboConversionType.TabIndex = 1;
            comboConversionType.SelectedIndexChanged += comboConversionType_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(33, 102);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 2;
            label2.Text = "Convert From :";
            // 
            // comboFromUnit
            // 
            comboFromUnit.BackColor = Color.FromArgb(55, 60, 70);
            comboFromUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFromUnit.FlatStyle = FlatStyle.Flat;
            comboFromUnit.ForeColor = Color.White;
            comboFromUnit.FormattingEnabled = true;
            comboFromUnit.Location = new Point(138, 212);
            comboFromUnit.Margin = new Padding(4);
            comboFromUnit.Name = "comboFromUnit";
            comboFromUnit.Size = new Size(138, 28);
            comboFromUnit.TabIndex = 3;
            comboFromUnit.SelectedIndexChanged += comboFromUnit_SelectedIndexChanged;
            // 
            // comboToUnit
            // 
            comboToUnit.BackColor = Color.FromArgb(55, 60, 70);
            comboToUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            comboToUnit.FlatStyle = FlatStyle.Flat;
            comboToUnit.ForeColor = Color.White;
            comboToUnit.FormattingEnabled = true;
            comboToUnit.Location = new Point(410, 212);
            comboToUnit.Margin = new Padding(4);
            comboToUnit.Name = "comboToUnit";
            comboToUnit.Size = new Size(138, 28);
            comboToUnit.TabIndex = 4;
            comboToUnit.SelectedIndexChanged += comboToUnit_SelectedIndexChanged;
            // 
            // txtInput
            // 
            txtInput.BackColor = Color.FromArgb(55, 60, 70);
            txtInput.BorderStyle = BorderStyle.FixedSingle;
            txtInput.ForeColor = Color.White;
            txtInput.Location = new Point(138, 268);
            txtInput.Margin = new Padding(4);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(138, 27);
            txtInput.TabIndex = 5;
            txtInput.TextAlign = HorizontalAlignment.Center;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = SystemColors.Highlight;
            btnConvert.Cursor = Cursors.Hand;
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(138, 315);
            btnConvert.Margin = new Padding(4);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(140, 42);
            btnConvert.TabIndex = 6;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(66, 218);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 7;
            label3.Text = "From :";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Location = new Point(374, 216);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(32, 20);
            label4.TabIndex = 8;
            label4.Text = "To :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Location = new Point(36, 270);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(101, 20);
            label5.TabIndex = 9;
            label5.Text = "Enter a value :";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Location = new Point(284, 275);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(56, 20);
            label6.TabIndex = 10;
            label6.Text = "Result :";
            label6.Click += label6_Click;
            // 
            // btnSwap
            // 
            btnSwap.BackColor = Color.FromArgb(65, 70, 80);
            btnSwap.Cursor = Cursors.Hand;
            btnSwap.FlatAppearance.BorderSize = 0;
            btnSwap.FlatStyle = FlatStyle.Flat;
            btnSwap.ForeColor = Color.White;
            btnSwap.Location = new Point(305, 210);
            btnSwap.Margin = new Padding(4);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(50, 40);
            btnSwap.TabIndex = 12;
            btnSwap.Text = "⇄";
            btnSwap.UseVisualStyleBackColor = false;
            btnSwap.Click += btnSwap_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(65, 70, 80);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(285, 315);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 42);
            btnReset.TabIndex = 13;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(35, 39, 47);
            lblResult.BorderStyle = BorderStyle.None;
            lblResult.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.ForeColor = Color.FromArgb(100, 220, 160);
            lblResult.Location = new Point(347, 268);
            lblResult.Name = "lblResult";
            lblResult.ReadOnly = true;
            lblResult.Size = new Size(250, 32);
            lblResult.TabIndex = 14;
            lblResult.TabStop = false;
            lblResult.Text = "-";
            lblResult.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCopy
            // 
            btnCopy.BackColor = Color.FromArgb(65, 70, 80);
            btnCopy.Cursor = Cursors.Hand;
            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Segoe UI", 9F);
            btnCopy.Location = new Point(446, 322);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(65, 30);
            btnCopy.TabIndex = 15;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = false;
            btnCopy.Click += btnCopy_Click;
            // 
            // timerCopy
            // 
            timerCopy.Interval = 2000;
            timerCopy.Tick += timerCopy_Tick;
            // 
            // Form1
            // 
            AcceptButton = btnConvert;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(35, 39, 47);
            ClientSize = new Size(607, 369);
            Controls.Add(btnCopy);
            Controls.Add(lblResult);
            Controls.Add(btnReset);
            Controls.Add(btnSwap);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnConvert);
            Controls.Add(txtInput);
            Controls.Add(comboToUnit);
            Controls.Add(comboFromUnit);
            Controls.Add(label2);
            Controls.Add(comboConversionType);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 11F);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Unit Converter";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboConversionType;
        private Label label2;
        private ComboBox comboFromUnit;
        private ComboBox comboToUnit;
        private TextBox txtInput;
        private Button btnConvert;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnSwap;
        private Button btnReset;
        private TextBox lblResult;
        private Button btnCopy;
        private System.Windows.Forms.Timer timerCopy;
    }
}
