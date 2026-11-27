namespace hw23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog myDialog = new OpenFileDialog();

            if (myDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = myDialog.FileName;
                string ext = Path.GetExtension(filePath).ToLower();

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif")
                {
                    txtFilePath.Text = filePath;
                    pictureBoxAvatar.Image = Image.FromFile(filePath);
                    pictureBoxAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    MessageBox.Show("Цей файл не підтримується! Оберіть зображення.");
                }
            }
        }
    }
}
