using System;
using System.Drawing;
using System.Windows.Forms;

public class MenuControl : UserControl
{
    public event EventHandler PlayClicked;
    public event EventHandler QuitClicked;

    public MenuControl()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.Black;

        Button playGameButton = new Button();
        playGameButton.Text = "Play";
        playGameButton.Size = new Size(200, 50);
        playGameButton.BackColor = Color.Gray;
        playGameButton.ForeColor = Color.Black;
        playGameButton.Click += (sender, e) => PlayClicked?.Invoke(this, EventArgs.Empty);
        Controls.Add(playGameButton);

        Button quitButton = new Button();
        quitButton.Text = "Quit";
        quitButton.Size = new Size(200, 50);
        quitButton.BackColor = Color.Gray;
        quitButton.ForeColor = Color.Black;
        quitButton.Click += (sender, e) => QuitClicked?.Invoke(this, EventArgs.Empty);
        Controls.Add(quitButton);

        Resize += (sender, e) =>
        {
            playGameButton.Location = new Point((Width - playGameButton.Width) / 2, (Height / 2) - playGameButton.Height);
            quitButton.Location = new Point((Width - quitButton.Width) / 2, (Height / 2) + 10);
        };
    }
}
