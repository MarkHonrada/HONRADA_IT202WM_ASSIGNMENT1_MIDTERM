using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HONRADA_SECTION_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double ProcessAssessment(string scoreText, string totalText)
        {
            try
            {
                double score = double.Parse(scoreText);
                double total = double.Parse(totalText);

                if (score > total)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return 0;
                }
                if (score < 0 || total <= 0)
                {
                    MessageBox.Show("Values must be positive; Total cannot be zero.");
                    return 0;
                }

                return (score / total) * 60 + 40;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
                return 0;
            }
        }

        private double GetGroupAverage(TextBox[] scores, TextBox[] totals)
        {
            double sum = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                sum += ProcessAssessment(scores[i].Text, totals[i].Text);
            }
            return sum / scores.Length;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void textBox100_TextChanged(object sender, EventArgs e)
        {

        }

        private void label52_Click(object sender, EventArgs e)
        {

        }

        private void textBox103_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                double classPerfP = GetGroupAverage(new[] { txtP_As1S, txtP_As2S, txtP_SW1S, txtP_SW2S, txtP_Rec1S, txtP_Rec2S },
                                                   new[] { txtP_As1T, txtP_As2T, txtP_SW1T, txtP_SW2T, txtP_Rec1T, txtP_Rec2T });

                double labExerP = GetGroupAverage(new[] { txtP_Lab1S, txtP_Lab2S, txtP_Lab3S, txtP_Lab4S },
                                                 new[] { txtP_Lab1T, txtP_Lab2T, txtP_Lab3T, txtP_Lab4T });

                double quizzesP = GetGroupAverage(new[] { txtP_q1S, txtP_q2S, txtP_q3S },
                                                 new[] { txtP_q1T, txtP_q2T, txtP_q3T });

                double labExamP = GetGroupAverage(new[] { txtP_LabE1S, txtP_LabE2S },
                                                  new[] { txtP_LabE2T, txtP_LabE2T });

                double writtenP = GetGroupAverage(new[] { txtP_wri1S },
                                                  new[] { txtP_wri1T });


                double prelimGrade = (classPerfP * 0.10) + (labExerP * 0.10) + (quizzesP * 0.20) + (labExamP * 0.20) + (writtenP * 0.40);
                txtPrelimResult.Text = prelimGrade.ToString("0.00");


                double classPerfM = GetGroupAverage(new[] { txtM_As1S, txtM_As2S, txtM_SW1S, txtM_SW2S, txtM_Rec1S, txtM_Rec2S },
                                                   new[] { txtM_As1T, txtM_As2T, txtM_SW1T, txtM_SW2T, txtM_Rec1T, txtM_Rec2T });

                double labExerM = GetGroupAverage(new[] { txtM_Lab1S, txtM_Lab2S, txtM_Lab3S, txtM_Lab4S },
                                                 new[] { txtM_Lab1T, txtM_Lab2T, txtM_Lab3T, txtM_Lab4T });

                double quizzesM = GetGroupAverage(new[] { txtM_q1S, txtM_q2S, txtM_q3S },
                                                 new[] { txtM_q1T, txtM_q2T, txtM_q3T });

                double labExamM = GetGroupAverage(new[] { txtM_LabE1S, txtM_LabE2S },
                                                  new[] { txtM_LabE2T, txtM_LabE2T });

                double writtenM = GetGroupAverage(new[] { txtM_wri1S },
                                                  new[] { txtM_wri1T });



                double midtermGrade = (classPerfM * 0.10) + (labExerM * 0.10) + (quizzesM * 0.20) + (labExamM * 0.20) + (writtenM * 0.40);
                txtMidtermResult.Text = midtermGrade.ToString("0.00");

                double classPerfF = GetGroupAverage(new[] { txtF_As1S, txtF_As2S, txtF_SW1S, txtF_SW2S, txtF_Rec1S, txtF_Rec2S },
                                                   new[] { txtF_As1T, txtF_As2T, txtF_SW1T, txtF_SW2T, txtF_Rec1T, txtF_Rec2T });

                double labExerF = GetGroupAverage(new[] { txtF_Lab1S, txtF_Lab2S, txtF_Lab3S, txtF_Lab4S },
                                                 new[] { txtF_Lab1T, txtF_Lab2T, txtF_Lab3T, txtF_Lab4T });

                double quizzesF = GetGroupAverage(new[] { txtF_q1S, txtF_q2S, txtF_q3S },
                                                 new[] { txtF_q1T, txtF_q2T, txtF_q3T });

                double finalpF = GetGroupAverage(new[] { txtF_finalPS, txtF_FinalMS },
                                                  new[] { txtF_finalPT, txtF_FinalMT });

                double writtenF = GetGroupAverage(new[] { txtF_wri1S },
                                                  new[] { txtF_wri1T });
                double finalsGrade = (classPerfF * 0.05) + (labExerF * 0.10) + (quizzesF * 0.20) + (finalpF * 0.25) + (writtenF * 0.40);
                txtFinalsResult.Text = finalsGrade.ToString("0.00");

                double finalGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalsGrade * 0.33);
                txtOverallResult.Text = finalGrade.ToString("0.00");

                if (finalGrade >= 75)
                {
                    if (finalGrade >= 90) MessageBox.Show("Passed with Honors!");
                    else MessageBox.Show("Passed!");
                }
                else
                {
                    MessageBox.Show("Failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            txtP_As1S.Text = ""; txtP_As1T.Text = "";
            txtP_As2S.Text = ""; txtP_As2T.Text = "";
            txtP_SW1S.Text = ""; txtP_SW1T.Text = "";
            txtP_SW2S.Text = ""; txtP_SW2T.Text = "";
            txtP_Rec1S.Text = ""; txtP_Rec1T.Text = "";
            txtP_Rec2S.Text = ""; txtP_Rec2T.Text = "";

            txtP_Lab1S.Text = ""; txtP_Lab1T.Text = "";
            txtP_Lab2S.Text = ""; txtP_Lab2T.Text = "";
            txtP_Lab3S.Text = ""; txtP_Lab3T.Text = "";
            txtP_Lab4S.Text = ""; txtP_Lab4T.Text = "";

            txtP_q1S.Text = ""; txtP_q1T.Text = "";
            txtP_q2S.Text = ""; txtP_q2T.Text = "";
            txtP_q3S.Text = ""; txtP_q3T.Text = "";
            txtP_LabE1S.Text = ""; txtP_LabE1T.Text = "";
            txtP_LabE2S.Text = ""; txtP_LabE2T.Text = "";
            txtP_wri1S.Text = ""; txtP_wri1T.Text = "";

            txtM_As1S.Text = ""; txtM_As1T.Text = "";
            txtM_As2S.Text = ""; txtM_As2T.Text = "";
            txtM_SW1S.Text = ""; txtM_SW1T.Text = "";
            txtM_SW2S.Text = ""; txtM_SW2T.Text = "";
            txtM_Rec1S.Text = ""; txtM_Rec1T.Text = "";
            txtM_Rec2S.Text = ""; txtM_Rec2T.Text = "";

            txtM_Lab1S.Text = ""; txtM_Lab1T.Text = "";
            txtM_Lab2S.Text = ""; txtM_Lab2T.Text = "";
            txtM_Lab3S.Text = ""; txtM_Lab3T.Text = "";
            txtM_Lab4S.Text = ""; txtM_Lab4T.Text = "";

            txtM_q1S.Text = ""; txtM_q1T.Text = "";
            txtM_q2S.Text = ""; txtM_q2T.Text = "";
            txtM_q3S.Text = ""; txtM_q3T.Text = "";
            txtM_LabE1S.Text = ""; txtM_LabE1T.Text = "";
            txtM_LabE2S.Text = ""; txtM_LabE2T.Text = "";
            txtM_wri1S.Text = ""; txtM_wri1T.Text = "";

            txtF_As1S.Text = ""; txtF_As1T.Text = "";
            txtF_As2S.Text = ""; txtF_As2T.Text = "";
            txtF_SW1S.Text = ""; txtF_SW1T.Text = "";
            txtF_SW2S.Text = ""; txtF_SW2T.Text = "";
            txtF_Rec1S.Text = ""; txtF_Rec2T.Text = "";

            txtF_Lab1S.Text = ""; txtF_Lab1T.Text = "";
            txtF_Lab2S.Text = ""; txtF_Lab2T.Text = "";
            txtF_Lab3S.Text = ""; txtF_Lab3T.Text = "";
            txtF_Lab4S.Text = ""; txtF_Lab4T.Text = "";

            txtF_q1S.Text = ""; txtF_q1T.Text = "";
            txtF_q2S.Text = ""; txtF_q2T.Text = "";
            txtF_q3S.Text = ""; txtF_q3T.Text = "";

            txtF_finalPS.Text = ""; txtF_finalPT.Text = "";
            txtF_FinalMS.Text = ""; txtF_FinalMT.Text = "";
            txtF_wri1S.Text = ""; txtF_wri1T.Text = "";

            txtPrelimResult.Text = "";
            txtMidtermResult.Text = "";
            txtFinalsResult.Text = "";
            txtOverallResult.Text = "";

            txtP_As1S.Focus();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtP_As1S_TextChanged(object sender, EventArgs e)
        {

        }

        private void label58_Click(object sender, EventArgs e)
        {

        }
    }
}
