namespace NavigationDemo;

internal sealed class DetailsForm : Form
{
    public DetailsForm()
    {
        Text = "Лабораторная № 4 — вторая форма";
        ClientSize = new Size(410, 165);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10);

        var text = new Label
        {
            Text = "Справка по переходу между формами.",
            AutoSize = true,
            Location = new Point(24, 30)
        };
        var close = new Button
        {
            Text = "Вернуться",
            Location = new Point(24, 90),
            Size = new Size(145, 37),
            DialogResult = DialogResult.OK
        };
        AcceptButton = close;
        CancelButton = close;
        Controls.AddRange([text, close]);
    }
}
