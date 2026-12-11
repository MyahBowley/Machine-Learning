using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A3
{
    public partial class Form1 : Form
    {
        private MLService mlService;
        private double originalAccuracy;

        public Form1()
        {
            InitializeComponent();

            mlService = new MLService();

            originalAccuracy = mlService.Accuracy;

            txtOriginalAccuracy.Text =
                originalAccuracy.ToString("P2");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            var result =
                mlService.Predict(txtReviewInput.Text);

            double toxic =
                result.Probability * 100;

            double nonToxic =
                (1 - result.Probability) * 100;

            txtToxicConfidence.Text =
                toxic.ToString("F2") + "%";

            txtNonToxicConfidence.Text =
                nonToxic.ToString("F2") + "%";
        }

        private void btnRetrain_Click(object sender, EventArgs e)
        {
            bool sentiment =
                rbToxic.Checked;

            mlService.Retrain(
                txtRetrainInput.Text,
                sentiment);

            txtNewAccuracy.Text =
                mlService.Accuracy.ToString("P2");

        }

        private void txtGoodConfidence_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
