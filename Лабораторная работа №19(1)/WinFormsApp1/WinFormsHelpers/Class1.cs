using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsHelpers
{
    public static class NumericHelper
    {
        public static bool IsInRange(this int value, int min, int max)
        {
            return value >= min && value <= max;
        }
        public static int ClampValue(this int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
    public static class MessageBoxExtensions
    {
        extension(MessageBox)
        {
            public static void ShowInfo(string message)
            {
                MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            public static DialogResult ShowQuestion(string question)
            {
                return MessageBox.Show(question, "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            }
            public static void ShowError(string error)
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            public static void ShowError(Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка (Exception)", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    public static class TextBoxExtensions
    {
        public static bool IsEmpty(this TextBox textBox)
        {
            if (textBox == null) return true;
            return string.IsNullOrWhiteSpace(textBox.Text);
        }
        public static void HighlightError(this TextBox textBox)
        {
            if (textBox == null) return;
            textBox.BackColor = Color.Red;
        }
        public static void ClearError(this TextBox textBox)
        {
            if (textBox == null) return;
            textBox.BackColor = Color.White;
        }
    }
}
