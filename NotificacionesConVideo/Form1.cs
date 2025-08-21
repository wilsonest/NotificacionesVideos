using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace NotificacionesConVideo
{
    public partial class Form1 : Form
    {
        // instancia de la clase timer
        private Timer windowTimer;
        private Timer closeTimer;
        private int alertInterval = 60000; // Tiempo en milisegundos entre alertas (configurable)
        private string videoPath = System.IO.Path.GetFullPath("Videos");
        private string[] videoFiles;
        private int currentVideoIndex = 0;

        public Form1()
        {
            InitializeComponent();

            // Configurar la posición y tamaño del formulario
            this.StartPosition = FormStartPosition.Manual; // Habilita la posición manual
            this.Location = new Point(850, 400); // Establece la posición en (X=100, Y=100)
            //this.Size = new Size(800, 600); // Ajusta el tamaño del formulario si es necesario

            if (Directory.Exists(videoPath))
            {
                videoFiles = Directory.GetFiles(videoPath);
            }

            if (videoFiles == null || videoFiles.Length == 0)
            {
                MessageBox.Show("No se encontraron videos en la carpeta 'Videos'.");
                return;
            }
            // Configurar el temporizador principal
            windowTimer = new Timer();
            windowTimer.Interval = alertInterval; // Tiempo entre alertas
            windowTimer.Tick += Form1_Load;
            windowTimer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Mostrar el video cuando el temporizador se active
            PlayVideo();
        }

        private void PlayVideo()
        {
            // Mostrar el formulario antes de reproducir el video
            this.Show();

            axWindowsMediaPlayer1.URL = videoFiles[currentVideoIndex];
            axWindowsMediaPlayer1.Ctlcontrols.play();

            WindowsMediaPlayer wmp = new WindowsMediaPlayerClass();
            IWMPMedia mediainfo = wmp.newMedia(videoFiles[currentVideoIndex]);
            var timeDuration = mediainfo.duration;

            currentVideoIndex = (currentVideoIndex + 1) % videoFiles.Length;

            var timeMiliseconds = timeDuration * 1000;
            // Configurar el temporizador para cerrar el formulario después del video
            closeTimer = new Timer();
            //closeTimer.Interval = 30000; // Ajusta al tiempo deseado en milisegundos
            closeTimer.Interval = (int)timeMiliseconds; // Ajusta al tiempo deseado en milisegundos
            closeTimer.Tick += CloseTimer_Tick;
            closeTimer.Start();
        }


        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            closeTimer.Stop();
            this.Hide(); // Oculta el formulario cuando termina el video

            DialogResult dialogResult = MessageBox.Show("Seguir?", "Some Title", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                // Opcional: Puedes mostrar el formulario nuevamente después de un tiempo si deseas que la alerta sea recurrente.
                windowTimer.Start();
            }
            else if (dialogResult == DialogResult.No)
            {
                this.Close();
            }

            
        }
    }
}
