using System;
using System.Windows.Forms;

public class MainForm : Form
{
    private MenuControl menuControl;
    private GameControl gameControl;

    public MainForm()
    {
        Text = "Snake Game";
        Size = new System.Drawing.Size(820, 640);
        StartPosition = FormStartPosition.CenterScreen;

        menuControl = new MenuControl();
        menuControl.PlayClicked += (sender, e) => ShowGame();
        menuControl.QuitClicked += (sender, e) => Application.Exit();
        Controls.Add(menuControl);

        gameControl = new GameControl();
        gameControl.GameOver += (sender, e) => ShowMenu();
        gameControl.Visible = false;
        Controls.Add(gameControl);
        
        ShowMenu();
    }

    private void ShowMenu()
    {
        gameControl.Visible = false;
        menuControl.Visible = true;
        menuControl.Focus();
    }

    private void ShowGame()
    {
        menuControl.Visible = false;
        gameControl.Visible = true;
        gameControl.StartGame();
    }
}
