using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace pr14_2_Storchevaya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string expression = txtExpression.Text;
            File.WriteAllText("t.txt", expression);
            string resultMessage;
            string fixedExpression = CheckAndFixBalance(expression, out resultMessage);
            File.WriteAllText("t1.txt", fixedExpression);
            txtResult.Text = resultMessage;
            txtFixed.Text = fixedExpression;
        }
        private string CheckAndFixBalance(string input, out string message)
        {
            Stack<int> openBrackets = new Stack<int>();
            List<int> toRemove = new List<int>();
            List<int> toAddClose = new List<int>();
            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];

                if (ch == '(')
                {
                    openBrackets.Push(i);
                }
                else if (ch == ')')
                {
                    if (openBrackets.Count == 0)
                    {
                        toRemove.Add(i);
                    }
                    else
                    {
                        openBrackets.Pop();
                    }
                }
            }
            int missingCloseCount = openBrackets.Count;
            if (toRemove.Count == 0 && missingCloseCount == 0)
            {
                message = "Скобки сбалансированы";
            }
            else if (toRemove.Count > 0)
            {
                message = $"Лишняя ')' скобка в позиции: {toRemove[0] + 1}";
            }
            else if (missingCloseCount > 0)
            {
                message = $"Не хватает {missingCloseCount} закрывающих скобок";
            }
            else
            {
                message = "Скобки сбалансированы";
            }
            StringBuilder result = new StringBuilder();
            int removeIndex = 0;
            int addCounter = 0;

            for (int i = 0; i < input.Length; i++)
            {
                if (removeIndex < toRemove.Count && i == toRemove[removeIndex])
                {
                    removeIndex++;
                    continue;
                }
                result.Append(input[i]);
            }
            for (int i = 0; i < missingCloseCount; i++)
            {
                result.Append(')');
            }
            return result.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtExpression.Clear();
            txtResult.Clear();
            txtFixed.Clear();
        }
    }
}