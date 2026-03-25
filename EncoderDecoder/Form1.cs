using System.Drawing.Text;

namespace EncoderDecoder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private char encryptLetterChecker(char letter)
        {
            // I think if I were to re-do this I'd make a single letter checker w/ both dictionaries in it
            // That way I could just pass it a "encrypting" and "decrypting" string or something to check what it needs to check against
            // Notably, I decided to not include common characters like . in order to make text somewhat legible when translated back
            // ...That is, unless you use an !. Once again, just going by the instructions! Hopefully this is fine :)
            char encodedLetter;
            var codesDict = new Dictionary<char, char>()
            {
                {'A', '!'}, {'a', '1'}, {'B', '@'}, {'b', '2'}, {'C', '#'}, {'c', '3'}, {'D', '$'}, {'d', '4'},
                {'E', '%'}, {'e', '5'}, {'F', '^'}, {'f', '6'}, {'G', '&'}, {'g', '7'}, {'H', '*'}, {'h', '8'},
                {'I', '('}, {'i', '9'}, {'J', ')'}, {'j', '0'}, {'K', '-'}, {'k', '_'}, {'L', '='}, {'l', '+'},
                {'M', '/'}, {'m', 'A'}, {'N', 'a'}, {'n', 'B'}, {'O', 'b'}, {'o', 'C'}, {'P', 'c'}, {'p', 'D'},
                {'Q', 'd'}, {'q', 'E'}, {'R', 'e'}, {'r', 'F'}, {'S', 'f'}, {'s', 'G'}, {'T', 'g'}, {'t', 'H'},
                {'U', 'h'}, {'u', 'I'}, {'V', 'i'}, {'v', 'J'}, {'W', 'j'}, {'w', 'K'}, {'X', 'k'}, {'x', 'L'},
                {'Y', 'l'}, {'y', 'M'}, {'Z', 'm'}, {'z', 'N'}
            };

            if (codesDict.TryGetValue(letter, out encodedLetter))
            {
                return encodedLetter;
            }
            else
            {
                return letter;
            }
        }
        private char decryptLetterChecker(char letter)
        {
            char encodedLetter;
            var codesDict = new Dictionary<char, char>()
            {
                {'!', 'A'}, {'1', 'a'}, {'@', 'B'}, {'2', 'b'}, {'#', 'C'}, {'3', 'c'}, {'$', 'D'}, {'4', 'd'},
                {'%', 'E'}, {'5', 'e'}, {'^', 'F'}, {'6', 'f'}, {'&', 'G'}, {'7', 'g'}, {'*', 'H'}, {'8', 'h'},
                {'(', 'I'}, {'9', 'i'}, {')', 'J'}, {'0', 'j'}, {'-', 'K'}, {'_', 'k'}, {'=', 'L'}, {'+', 'l'},
                {'/', 'M'}, {'A', 'm'}, {'a', 'N'}, {'B', 'n'}, {'b', 'O'}, {'C', 'o'}, {'c', 'P'}, {'D', 'p'},
                {'d', 'Q'}, {'E', 'q'}, {'e', 'R'}, {'F', 'r'}, {'f', 'S'}, {'G', 's'}, {'g', 'T'}, {'H', 't'},
                {'h', 'U'}, {'I' ,'u'}, {'i', 'V'}, {'J', 'v'}, {'j', 'W'}, {'K', 'w'}, {'k', 'X'}, {'L', 'x'},
                {'l', 'Y'}, {'M' ,'y'}, {'m', 'Z'}, {'N', 'z'}
            };

            if (codesDict.TryGetValue(letter, out encodedLetter))
            {
                return encodedLetter;
            }
            else
            {
                return letter;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            // ENCRYPT: Open file dialog box & prompt the user to encrypt a plain text file
            // Since the acceptable GUI shown doesn't show a save button, I decided to just encrypt/decrypt the text, show it, then prompt the user to save
            // I feel like a seperate save button would be better, but I wanted to stay as close to the example as I could!
            try
            {
                char letter;
                string currentLineFromFile;
                string translatedString = "";
                StreamReader inputFile;

                openFile.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";


                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    inputFile = File.OpenText(openFile.FileName);
                    while (!inputFile.EndOfStream)
                    {
                        currentLineFromFile = inputFile.ReadLine();

                        for (int index = 0; index < currentLineFromFile.Length; index++)
                        {
                            letter = currentLineFromFile[index];
                            char transLetter = encryptLetterChecker(letter);
                            translatedString += transLetter;
                        }

                        translatedString += "\r\n";
                        
                    }

                    labelDisplayContents.Text = translatedString;

                    StreamWriter outputFile;
                    saveFile.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        outputFile = File.CreateText(saveFile.FileName);
                        outputFile.WriteLine(translatedString);
                        
                        //outputFile = File.CreateText(translatedString);
                        outputFile.Close();
                    }
                    else
                    {
                        MessageBox.Show("File not saved.");
                    }
                    inputFile.Close();

                }
                else
                {
                    MessageBox.Show("No file opened.");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonDecrypt_Click(object sender, EventArgs e)
        {
            // DECRYPT: Open file dialog box & prompt the user to decrypt a plain text file

            try
            {
                char letter;
                string currentLineFromFile;
                string linesWithNewline = "";
                string translatedString = "";
                StreamReader inputFile;

                openFile.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";


                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("You clicked open.");
                    inputFile = File.OpenText(openFile.FileName);
                    while (!inputFile.EndOfStream)
                    {
                        currentLineFromFile = inputFile.ReadLine();

                        for (int index = 0; index < currentLineFromFile.Length; index++)
                        {
                            letter = currentLineFromFile[index];
                            char transLetter = decryptLetterChecker(letter);
                            translatedString += transLetter;
                        }

                        translatedString += "\r\n";

                    }

                    labelDisplayContents.Text = translatedString;

                    StreamWriter outputFile;
                    saveFile.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        outputFile = File.CreateText(saveFile.FileName);
                        outputFile.WriteLine(translatedString);

                        //outputFile = File.CreateText(translatedString);
                        outputFile.Close();
                    }
                    else
                    {
                        MessageBox.Show("File not saved.");
                    }
                    inputFile.Close();

                }
                else
                {
                    MessageBox.Show("No file opened.");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
