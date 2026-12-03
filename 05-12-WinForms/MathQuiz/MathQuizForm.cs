namespace MathQuiz;

public sealed class MathQuizForm : Form
{
    private readonly Label timeLabel = new()
    {
        Text = "30", BorderStyle = BorderStyle.FixedSingle,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Fill
    };
    private readonly Label[] leftLabels = new Label[4];
    private readonly NumericUpDown[] answers = new NumericUpDown[4];
    private readonly int[] correctAnswers = new int[4];
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private readonly Button startButton = new() { Text = "Start the quiz", AutoSize = true };
    private readonly Label statusLabel = new() { AutoSize = true, Text = "Vajuta alustamiseks nuppu." };
    private readonly Random random = new();
    private int secondsRemaining = 30;

    public MathQuizForm()
    {
        Text = "Math Quiz";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Fixed3D;
        MaximizeBox = false;
        ClientSize = new Size(540, 390);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(18),
            ColumnCount = 5, RowCount = 7
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        for (var i = 0; i < 4; i++) root.RowStyles.Add(new RowStyle(SizeType.Percent, 17));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        root.Controls.Add(new Label { Text = "Time Left", TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill }, 3, 0);
        root.Controls.Add(timeLabel, 4, 0);
        string[] operations = { "+", "−", "×", "÷" };

        for (var i = 0; i < 4; i++)
        {
            leftLabels[i] = MakeQuestionLabel();
            answers[i] = new NumericUpDown
            {
                Font = new Font("Segoe UI", 15), Dock = DockStyle.Fill,
                Minimum = -100000, Maximum = 100000,
                TextAlign = HorizontalAlignment.Center
            };
            root.Controls.Add(leftLabels[i], 0, i + 1);
            root.Controls.Add(new Label
            {
                Text = operations[i], Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            }, 1, i + 1);
            root.Controls.Add(new Label
            {
                Name = "rightLabel" + i, Text = "?", Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 18)
            }, 2, i + 1);
            root.Controls.Add(new Label { Text = "=", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 3, i + 1);
            root.Controls.Add(answers[i], 4, i + 1);
        }

        startButton.Click += (_, _) => StartQuiz();
        timer.Tick += TimerTick;
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        bottom.Controls.Add(startButton);
        root.Controls.Add(bottom, 1, 5);
        root.SetColumnSpan(bottom, 2);
        root.Controls.Add(statusLabel, 0, 6);
        root.SetColumnSpan(statusLabel, 5);
        Controls.Add(root);
        SetQuizEnabled(false);
    }

    private static Label MakeQuestionLabel() => new()
    {
        Text = "?", AutoSize = false, Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 18)
    };

    private void StartQuiz()
    {
        secondsRemaining = 30;
        timeLabel.Text = secondsRemaining.ToString();
        statusLabel.Text = "Lahenda neli tehet enne aja lõppu!";
        var rightLabels = Controls.Find("rightLabel0", true);
        for (var i = 0; i < 4; i++)
        {
            var a = random.Next(1, 11);
            var b = random.Next(1, 11);
            var right = Controls.Find("rightLabel" + i, true)[0] as Label;
            if (i == 3)
            {
                correctAnswers[i] = a;
                leftLabels[i].Text = (a * b).ToString();
                right!.Text = b.ToString();
            }
            else
            {
                leftLabels[i].Text = a.ToString();
                right!.Text = b.ToString();
                correctAnswers[i] = i switch { 0 => a + b, 1 => a - b, _ => a * b };
            }
            answers[i].Value = 0;
        }
        SetQuizEnabled(true);
        startButton.Enabled = false;
        timer.Start();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        secondsRemaining--;
        timeLabel.Text = secondsRemaining.ToString();
        if (secondsRemaining <= 0) FinishQuiz();
    }

    private void FinishQuiz()
    {
        timer.Stop();
        SetQuizEnabled(false);
        startButton.Enabled = true;
        var score = answers.Where((answer, index) => answer.Value == correctAnswers[index]).Count();
        statusLabel.Text = $"Aeg läbi! Õigeid vastuseid: {score}/4.";
        MessageBox.Show(this, $"Said {score} punkti neljast.", "Viktoriin lõppenud");
    }

    private void SetQuizEnabled(bool enabled)
    {
        foreach (var answer in answers)
            if (answer is not null) answer.Enabled = enabled;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Dispose();
        base.OnFormClosed(e);
    }
}
