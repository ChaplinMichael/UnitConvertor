namespace UnitConvertor
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            comboConversionType.Items.AddRange(ConversionTypes.Types);
            comboConversionType.SelectedIndex = 0;
        }

        private void UpdateUnitComboBoxes()
        {
            comboFromUnit.Items.Clear();
            comboToUnit.Items.Clear();

            string[] units;

            switch (comboConversionType.Text)
            {
                case "Length":
                    units = ConversionUnits.Length;
                    break;
                case "Weight":
                    units = ConversionUnits.Weight;
                    break;
                case "Temperature":
                    units = ConversionUnits.Temperature;
                    break;
                case "Time":
                    units = ConversionUnits.Time;
                    break;
                case "Speed":
                    units = ConversionUnits.Speed;
                    break;
                case "Area":
                    units = ConversionUnits.Area;
                    break;
                case "Volume":
                    units = ConversionUnits.Volume;
                    break;
                default:
                    return;
            }

            comboFromUnit.Items.AddRange(units);
            comboToUnit.Items.AddRange(units);

            comboFromUnit.SelectedIndex = 0;
            comboToUnit.SelectedIndex = 1;

            lblResult.Text = "-";
            txtInput.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboConversionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUnitComboBoxes();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            double value;

            if (!double.TryParse(txtInput.Text, out value))
            {
                MessageBox.Show("Please enter a valid number.");
                return;
            }

            if (comboConversionType.Text == "Length")
            {
                double result = UnitConverter.ConvertLength(
                    value,
                    comboFromUnit.Text,
                    comboToUnit.Text
                    );
                lblResult.Text = result.ToString("0.######");
            }
            else if (comboConversionType.Text == "Weight")
            {
                double result = UnitConverter.ConvertWeight(
                    value,
                    comboFromUnit.Text,
                    comboToUnit.Text);

                lblResult.Text = result.ToString("0.######");
            }
            else if (comboConversionType.Text == "Temperature")
            {
                try
                {
                    double result = UnitConverter.ConvertTemperature(
                        value,
                        comboFromUnit.Text,
                        comboToUnit.Text
                        );
                    lblResult.Text = result.ToString("0.######");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Invalid Temperature",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                        );
                    lblResult.Text = "-";
                }

            }
            else if (comboConversionType.Text == "Time")
            {
                double result = UnitConverter.ConverTime(
                    value,
                    comboFromUnit.Text,
                    comboToUnit.Text);
                lblResult.Text = result.ToString("0.######");
            }
            else if (comboConversionType.Text == "Speed")
            {
                double result = UnitConverter.ConvertSpeed(
                    value,
                    comboFromUnit.Text,
                    comboToUnit.Text
                    );

                lblResult.Text = result.ToString("0.######");
            }
            else if (comboConversionType.Text == "Area")
            {
                double result = UnitConverter.ConverArea(
                    value,
                    comboFromUnit.Text,
                    comboToUnit.Text
                    );
                lblResult.Text = result.ToString("0.######");
            }
            else if (comboConversionType.Text == "Volume")
            {
                double result = UnitConverter.ConvertVolume(
                    value,
                    comboFromUnit.Text,
                    comboToUnit.Text
                    );
                lblResult.Text = result.ToString("0.######");
            }

        }

        private void comboFromUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblResult.Text = "-";
        }

        private void comboToUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblResult.Text = "-";
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            int fromIndex = comboFromUnit.SelectedIndex;
            int toIndex = comboToUnit.SelectedIndex;

            comboFromUnit.SelectedIndex = toIndex;
            comboToUnit.SelectedIndex = fromIndex;
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
            lblResult.Text = "-";
            txtInput.Focus();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(lblResult.Text) && lblResult.Text != "-")
            {
                Clipboard.SetText(lblResult.Text);

                btnCopy.Text = "Copied!";
                timerCopy.Stop();
                timerCopy.Start();
            }
        }

        private void timerCopy_Tick(object sender, EventArgs e)
        {
            btnCopy.Text = "Copy";
            timerCopy.Stop();
        }
    }
}
