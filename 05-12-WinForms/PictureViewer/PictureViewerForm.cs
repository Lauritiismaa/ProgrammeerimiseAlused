namespace PictureViewer;

public sealed class PictureViewerForm : Form
{
    private readonly PictureBox pictureBox = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Color.White
    };
    private readonly CheckBox stretchCheckBox = new()
    {
        Text = "Stretch",
        AutoSize = true,
        Margin = new Padding(8, 10, 8, 8)
    };

    public PictureViewerForm()
    {
        Text = "Picture Viewer";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(640, 420);
        Size = new Size(900, 600);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(6), WrapContents = false
        };
        var showButton = new Button { Text = "Show a picture", AutoSize = true };
        var clearButton = new Button { Text = "Clear the picture", AutoSize = true };
        var backgroundButton = new Button { Text = "Set the background color", AutoSize = true };
        var closeButton = new Button { Text = "Close", AutoSize = true };

        showButton.Click += ShowPicture;
        clearButton.Click += (_, _) =>
        {
            var oldImage = pictureBox.Image;
            pictureBox.Image = null;
            oldImage?.Dispose();
        };
        backgroundButton.Click += (_, _) =>
        {
            using var dialog = new ColorDialog { Color = pictureBox.BackColor };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                pictureBox.BackColor = dialog.Color;
        };
        closeButton.Click += (_, _) => Close();
        stretchCheckBox.CheckedChanged += (_, _) =>
            pictureBox.SizeMode = stretchCheckBox.Checked
                ? PictureBoxSizeMode.StretchImage : PictureBoxSizeMode.Zoom;

        buttons.Controls.Add(closeButton);
        buttons.Controls.Add(backgroundButton);
        buttons.Controls.Add(clearButton);
        buttons.Controls.Add(showButton);
        buttons.Controls.Add(stretchCheckBox);
        Controls.Add(pictureBox);
        Controls.Add(buttons);
    }

    private void ShowPicture(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select a picture file",
            Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var stream = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read);
            using var loadedImage = Image.FromStream(stream);
            var imageCopy = new Bitmap(loadedImage);
            var oldImage = pictureBox.Image;
            pictureBox.Image = imageCopy;
            oldImage?.Dispose();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Pilti ei saanud avada: {ex.Message}",
                "Viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        pictureBox.Image?.Dispose();
        base.OnFormClosed(e);
    }
}
