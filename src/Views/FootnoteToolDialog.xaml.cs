using System.Collections.Generic;
using System.Windows;

namespace DrawingApp.Views
{
    public partial class FootnoteToolDialog : Window
    {
        public string SelectedFontFamily { get; private set; } = "Segoe UI";
        public double SelectedFontSize { get; private set; } = 12;
        public int SelectedCornerRadius { get; private set; } = 8;
        public int SelectedPointerHeight { get; private set; } = 20;
        public string FootnoteText { get; private set; } = "";

        public FootnoteToolDialog()
        {
            InitializeComponent();
            LoadFonts();
            LoadFontSizes();
        }

        public FootnoteToolDialog(string fontFamily, double fontSize, int cornerRadius, int pointerHeight, string text)
            : this()
        {
            SelectedFontFamily = fontFamily;
            SelectedFontSize = fontSize;
            SelectedCornerRadius = cornerRadius;
            SelectedPointerHeight = pointerHeight;
            FootnoteText = text;

            for (int i = 0; i < FontFamilyCombo.Items.Count; i++)
            {
                if (FontFamilyCombo.Items[i]?.ToString() == fontFamily)
                {
                    FontFamilyCombo.SelectedIndex = i;
                    break;
                }
            }

            FontSizeCombo.Text = fontSize.ToString();
            CornerRadiusSlider.Value = cornerRadius;
            PointerHeightSlider.Value = pointerHeight;
            TextInput.Text = text;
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

            SelectedCornerRadius = (int)CornerRadiusSlider.Value;
            SelectedPointerHeight = (int)PointerHeightSlider.Value;
            FootnoteText = TextInput.Text;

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
