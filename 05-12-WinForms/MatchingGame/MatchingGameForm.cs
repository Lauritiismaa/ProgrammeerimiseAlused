namespace MatchingGame;

public sealed class MatchingGameForm : Form
{
    private readonly TableLayoutPanel board = new()
    {
        Dock = DockStyle.Fill, BackColor = Color.CornflowerBlue,
        CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset,
        ColumnCount = 4, RowCount = 4, Padding = new Padding(8)
    };
    private readonly string[] icons =
    {
        "!", "!", "N", "N", ",", ",", "b", "b",
        "c", "c", "d", "d", "e", "e", "f", "f"
    };
    private readonly Random random = new();
    private readonly System.Windows.Forms.Timer hideTimer = new() { Interval = 750 };
    private Label? firstClicked;
    private Label? secondClicked;
    private bool busy;

    public MatchingGameForm()
    {
        Text = "Matching Game";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(550, 550);
        MinimumSize = new Size(450, 450);
        for (var i = 0; i < 4; i++)
        {
            board.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            board.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        }

        foreach (var symbol in icons.OrderBy(_ => random.Next()))
        {
            var label = new Label
            {
                Dock = DockStyle.Fill, BackColor = Color.CornflowerBlue,
                ForeColor = Color.CornflowerBlue, Text = symbol,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Webdings", 36, FontStyle.Bold),
                UseCompatibleTextRendering = true, Margin = new Padding(4),
                Cursor = Cursors.Hand
            };
            label.Click += LabelClicked;
            var index = board.Controls.Count;
            board.Controls.Add(label, index % 4, index / 4);
        }
        hideTimer.Tick += HideTimerTick;
        Controls.Add(board);
    }

    private void LabelClicked(object? sender, EventArgs e)
    {
        if (busy || sender is not Label clicked || clicked == firstClicked ||
            clicked.ForeColor == Color.Black) return;

        clicked.ForeColor = Color.Black;
        if (firstClicked is null)
        {
            firstClicked = clicked;
            return;
        }

        secondClicked = clicked;
        if (firstClicked.Text == secondClicked.Text)
        {
            firstClicked = null;
            secondClicked = null;
            CheckForWinner();
        }
        else
        {
            busy = true;
            hideTimer.Start();
        }
    }

    private void HideTimerTick(object? sender, EventArgs e)
    {
        hideTimer.Stop();
        if (firstClicked is not null) firstClicked.ForeColor = firstClicked.BackColor;
        if (secondClicked is not null) secondClicked.ForeColor = secondClicked.BackColor;
        firstClicked = null;
        secondClicked = null;
        busy = false;
    }

    private void CheckForWinner()
    {
        if (board.Controls.OfType<Label>().All(label => label.ForeColor == Color.Black))
        {
            MessageBox.Show(this, "Leidsid kõik paarid! Tubli töö!", "Mäng läbi");
            foreach (Label label in board.Controls) label.Enabled = false;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        hideTimer.Dispose();
        base.OnFormClosed(e);
    }
}
