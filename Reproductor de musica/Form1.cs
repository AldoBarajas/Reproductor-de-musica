using NAudio.Wave;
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
using TagLib;


namespace Reproductor_de_musica
{
	public partial class Form1 : Form
	{
		private List<string> playlist = new List<string>();
		private int indiceActual = -1;
		private bool repetirCancion = false;

		// --- Objetos de Audio ---
		private AudioFileReader audioFile;
		private WaveOutEvent outputDevice;

		// --- Iconos (Segoe MDL2 Assets) ---
		private string icoPlay = "\uE768";
		private string icoPausa = "\uE769";
		public Form1()
		{
			InitializeComponent();
			ConfigurarInicial();
			CargarPlaylistDesdeArchivo(); // Lógica de archivo secuencial
		}
		private void ConfigurarInicial()
		{
			btnPlayPausa.Text = icoPlay;
			btnSiguiente.Text = "\uE893";
			btnAnterior.Text = "\uE892";
			btnBucle.Text = "\uE8EE";
			timerProgreso.Interval = 1000;
		}
		private void CargarPlaylistDesdeArchivo()
		{
			if (System.IO.File.Exists("playlist.dat"))
			{
				// Lectura secuencial del archivo
				string[] lineas = System.IO.File.ReadAllLines("playlist.dat");
				foreach (string ruta in lineas)
				{
					if (System.IO.File.Exists(ruta))
					{
						playlist.Add(ruta);
						lstPlaylist.Items.Add(Path.GetFileNameWithoutExtension(ruta));
					}
				}
			}
		}
		private void GuardarPlaylist()
		{
			// Escritura secuencial de las rutas
			System.IO.File.WriteAllLines("playlist.dat", playlist);
		}
		private bool cambiandoCancionManualmente = false;
		private void ActualizarInterfaz()
		{
			// 1. Mostrar el nombre del archivo sin la extensión .mp3
			string nombreLimpio = Path.GetFileNameWithoutExtension(playlist[indiceActual]);
			lblTitulo.Text = nombreLimpio;

			// 2. Actualizar el tiempo en la etiqueta (00:00 / total)
			if (audioFile != null)
			{
				lblTiempo.Text = string.Format("00:00 / {0:mm\\:ss}", audioFile.TotalTime);
				trackBarProgreso.Value = 0;
				trackBarProgreso.Maximum = (int)audioFile.TotalTime.TotalSeconds;
			}

			// 3. Sincronizar el ListBox (seleccionar la canción visualmente)
			if (lstPlaylist.Items.Count > 0)
			{
				lstPlaylist.SelectedIndex = indiceActual;
			}

			// 4. Intentar cargar la carátula (el método que ya teníamos)
			ActualizarCaratula(playlist[indiceActual]);
		}
		private void ReproducirCancion(int indice)
		{
			if (indice < 0 || indice >= playlist.Count) return;

			cambiandoCancionManualmente = true;
			DetenerAudio();

			try
			{
				indiceActual = indice;
				audioFile = new AudioFileReader(playlist[indiceActual]);
				outputDevice = new WaveOutEvent();

				outputDevice.PlaybackStopped += OnPlaybackStopped;
				outputDevice.Init(audioFile);
				outputDevice.Play();

				// AQUÍ LLAMAMOS AL MÉTODO
				ActualizarInterfaz();

				timerProgreso.Start();
				btnPlayPausa.Text = icoPausa;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
			finally
			{
				cambiandoCancionManualmente = false;
			}
		}
		private void OnPlaybackStopped(object sender, StoppedEventArgs e)
		{
			// Si se detuvo porque el usuario dio clic en "Siguiente", no hacemos nada aquí
			if (cambiandoCancionManualmente) return;

			// Si se detuvo porque la canción terminó solita:
			this.Invoke(new Action(() => {
				if (repetirCancion) ReproducirCancion(indiceActual);
				else btnSiguiente.PerformClick(); // Salto automático a la siguiente
			}));
		}

		private void DetenerAudio()
		{
			timerProgreso.Stop();

			if (outputDevice != null)
			{
				outputDevice.Stop();
				// Quitamos el evento para que no se dispare al cerrar manualmente
				outputDevice.PlaybackStopped -= OnPlaybackStopped;
				outputDevice.Dispose();
				outputDevice = null;
			}

			if (audioFile != null)
			{
				audioFile.Dispose();
				audioFile = null;
			}
		}





		private void trackBarVolumen_Scroll(object sender, EventArgs e)
		{
			if (outputDevice != null)
				outputDevice.Volume = trackBarVolumen.Value / 100f;
		}

		private void btnCargar_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog { Multiselect = true, Filter = "MP3 Files|*.mp3" };
			if (ofd.ShowDialog() == DialogResult.OK)
			{
				foreach (string f in ofd.FileNames)
				{
					playlist.Add(f);
					lstPlaylist.Items.Add(Path.GetFileNameWithoutExtension(f));
				}
				GuardarPlaylist();
			}
		}

		private void btnPlayPausa_Click(object sender, EventArgs e)
		{
			if (outputDevice == null && playlist.Count > 0)
				ReproducirCancion(indiceActual == -1 ? 0 : indiceActual);
			else if (outputDevice?.PlaybackState == PlaybackState.Playing)
			{
				outputDevice.Pause();
				btnPlayPausa.Text = icoPlay;
			}
			else
			{
				outputDevice?.Play();
				btnPlayPausa.Text = icoPausa;
			}
		}

		private void btnSiguiente_Click(object sender, EventArgs e)
		{
			if (playlist.Count == 0) return;

			// Calculamos el siguiente de forma secuencial
			int siguiente = indiceActual + 1;

			// Si llegamos al final, volvemos al inicio (0)
			if (siguiente >= playlist.Count) siguiente = 0;

			ReproducirCancion(siguiente);
		}

		private void btnAnterior_Click(object sender, EventArgs e)
		{
			if (playlist.Count == 0) return;

			// Calculamos el anterior
			int anterior = indiceActual - 1;

			// Si estamos en la primera y damos atrás, vamos a la última
			if (anterior < 0) anterior = playlist.Count - 1;

			ReproducirCancion(anterior);
		}

		private void btnBucle_Click(object sender, EventArgs e)
		{
			repetirCancion = !repetirCancion;
			btnBucle.ForeColor = repetirCancion ? Color.Cyan : Color.Black;
		}

		private void timerProgreso_Tick(object sender, EventArgs e)
		{
			if (audioFile != null)
			{
				trackBarProgreso.Value = (int)audioFile.CurrentTime.TotalSeconds;
				lblTiempo.Text = string.Format("{0:mm\\:ss} / {1:mm\\:ss}",
								 audioFile.CurrentTime, audioFile.TotalTime);
			}
		}

		private void trackBarProgreso_Scroll(object sender, EventArgs e)
		{
			if (audioFile != null)
				audioFile.CurrentTime = TimeSpan.FromSeconds(trackBarProgreso.Value);
		}
		private void ActualizarCaratula(string ruta)
		{
			try
			{
				var file = TagLib.File.Create(ruta);
				if (file.Tag.Pictures.Length > 0)
				{
					var bin = file.Tag.Pictures[0].Data.Data;
					picCaratula.Image = Image.FromStream(new MemoryStream(bin));
				}
				else
				{
					picCaratula.Image = null; // O una imagen por defecto
				}
			}
			catch { picCaratula.Image = null; }
		}
	}
}