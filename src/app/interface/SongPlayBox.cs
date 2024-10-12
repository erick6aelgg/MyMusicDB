using System;
using Gtk;
using Gdk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class SongPlayBox : Box
{
    private Button playPauseButton;
    private Scale bar;
    private Button stopButton;
    
    public event EventHandler<EventArgs> PlayPauseButtonClicked;
    public event EventHandler<EventArgs> StopButtonClicked;

    public SongPlayBox(int space = 0): base(Orientation.Horizontal, space)
    {
        playPauseButton = new Button();
        Image playImage = new Image(Stock.MediaPlay, IconSize.Button);
        playPauseButton.Image = playImage;
        playPauseButton.Clicked += OnPlayPauseButtonClicked;

        Adjustment adjustment = new Adjustment(0, 0, 100, 1, 10, 0);
        bar = new Scale(Orientation.Horizontal, adjustment);
        
        stopButton = new Button();
        Image stopImage = new Image(Stock.MediaStop, IconSize.Button);
        stopButton.Image = stopImage ;
        stopButton.Clicked += OnStopButtonClicked;

        PackStart(playPauseButton, false, false, 2);
        PackStart(bar, true, true, 2);
        PackStart(stopButton, false, false, 2);
    }

    private void OnPlayPauseButtonClicked(object sender, EventArgs args)
    {
        PlayPauseButtonClicked?.Invoke(sender, args);
    }

    private void OnStopButtonClicked(object sender, EventArgs e)
    {
        StopButtonClicked?.Invoke(sender, e);
    }
    
}
    
    