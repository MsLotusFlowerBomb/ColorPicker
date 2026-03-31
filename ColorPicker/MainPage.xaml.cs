namespace ColorPicker
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
            this.Loaded += MainPage_Loaded;
        }

        private void MainPage_Loaded(object? sender, EventArgs e)
        {
            //Setting background color through c#
            Color color = Color.FromRgb(0,0,0);
            SetBackgroundColor(color);
        }

        private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            var red= redValue.Value;
            var green= greenValue.Value;
            var blue= blueValue.Value;

            Color color= Color.FromRgb(red,green,blue);
            SetBackgroundColor(color);
        }

        private void GenerateRandomColors_Clicked(object sender, EventArgs e)
        {
            var random = new Random();
            var red = random.Next(0, 255);
            var green = random.Next(0, 255);
            var blue = random.Next(0, 255);

            Color color = Color.FromRgb(red, green, blue);
            SetBackgroundColor(color);
        }
        private void SetBackgroundColor(Color color)
        {
            lblInfo.Text = "";
            AppBackground.BackgroundColor = color;
            rgbValue.Text = color.ToHex();  

        }

        private async void copyBtn_Clicked(object sender, EventArgs e)
        {
            await Clipboard.SetTextAsync(rgbValue.Text); 
            lblInfo.Text = "Copied to clipboard!";
        }
    }
}
