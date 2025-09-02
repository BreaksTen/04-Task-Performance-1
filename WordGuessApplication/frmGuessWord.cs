using System;
using System.Text;
using System.Windows.Forms;

namespace WordGuessApplication
{
    public partial class frmGuessWord : Form
    {
        private string word = "stare";
        private StringBuilder theWord = new StringBuilder();
        public frmGuessWord()
        {
            InitializeComponent();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string guess = textBox1.Text.ToLower().Trim();
            theWord.Append(guess + " ");

            if (guess == word)
            {
                MessageBox.Show("You guessed the word!");
                label1.Text = word;
                listBox1.Items.Clear();
                theWord.Clear();
            }
            else
            {
                MessageBox.Show("Incorrect, try again");
                listBox1.Items.Add(guess);

            }
            textBox1.Clear();
            textBox1.Focus();
        }

    }

}