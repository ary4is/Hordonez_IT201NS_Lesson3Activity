using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hordonez_IT201NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void grpMain_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // for program combobox
            
            cboProgram.Items.Add("BS Information Technology");
            cboProgram.Items.Add("BS Computer Engineering");
            cboProgram.Items.Add("BS Electrical Engineering");
            cboProgram.Items.Add("BS Computer Science");
            cboProgram.Items.Add("BS Mechanical Engineering");
            cboProgram.Items.Add("BS Industrial Engineering");

            // for year level combobox

            cboYearLevel.Items.Add("First");
            cboYearLevel.Items.Add("Second");
            cboYearLevel.Items.Add("Third");
            cboYearLevel.Items.Add("Fourth");

            // for scholar combobox

            cboScholar.Items.Add("Yes");
            cboScholar.Items.Add("No");

            // for mode combobox

            cboMode.Items.Add("Installment");

            // to prevent user input

            txtNo1.ReadOnly = true;
            txtNo2.ReadOnly = true;
            txtNo3.ReadOnly = true;
            txtNo4.ReadOnly = true;
            txtNo5.ReadOnly = true;
            txtNo6.ReadOnly = true;
            txtNo7.ReadOnly = true;
            txtCred1.ReadOnly = true;
            txtCred2.ReadOnly = true;
            txtCred3.ReadOnly = true;
            txtCred4.ReadOnly = true;
            txtCred5.ReadOnly = true;  
            txtCred6.ReadOnly = true;
            txtCred7.ReadOnly = true;
            txtTotalUnits.ReadOnly = true;
            txtTuitionFee.ReadOnly = true;
            txtMiscFee.ReadOnly = true;
            txtCompLabFee.ReadOnly = true;
            txtSAPFee.ReadOnly = true;
            txtCiscoFee.ReadOnly = true;
            txtBookletFee.ReadOnly = true;
            txtTotalOther.ReadOnly = true;
            txtTotalFees.ReadOnly = true;
            txtPaymentMode.ReadOnly = true;
            txtCharge.ReadOnly = true;
            txtDown.ReadOnly = true;
            txtFirst.ReadOnly = true;
            txtSecond.ReadOnly = true;
            txtThird.ReadOnly = true;
            txtAmountDue.ReadOnly = true;
            txtGrandTotal.ReadOnly = true;
            txtDiscount.ReadOnly = true;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            // for total credit units:

            double totalLec = 0;
            double totalLab = 0;
            double value = 0;
            double credUnits = 0;

            double.TryParse(txtLec1.Text, out value); totalLec += value;
            double cred1Lec = value;
            double.TryParse(txtLab1.Text, out value); totalLab += value;
            double cred1Lab = value;

            credUnits = cred1Lec + cred1Lab;
            txtCred1.Text = credUnits.ToString();

            double.TryParse(txtLec2.Text, out value); totalLec += value;
            double cred2Lec = value;
            double.TryParse(txtLab2.Text, out value); totalLab += value;
            double cred2Lab = value;

            credUnits = cred2Lec + cred2Lab;
            txtCred2.Text = credUnits.ToString();

            double.TryParse(txtLec3.Text, out value); totalLec += value;
            double cred3Lec = value;
            double.TryParse(txtLab3.Text, out value); totalLab += value;
            double cred3Lab = value;

            credUnits = cred3Lec + cred3Lab;
            txtCred3.Text = credUnits.ToString();

            double.TryParse(txtLec4.Text, out value); totalLec += value;
            double cred4Lec = value;
            double.TryParse(txtLab4.Text, out value); totalLab += value;
            double cred4Lab = value;

            credUnits = cred4Lec + cred4Lab;
            txtCred4.Text = credUnits.ToString();

            double.TryParse(txtLec5.Text, out value); totalLec += value;
            double cred5Lec = value;
            double.TryParse(txtLab5.Text, out value); totalLab += value;
            double cred5Lab = value;

            credUnits = cred5Lec + cred5Lab;
            txtCred5.Text = credUnits.ToString();

            double.TryParse(txtLec6.Text, out value); totalLec += value;
            double cred6Lec = value;
            double.TryParse(txtLab6.Text, out value); totalLab += value;
            double cred6Lab = value;

            credUnits = cred6Lec + cred6Lab;
            txtCred6.Text = credUnits.ToString();

            double.TryParse(txtLec7.Text, out value); totalLec += value;
            double cred7Lec = value;
            double.TryParse(txtLab7.Text, out value); totalLab += value;
            double cred7Lab = value;

            credUnits = cred7Lec + cred7Lab;
            txtCred7.Text = credUnits.ToString();

            double totalUnits = totalLec + totalLab;
            txtTotalUnits.Text = totalUnits.ToString();

            // for total tuition and fees:

            double lecFee = 1500;
            double labFee = 2500;

            double totalTuition = totalLec * lecFee;
            txtTuitionFee.Text = totalTuition.ToString("N2");

            double complabFee = totalLab * labFee;
            txtCompLabFee.Text = complabFee.ToString("N2");

            double sapFee = 2000;
            txtSAPFee.Text = sapFee.ToString("N2");

            double ciscoFee = 4500;
            txtCiscoFee.Text = ciscoFee.ToString("N2");

            double bookletFee = 450;
            txtBookletFee.Text = bookletFee.ToString("N2");

            double otherFee = complabFee + sapFee + ciscoFee + bookletFee;
            txtTotalOther.Text = otherFee.ToString("N2");

            double miscFee = otherFee;
            txtMiscFee.Text = miscFee.ToString("N2");

            double totalFee = totalTuition + miscFee;
            txtTotalFees.Text = totalFee.ToString("N2");

            txtPaymentMode.Text = "Installment";

            double charge = 0;
            txtCharge.Text = charge.ToString("N2");

            double downpayment = 8000;
            txtDown.Text = downpayment.ToString("N2");

            double remBal = totalFee - downpayment;
            double installment = remBal / 3;
            txtFirst.Text = installment.ToString("N2");
            txtSecond.Text = installment.ToString("N2");
            txtThird.Text = installment.ToString("N2");

            txtAmountDue.Text = installment.ToString("N2");
            txtGrandTotal.Text = totalFee.ToString("N2");

            double discount = 0;
            txtDiscount.Text = discount.ToString("N2");
        }

        private void btnClearStudInfo_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            cboProgram.SelectedIndex = -1;
            txtStudentNumber.Clear();
            cboYearLevel.SelectedIndex = -1;
            cboScholar.SelectedIndex = -1;
            cboMode.SelectedIndex = -1;
        }

        private void btnClearSched_Click(object sender, EventArgs e)
        {
            txtCode1.Clear();
            txtCode2.Clear();
            txtCode3.Clear();
            txtCode4.Clear();
            txtCode5.Clear();
            txtCode6.Clear();
            txtCode7.Clear();
            txtSect1.Clear();
            txtSect2.Clear();
            txtSect3.Clear();
            txtSect4.Clear();
            txtSect5.Clear();
            txtSect6.Clear();
            txtSect7.Clear();
            txtDesc1.Clear();
            txtDesc2.Clear();
            txtDesc3.Clear();
            txtDesc4.Clear();
            txtDesc5.Clear();
            txtDesc6.Clear();
            txtDesc7.Clear();
            txtLec1.Clear();
            txtLec2.Clear();
            txtLec3.Clear();
            txtLec4.Clear();
            txtLec5.Clear();
            txtLec6.Clear();
            txtLec7.Clear();
            txtLab1.Clear();
            txtLab2.Clear();
            txtLab3.Clear();
            txtLab4.Clear();
            txtLab5.Clear();
            txtLab6.Clear();
            txtLab7.Clear();
            txtTime1.Clear();
            txtTime2.Clear();
            txtTime3.Clear();
            txtTime4.Clear();
            txtTime5.Clear();
            txtTime6.Clear();
            txtTime7.Clear();
            txtDay1.Clear();
            txtDay2.Clear();
            txtDay3.Clear();
            txtDay4.Clear();
            txtDay5.Clear();
            txtDay6.Clear();
            txtDay7.Clear();
            txtRoom1.Clear();
            txtRoom2.Clear();
            txtRoom3.Clear();
            txtRoom4.Clear();
            txtRoom5.Clear();
            txtRoom6.Clear();
            txtRoom7.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
