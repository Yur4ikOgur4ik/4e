using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace DrawingApp.Views
{
    public partial class TextToolDialog : Window
    {
        public string SelectedFontFamily { get; private set; } = "Segoe UI";
        public double SelectedFontSize { get; private set; } = 16;
        public bool IsBold { get; private set; }
        public bool IsItalic { get; private set; }
        public string TextContent { get; private set; } = "";
        public Color TextColor { get; set; } = Colors.Black;

        public TextToolDialog()
        {
            InitializeComponent();
            LoadFonts();
            LoadFontSizes();
        }

        public TextToolDialog(string fontFamily, double fontSize, bool isBold, bool isItalic, Color color, string text)
            : this()
        {
            SelectedFontFamily = fontFamily;
            SelectedFontSize = fontSize;
            IsBold = isBold;
            IsItalic = isItalic;
            TextColor = color;
            TextContent = text;

            // Set UI values
            for (int i = 0; i < FontFamilyCombo.Items.Count; i++)
            {
                if (FontFamilyCombo.Items[i]?.ToString() == fontFamily)
                {
                    FontFamilyCombo.SelectedIndex = i;
                    break;
                }
            }

            FontSizeCombo.Text = fontSize.ToString();
            BoldCheck.IsChecked = isBold;
            ItalicCheck.IsChecked = isItalic;
            TextInput.Text = text;
            ColorPreview.Fill = new SolidColorBrush(color);
        }

        private void LoadFonts()
        {
            var fonts = new List<string>
            {
                "Arial", "Calibri", "Cambria", "Comic Sans MS", "Consolas",
                "Courier New", "Georgia", "Impact", "Lucida Console",
                "Segoe UI", "Tahoma", "Times New Roman", "Trebuchet MS", "Verdana"
            };

            foreach (var font in fonts)
            {
                FontFamilyCombo.Items.Add(font);
            }

            FontFamilyCombo.SelectedItem = SelectedFontFamily;
        }

        private void LoadFontSizes()
        {
            var sizes = new double[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72 };
            foreach (var size in sizes)
            {
                FontSizeCombo.Items.Add(size);
            }

            FontSizeCombo.Text = SelectedFontSize.ToString();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedFontFamily = FontFamilyCombo.SelectedItem?.ToString() ?? "Segoe UI";

            if (double.TryParse(FontSizeCombo.Text, out double fontSize) && fontSize > 0)
            {
                SelectedFontSize = fontSize;
            }

            IsBold = BoldCheck.IsChecked == true;
            IsItalic = ItalicCheck.IsChecked == true;
            TextContent = TextInput.Text;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
