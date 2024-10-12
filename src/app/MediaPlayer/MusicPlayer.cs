using System;
using System.Threading;
using System.Diagnostics;
using System.IO;

namespace MusicDatabase.musicPlayer;

public class MusicPlayer
{
    private Thread playerThread;
    private ManualResetEvent pauseEvent;
    private CancellationTokenSource cancellationTokenSource;

    public MusicPlayer()
    {
        pauseEvent = new ManualResetEvent(true);
        cancellationTokenSource = new CancellationTokenSource();
    }

    public void Play(string mp3path)
    {
        
        if (playerThread != null && playerThread.IsAlive)
        {
            return;
        }

        playerThread = new Thread(() =>
        {
            try
            {
                var token = cancellationTokenSource.Token;
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "ffplay",
                    Arguments = $"-nodisp -autoexit \"{mp3path}\"" ,
                    RedirectStandardOutput = false,
                    RedirectStandardError = false,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                Process musicProcess = Process.Start(startInfo);

                while (!musicProcess.HasExited)
                {
                    pauseEvent.WaitOne();

                    if (token.IsCancellationRequested)
                    {
                        musicProcess.Kill();
                        break;
                    }
                }

            }
            catch (OperationCanceledException){}
        });

        playerThread.Start();
    }

    public void Stop()
    {
        if (playerThread != null && playerThread.IsAlive)
        {
            pauseEvent.Set(); 
            cancellationTokenSource.Cancel(); 
            playerThread.Join();
        }
    }

}