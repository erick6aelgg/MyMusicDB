using System;
using Gtk;
using Gdk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class SongPlayBox : Box
{
    private bool isPlaying;
    private Button playPauseButton;
    private Image playImage;
    private Image pauseImage;

    public SongPlayBox(int space = 0): base(Orientation.Horizontal, space)
    {
        isPlaying = false;
        playPauseButton = new Button();
        playImage = new Image(Stock.MediaPlay, IconSize.Button);
        pauseImage = new Image(Stock.MediaPlay, IconSize.Button);
        playPauseButton.Image = playImage;

        playPauseButton.Clicked += OnPlayPauseButtonClicked;

        PackStart(playPauseButton, false, false, 2);
    }

    void OnPlayPauseButtonClicked(object sender, EventArgs args)
    {
        if (isPlaying)
        {
            playPauseButton.Image = playImage;  // Cambiar al ícono de "Play"
        }
        else
        {
            playPauseButton.Image = pauseImage;  // Cambiar al ícono de "Pause"
        }
        isPlaying = !isPlaying;
    }
    
}
    
    