namespace NavigationDemo;

internal sealed class MainForm : Form
{
    private const string OpenText = "Перейти к справке";
    private int opened;
    private readonly Label counter = new() { AutoSize = true, Location = new Point(24, 93), Text = "Открытий: 0" };

    public MainForm()
    {
        Text = "Лабораторная № 4 — главная";
        ClientSize = new Size(480, 208);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10);

        var heading = new Label
        {
            Text = "Главная форма",
            AutoSize = true,
            Location = new Point(24, 23)
        };
        var description = new Label
        {
            Text = "Кнопка открывает вторую форму.",
            AutoSize = true,
            Location = new Point(24, 60)
        };
        var open = new Button
        {
            Text = OpenText,
            Location = new Point(24, 125),
            Size = new Size(225, 40)
        };
        open.Click += (_, _) => OpenDetails();
        AcceptButton = open;
        Controls.AddRange([heading, description, counter, open]);
    }

    private void OpenDetails()
    {
        counter.Text = $"Открытий: {++opened}";
        using var details = new DetailsForm();
        details.ShowDialog(this);
    }
}
