using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string code = textBox1?.Text ?? string.Empty;

            var scanner = new Scanner();
            scanner.Scan(code);

            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Add("Type", "Type");
            dataGridView1.Columns.Add("Value", "Value");
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            foreach (var t in scanner.Tokens)
            {
                dataGridView1.Rows.Add(t.Type.ToString(), t.Value);
            }
        }

        enum TokenType
        {
            NUMBER,
            STRING,
            IDENTIFIER,
            KEYWORD,
            OPERATOR,
            ASSIGN,
            CONDITION_OP,
            BOOLEAN_OP,
            SEPARATOR,
            ENDL,
            UNKNOWN
        }

        class Token
        {
            public TokenType Type;
            public string Value;

            public Token(TokenType type, string value)
            {
                Type = type;
                Value = value;
            }
        }

        class Scanner
        {
            public List<Token> Tokens = new List<Token>();

            List<string> keywords = new List<string>()
            {
                "int","float","string",
                "read","write",
                "repeat","until",
                "if","elseif","else","then",
                "return","endl"
            };

            List<string> operatorsList = new List<string>()
            {
                "+","-","*","/"
            };

            List<string> conditionOperators = new List<string>()
            {
                "<",">","=","<>"
            };

            List<string> booleanOperators = new List<string>()
            {
                "&&","||"
            };

            List<string> separators = new List<string>()
            {
                ";",",","(",")","{","}"
            };

            public void Scan(string code)
            {
                string patternNumber = @"[0-9]+(\.[0-9]+)?";
                string patternString = "\"[^\"]*\"";
                string patternIdentifier = @"[a-zA-Z][a-zA-Z0-9]*";

                string[] words = code.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                foreach (string w in words)
                {
                    if (Regex.IsMatch(w, patternNumber))
                    {
                        Tokens.Add(new Token(TokenType.NUMBER, w));
                    }
                    else if (Regex.IsMatch(w, patternString))
                    {
                        Tokens.Add(new Token(TokenType.STRING, w));
                    }
                    else if (keywords.Contains(w))
                    {
                        Tokens.Add(new Token(TokenType.KEYWORD, w));
                    }
                    else if (operatorsList.Contains(w))
                    {
                        Tokens.Add(new Token(TokenType.OPERATOR, w));
                    }
                    else if (conditionOperators.Contains(w))
                    {
                        Tokens.Add(new Token(TokenType.CONDITION_OP, w));
                    }
                    else if (booleanOperators.Contains(w))
                    {
                        Tokens.Add(new Token(TokenType.BOOLEAN_OP, w));
                    }
                    else if (separators.Contains(w))
                    {
                        Tokens.Add(new Token(TokenType.SEPARATOR, w));
                    }
                    else if (Regex.IsMatch(w, patternIdentifier))
                    {
                        Tokens.Add(new Token(TokenType.IDENTIFIER, w));
                    }
                    else
                    {
                        Tokens.Add(new Token(TokenType.UNKNOWN, w));
                    }
                }
            }
        }
    }
}
