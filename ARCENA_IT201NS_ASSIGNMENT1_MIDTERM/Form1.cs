using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARCENA_IT201NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double Parse(TextBox tb)
            {
                double v;
                if (!double.TryParse(tb.Text, out v))
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                        return 0.0;
                    MessageBox.Show($"Please enter a valid number for '{tb.Name}'.");
                    throw new FormatException();
                }
                return v;
            }

            try
            {
                // PRELIM inputs
                double a1 = Parse(textBox1);
                double a2 = Parse(textBox2);
                double s1 = Parse(textBox3);
                double s2 = Parse(textBox4);
                double r1 = Parse(textBox5);
                double r2 = Parse(textBox6);

                double lab1 = Parse(textBox12);
                double lab2 = Parse(textBox11);
                double lab3 = Parse(textBox10);
                double lab4 = Parse(textBox9);

                double q1 = Parse(textBox14);
                double q2 = Parse(textBox13);
                double q3 = Parse(textBox8);

                double le1 = Parse(textBox16);
                double le2 = Parse(textBox15);

                double writtenPrelim = Parse(textBox17);

                double classPerformancePrelim = (a1 + a2 + s1 + s2 + r1 + r2) / 6.0;
                double labExercisePrelim = (lab1 + lab2 + lab3 + lab4) / 4.0;
                double quizzesPrelim = (q1 + q2 + q3) / 3.0;
                double labExamPrelim = (le1 + le2) / 2.0;

                double prelim =
                    (classPerformancePrelim * 0.10) +
                    (labExercisePrelim * 0.10) +
                    (quizzesPrelim * 0.20) +
                    (labExamPrelim * 0.20) +
                    (writtenPrelim * 0.40);

                // MIDTERM inputs
                double ma1 = Parse(textBox32);
                double ma2 = Parse(textBox31);
                double ms1 = Parse(textBox30);
                double ms2 = Parse(textBox29);
                double mr1 = Parse(textBox28);
                double mr2 = Parse(textBox27);

                double mlab1 = Parse(textBox26);
                double mlab2 = Parse(textBox25);
                double mlab3 = Parse(textBox24);
                double mlab4 = Parse(textBox23);

                double mq1 = Parse(textBox22);
                double mq2 = Parse(textBox21);
                double mq3 = Parse(textBox20);

                double mle1 = Parse(textBox19);
                double mle2 = Parse(textBox18);

                double writtenMid = Parse(textBox7);

                double classPerformanceMid = (ma1 + ma2 + ms1 + ms2 + mr1 + mr2) / 6.0;
                double labExerciseMid = (mlab1 + mlab2 + mlab3 + mlab4) / 4.0;
                double quizzesMid = (mq1 + mq2 + mq3) / 3.0;
                double labExamMid = (mle1 + mle2) / 2.0;

                double midterm =
                    (classPerformanceMid * 0.10) +
                    (labExerciseMid * 0.10) +
                    (quizzesMid * 0.20) +
                    (labExamMid * 0.20) +
                    (writtenMid * 0.40);

                // FINALS inputs
                double fa1 = Parse(textBox48);
                double fa2 = Parse(textBox47);
                double fs1 = Parse(textBox46);
                double fs2 = Parse(textBox45);
                double fr1 = Parse(textBox44);
                double fr2 = Parse(textBox43);

                double flab1 = Parse(textBox42);
                double flab2 = Parse(textBox41);
                double flab3 = Parse(textBox40);
                double flab4 = Parse(textBox39);

                double fq1 = Parse(textBox38);
                double fq2 = Parse(textBox37);
                double fq3 = Parse(textBox36);

                double fproj1 = Parse(textBox35);
                double fproj2 = Parse(textBox34);

                double writtenFinal = Parse(textBox33);

                double classPerformanceFinal = (fa1 + fa2 + fs1 + fs2 + fr1 + fr2) / 6.0;
                double labExerciseFinal = (flab1 + flab2 + flab3 + flab4) / 4.0;
                double quizzesFinal = (fq1 + fq2 + fq3) / 3.0;
                double finalProject = (fproj1 + fproj2) / 2.0;

                double finals =
                    (classPerformanceFinal * 0.05) +
                    (labExerciseFinal * 0.10) +
                    (quizzesFinal * 0.20) +
                    (finalProject * 0.25) +
                    (writtenFinal * 0.40);

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);

                
                textBox49.Text = prelim.ToString("F2");
                textBox50.Text = midterm.ToString("F2");
                textBox51.Text = finals.ToString("F2");
                textBox54.Text = finalGrade.ToString("F2");
            }
            catch (FormatException)
            {
                return;
            }

        }

        private void textBox49_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox13_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox19_Enter(object sender, EventArgs e)
        {

        }
    }
}
