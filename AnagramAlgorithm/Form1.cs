using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnagramAlgorithm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string word1 = textBox1.Text;
            string word2 = textBox2.Text;

            if (string.IsNullOrWhiteSpace(word1) || string.IsNullOrWhiteSpace(word2))
            {
                labelResult.Text = "Введіть обидва слова.";
                return;
            }

            if (CheckAnagram(word1, word2))
            {
                labelResult.Text = "Це анаграми";
                labelResult.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                labelResult.Text = "Це не анаграми";
                labelResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        private bool CheckAnagram(string s, string t)
        {
            s = s.ToLower();
            t = t.ToLower();

            char[] array1 = s.ToCharArray();
            char[] array2 = t.ToCharArray();

            Array.Sort(array1);
            Array.Sort(array2);

            string sortedS = new string(array1);
            string sortedT = new string(array2);

            return sortedS == sortedT;
        }
    }
 }

