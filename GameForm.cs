using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Homeworkk_2
{
    public partial class GameForm : Form
    {
        private int currentRow = 1;
        string correctWord;
        public GameForm()
        {
            InitializeComponent();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {

            var db = new WordleDBEntities();
            
                var wordsList = db.Words.ToList();
                Random random = new Random();
                int index = random.Next(wordsList.Count);
                correctWord = wordsList[index].Word1.ToUpper(); 
            
            MessageBox.Show(correctWord);


        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            string guessedWord = "";

            for (int col = 1; col <= 5; col++)
            {
                TextBox currentBox = this.Controls.Find($"textBox{currentRow}{col}", true).FirstOrDefault() as TextBox;
                if (currentBox != null)
                {
                    guessedWord += currentBox.Text.ToUpper();
                }
            }

            if (guessedWord.Length != 5)
            {
                MessageBox.Show("Please enter 5 letters!");
                return;
            }

            for (int col = 1; col <= 5; col++)
            {
                TextBox currentBox = this.Controls.Find($"textBox{currentRow}{col}", true).FirstOrDefault() as TextBox;  
            }

            if (guessedWord == correctWord)
            {
                MessageBox.Show("You guessed the word! 🎉");
            }
            else
            {
                currentRow++; 
                if (currentRow > 6)
                {
                    MessageBox.Show($"Game Over! The word was: {correctWord}");
                }
            }

        }

        private void textBox32_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
