using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ListaDobleCircular
{
    public partial class MainWindow : Window
    {
        List<string> lista = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtNodo_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtNodo.Text == "Ingrese valor del nodo")
            {
                txtNodo.Text = "";
                txtNodo.Foreground = Brushes.Black;
            }
        }

        private void txtNodo_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNodo.Text))
            {
                txtNodo.Text = "Ingrese valor del nodo";
                txtNodo.Foreground = Brushes.Gray;
            }
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            var valor = txtNodo.Text.Trim();
            if (string.IsNullOrEmpty(valor) || valor == "Ingrese valor del nodo")
            {
                MessageBox.Show("Ingrese valor");
                return;
            }

            lista.Add(valor);
            txtNodo.Text = "";
            Dibujar();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var valor = txtNodo.Text.Trim();
            if (lista.Remove(valor))
                MessageBox.Show("Eliminado");
            else
                MessageBox.Show("No encontrado");

            txtNodo.Text = "";
            Dibujar();
        }

        private void BtnModificar_Click(object sender, RoutedEventArgs e)
        {
            if (lista.Count == 0)
            {
                MessageBox.Show("Lista vacía");
                return;
            }

            var nuevoValor = txtNodo.Text.Trim();
            if (string.IsNullOrEmpty(nuevoValor) || nuevoValor == "Ingrese valor del nodo")
            {
                MessageBox.Show("Ingrese valor nuevo");
                return;
            }

            lista[lista.Count - 1] = nuevoValor;
            txtNodo.Text = "";
            Dibujar();
        }

        private void Dibujar()
        {
            canvasLista.Children.Clear();
            if (lista.Count == 0) return;

            double ancho = canvasLista.ActualWidth;
            double alto = canvasLista.ActualHeight;
            double cx = ancho == 0 ? 370 : ancho / 2;
            double cy = alto == 0 ? 160 : alto / 2;
            double radio = Math.Min(cx, cy) - 60;
            int n = lista.Count;
            double paso = 2 * Math.PI / n;

            if (n == 1)
            {
                double ang = -Math.PI / 2;
                double x = cx + radio * Math.Cos(ang);
                double y = cy + radio * Math.Sin(ang);
                var circuloSolo = new Ellipse
                {
                    Width = 46,
                    Height = 46,
                    Stroke = Brushes.MediumPurple,
                    StrokeThickness = 2,
                    Fill = Brushes.Lavender
                };
                Canvas.SetLeft(circuloSolo, x - 23);
                Canvas.SetTop(circuloSolo, y - 23);
                canvasLista.Children.Add(circuloSolo);

                var textoSolo = new System.Windows.Controls.TextBlock
                {
                    Text = lista[0],
                    FontWeight = FontWeights.Bold,
                    FontSize = 12
                };
                Canvas.SetLeft(textoSolo, x - 8);
                Canvas.SetTop(textoSolo, y - 8);
                canvasLista.Children.Add(textoSolo);
                return;
            }

            for (int i = 0; i < n; i++)
            {
                double ang1 = i * paso - Math.PI / 2;
                double ang2 = ((i + 1) % n) * paso - Math.PI / 2;
                double x1 = cx + radio * Math.Cos(ang1);
                double y1 = cy + radio * Math.Sin(ang1);
                double x2 = cx + radio * Math.Cos(ang2);
                double y2 = cy + radio * Math.Sin(ang2);

                double offset = 6;
                double dx = x2 - x1;
                double dy = y2 - y1;
                double longitud = Math.Sqrt(dx * dx + dy * dy);
                double nx = 0, ny = 0;
                if (longitud > 1e-6)
                {
                    nx = -dy / longitud * offset;
                    ny = dx / longitud * offset;
                }

                canvasLista.Children.Add(new Line
                {
                    X1 = x1 + nx,
                    Y1 = y1 + ny,
                    X2 = x2 + nx,
                    Y2 = y2 + ny,
                    Stroke = Brushes.DodgerBlue,
                    StrokeThickness = 2
                });

                canvasLista.Children.Add(new Line
                {
                    X1 = x2 - nx,
                    Y1 = y2 - ny,
                    X2 = x1 - nx,
                    Y2 = y1 - ny,
                    Stroke = Brushes.LightCoral,
                    StrokeThickness = 2
                });

                var circulo = new Ellipse
                {
                    Width = 46,
                    Height = 46,
                    Stroke = Brushes.MediumPurple,
                    StrokeThickness = 2,
                    Fill = Brushes.Lavender
                };
                Canvas.SetLeft(circulo, x1 - 23);
                Canvas.SetTop(circulo, y1 - 23);
                canvasLista.Children.Add(circulo);

                var texto = new System.Windows.Controls.TextBlock
                {
                    Text = lista[i],
                    FontWeight = FontWeights.Bold,
                    FontSize = 12
                };
                Canvas.SetLeft(texto, x1 - 8);
                Canvas.SetTop(texto, y1 - 8);
                canvasLista.Children.Add(texto);
            }
        }
    }
}
