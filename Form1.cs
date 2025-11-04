using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace ordenamientoMultihilo
{
    public partial class Form1 : Form
    {
        int[] datosOriginales;
        Random rnd = new Random();
        Dictionary<string, double> tiemposEjecucion = new Dictionary<string, double>();

        private int pasosQuick = 0;
        private int pasosMerge = 0;
        private int totalPasosQuick = 1; // mínimo 1 para arrays pequeños
        private int totalPasosMerge = 1;

        public Form1()
        {
            InitializeComponent();
            bgBurbuja.ProgressChanged += bgBurbuja_ProgressChanged;
            bgQuick.ProgressChanged += bgQuick_ProgressChanged;
            bgMerge.ProgressChanged += bgMerge_ProgressChanged;
            bgSelect.ProgressChanged += bgSelect_ProgressChanged;
        }

        private void GuardarEnWord(string nombreAlgoritmo, List<string> iteraciones)
        {
            if (iteraciones == null || iteraciones.Count == 0)
            {
                MessageBox.Show($"No se generaron iteraciones para {nombreAlgoritmo}.", "Advertencia");
                return;
            }

            try
            {
                object missing = System.Reflection.Missing.Value;
                Word.Application wordApp = new Word.Application();
                Word.Document doc = wordApp.Documents.Add(ref missing, ref missing, ref missing, ref missing);

                Word.Paragraph para = doc.Content.Paragraphs.Add(ref missing);
                para.Range.Text = $"Iteraciones de {nombreAlgoritmo}\n\n";

                foreach (var iter in iteraciones)
                    para.Range.InsertAfter(iter + "\n");

                string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"{nombreAlgoritmo}_Iteraciones.docx");

                doc.SaveAs2(ruta);
                doc.Close();
                wordApp.Quit();

                MessageBox.Show($"Archivo guardado: {ruta}", "Éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en Word: " + ex.Message);
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCantidad.Text, out int cantidad) && cantidad > 0)
            {
                datosOriginales = new int[cantidad];
                for (int i = 0; i < cantidad; i++)
                    datosOriginales[i] = rnd.Next(1, 1000);

                MessageBox.Show("Datos generados correctamente.", "Información");
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.", "Error");
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (datosOriginales == null)
            {
                MessageBox.Show("Primero genere los datos.", "Atención");
                return;
            }

           

            bgBurbuja.RunWorkerAsync((int[])datosOriginales.Clone());
            bgQuick.RunWorkerAsync((int[])datosOriginales.Clone());
            bgMerge.RunWorkerAsync((int[])datosOriginales.Clone());
            bgSelect.RunWorkerAsync((int[])datosOriginales.Clone());
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            bgBurbuja.CancelAsync();
            bgQuick.CancelAsync();
            bgMerge.CancelAsync();
            bgSelect.CancelAsync();
            Form1.ActiveForm.Text = "Ordenamiento Multihilo - Detenido";
   
           
        }

        // ================== BURBUJA ==================
        private void bgBurbuja_DoWork(object sender, DoWorkEventArgs e)
        {
            int[] arr = (int[])e.Argument;
            List<string> iteraciones = new List<string>();
            BackgroundWorker worker = sender as BackgroundWorker;

            Stopwatch sw = new Stopwatch();
            sw.Start();

            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (worker.CancellationPending)
                    {
                        e.Cancel = true;
                        return;
                    }
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
                iteraciones.Add(string.Join(", ", arr));
                worker.ReportProgress((i + 1) * 100 / (arr.Length - 1));
            }

            sw.Stop();
            e.Result = new Tuple<List<string>, double>(iteraciones, sw.Elapsed.TotalMilliseconds);
        }

        private void bgBurbuja_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBurbuja.Value = e.ProgressPercentage;
            lblBurbuja.Text = $"Burbuja {e.ProgressPercentage}%";
        }

        private void bgBurbuja_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled) { MessageBox.Show("Burbuja cancelado."); return; }

            var resultado = (Tuple<List<string>, double>)e.Result;
            GuardarEnWord("Burbuja", resultado.Item1);
            tiemposEjecucion["Burbuja"] = resultado.Item2;
            ActualizarGrafico();
        }

        // ================== QUICKSORT ==================
        private void bgQuick_DoWork(object sender, DoWorkEventArgs e)
        {
            int[] arr = (int[])e.Argument;
            List<string> iteraciones = new List<string>();
            pasosQuick = 0;
            totalPasosQuick = Math.Max(1, arr.Length); // asegurar mínimo 1
            Stopwatch sw = new Stopwatch();
            sw.Start();

            QuickSort(arr, 0, arr.Length - 1, bgQuick, iteraciones);

            sw.Stop();
            e.Result = new Tuple<List<string>, double>(iteraciones, sw.Elapsed.TotalMilliseconds);
        }

        private void QuickSort(int[] arr, int low, int high, BackgroundWorker worker, List<string> iteraciones)
        {
            if (worker.CancellationPending) return;
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                iteraciones.Add(string.Join(", ", arr));

                pasosQuick++;
                int progreso = (int)((double)pasosQuick / totalPasosQuick * 100);
                if (progreso > 100) progreso = 100;
                worker.ReportProgress(progreso);

                QuickSort(arr, low, pi - 1, worker, iteraciones);
                QuickSort(arr, pi + 1, high, worker, iteraciones);
            }
        }

        private int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }
            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
            return i + 1;
        }

        private void bgQuick_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressQuick.Value = e.ProgressPercentage;
            lblQuick.Text = $"Quicksort {e.ProgressPercentage}%";
        }

        private void bgQuick_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressQuick.Value = 100;
            lblQuick.Text = "Quicksort 100%";

            var resultado = (Tuple<List<string>, double>)e.Result;
            GuardarEnWord("Quicksort", resultado.Item1);
            tiemposEjecucion["Quicksort"] = resultado.Item2;
            ActualizarGrafico();
        }

        // ================== MERGESORT ==================
        private void bgMerge_DoWork(object sender, DoWorkEventArgs e)
        {
            int[] arr = (int[])e.Argument;
            List<string> iteraciones = new List<string>();
            pasosMerge = 0;
            totalPasosMerge = Math.Max(1, arr.Length);
            Stopwatch sw = new Stopwatch();
            sw.Start();

            MergeSort(arr, 0, arr.Length - 1, iteraciones, bgMerge);

            sw.Stop();
            e.Result = new Tuple<List<string>, double>(iteraciones, sw.Elapsed.TotalMilliseconds);
        }

        private void MergeSort(int[] arr, int l, int r, List<string> iteraciones, BackgroundWorker worker)
        {
            if (worker.CancellationPending) return;
            if (l < r)
            {
                int m = (l + r) / 2;
                MergeSort(arr, l, m, iteraciones, worker);
                MergeSort(arr, m + 1, r, iteraciones, worker);
                Merge(arr, l, m, r);
                iteraciones.Add(string.Join(", ", arr));

                pasosMerge++;
                int progreso = (int)((double)pasosMerge / totalPasosMerge * 100);
                if (progreso > 100) progreso = 100;
                worker.ReportProgress(progreso);
            }
        }

        private void Merge(int[] arr, int l, int m, int r)
        {
            int n1 = m - l + 1;
            int n2 = r - m;
            int[] L = new int[n1];
            int[] R = new int[n2];

            Array.Copy(arr, l, L, 0, n1);
            Array.Copy(arr, m + 1, R, 0, n2);

            int i = 0, j = 0, k = l;
            while (i < n1 && j < n2) arr[k++] = (L[i] <= R[j]) ? L[i++] : R[j++];
            while (i < n1) arr[k++] = L[i++];
            while (j < n2) arr[k++] = R[j++];
        }

        private void bgMerge_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressMerge.Value = e.ProgressPercentage;
            lblMerge.Text = $"Mergesort {e.ProgressPercentage}%";
        }

        private void bgMerge_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressMerge.Value = 100;
            lblMerge.Text = "Mergesort 100%";

            var resultado = (Tuple<List<string>, double>)e.Result;
            GuardarEnWord("Mergesort", resultado.Item1);
            tiemposEjecucion["Mergesort"] = resultado.Item2;
            ActualizarGrafico();
        }

        // ================== SELECTION SORT ==================
        private void bgSelect_DoWork(object sender, DoWorkEventArgs e)
        {
            int[] arr = (int[])e.Argument;
            List<string> iteraciones = new List<string>();
            BackgroundWorker worker = sender as BackgroundWorker;

            Stopwatch sw = new Stopwatch();
            sw.Start();

            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (worker.CancellationPending) { e.Cancel = true; return; }

                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[j] < arr[min]) min = j;

                (arr[min], arr[i]) = (arr[i], arr[min]);
                iteraciones.Add(string.Join(", ", arr));
                worker.ReportProgress((i + 1) * 100 / (arr.Length - 1));
            }

            sw.Stop();
            e.Result = new Tuple<List<string>, double>(iteraciones, sw.Elapsed.TotalMilliseconds);
        }

        private void bgSelect_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressSelect.Value = e.ProgressPercentage;
            lblSelect.Text = $"Selection {e.ProgressPercentage}%";
        }

        private void bgSelect_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            var resultado = (Tuple<List<string>, double>)e.Result;
            GuardarEnWord("SelectionSort", resultado.Item1);
            tiemposEjecucion["SelectionSort"] = resultado.Item2;
            ActualizarGrafico();
        }

        // ================== GRAFICO ==================
        private void ActualizarGrafico()
        {
            if (chartTiempos == null) return;

            chartTiempos.Series.Clear();
            chartTiempos.ChartAreas.Clear();
            chartTiempos.ChartAreas.Add("Area");

            var serie = new System.Windows.Forms.DataVisualization.Charting.Series("Tiempos")
            {
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column
            };

            foreach (var item in tiemposEjecucion)
                serie.Points.AddXY(item.Key, item.Value);

            chartTiempos.Series.Add(serie);
            chartTiempos.ChartAreas[0].AxisX.Title = "Algoritmo";
            chartTiempos.ChartAreas[0].AxisY.Title = "Tiempo (ms)";
        }
    }
}
