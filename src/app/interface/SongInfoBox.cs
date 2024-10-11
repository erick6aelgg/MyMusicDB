using System;
using Gtk;
using Gdk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class SongInfoBox : Box
{
    private DataBox songDataBox;
    private SongPlayBox songPlayBox;

    private Image _image;
    private Gdk.Pixbuf _pixbuf;
    private string _artWorkPath;

    public SongInfoBox(int space = 0): base(Orientation.Vertical, space)
    {
        _artWorkPath = "";
        _image = new Image(_artWorkPath);
        
        try
        {   
            _pixbuf = new Gdk.Pixbuf(_artWorkPath);
        }
        catch(Exception)
        {
            _image.SetSizeRequest(200,200);
        }
        
        PackStart(_image, true, true, 5);

        songDataBox = new DataBox("TÍtulo: ", "Año: ", "Género: ", "Track: ", "Editar Álbum", "Álbum: ");
        songDataBox.Halign = Align.Center;
        PackStart(songDataBox, true, true, 5);

        songPlayBox = new SongPlayBox();
        PackStart(songPlayBox, false, true, 5);
    }

    public DataBox GetSongDataBox()
    {
        return songDataBox;
    }

    public SongPlayBox GetSongPlayBox()
    {
        return songPlayBox;
    }

    public string GetArtWorkPath()
    {
        return _artWorkPath;
    }

    public void SetArtWorkPath(string newArtWorkPath)
    {
        _artWorkPath = newArtWorkPath;
    }

    public void UpdateArtWork(string artWorkPath, int size = 200)
    {   
        _artWorkPath = artWorkPath;
        _pixbuf = new Gdk.Pixbuf(_artWorkPath);
        Gdk.Pixbuf resize = _pixbuf.ScaleSimple(size, size, Gdk.InterpType.Bilinear);
        _image.Pixbuf = resize;
    }

    public void Resize(object sender, SizeAllocatedArgs args)
    {
        if(File.Exists(_artWorkPath))
        {
            int size = args.Allocation.Width/5;
            Gdk.Pixbuf imgPixbuf = _pixbuf.ScaleSimple(size, size, Gdk.InterpType.Bilinear);
            _image.Pixbuf = imgPixbuf;
        }
    }


}