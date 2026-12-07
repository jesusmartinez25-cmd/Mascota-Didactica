using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

// IMPORTANTE: deja aquí el MISMO namespace que tiene tu archivo ucMascotaVirtual.Designer.cs
namespace MascotaVirtual
{
    // Los 3 estados emocionales de la mascota
    public enum EmocionMascota
    {
        Cansada,
        Neutral,
        Feliz
    }

    public partial class ucMascotaVirtual : UserControl
    {
        // ================== CONFIGURACIÓN (puedes cambiar estos números) ==================
        private const int TareasParaNeutral = 1; // desde 1 tarea completada -> Neutral
        private const int TareasParaFeliz = 3;   // desde 3 tareas completadas -> Feliz
        // Con 0 tareas completadas la mascota está Cansada

        // ================== ESTADO ==================
        private int _tareasCompletadas = 0;
        private EmocionMascota _emocion = EmocionMascota.Cansada;

        // Las 3 imágenes de la mascota (se cargan una sola vez)
        private Image _imgFeliz;
        private Image _imgNeutral;
        private Image _imgCansada;

        public ucMascotaVirtual()
        {
            InitializeComponent();

            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent; // se ve el fondo del formulario alrededor de la tarjeta
            DoubleBuffered = true;         // evita parpadeo al redibujar
            ResizeRedraw = true;           // redibuja si cambia el tamaño del control

            CargarImagenes();
            ActualizarEmocion();
        }

        // El Designer conecta el evento Load con este método, por eso tiene que existir.
        private void ucMascotaVirtual_Load(object sender, EventArgs e)
        {
        }

        // ================== IMÁGENES ==================

        // Aquí se conectan las imágenes con cada emoción.
        // Los textos entre comillas deben ser los NOMBRES de tus imágenes en Resources.
        private void CargarImagenes()
        {
            _imgFeliz = CargarRecurso("mascota_feliz");
            _imgNeutral = CargarRecurso("mascota_neutral");
            _imgCansada = CargarRecurso("mascota_cansada");
        }

        // Busca una imagen por su nombre dentro de los Resources de tu proyecto.
        // Si no la encuentra devuelve null (y el control muestra un aviso en vez de fallar).
        private Image CargarRecurso(string nombre)
        {
            try
            {
                foreach (Type tipo in typeof(ucMascotaVirtual).Assembly.GetTypes())
                {
                    // La clase de recursos de tu proyecto se llama "Resources" y está en un namespace "...Properties"
                    if (tipo.Name == "Resources" && tipo.Namespace != null && tipo.Namespace.EndsWith("Properties"))
                    {
                        PropertyInfo propiedad = tipo.GetProperty(
                            nombre,
                            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                        if (propiedad != null)
                            return propiedad.GetValue(null, null) as Image;
                    }
                }
            }
            catch (Exception)
            {
                // Si algo falla, devolvemos null y se mostrará el aviso en pantalla
            }
            return null;
        }

        // ================== PROPIEDADES Y MÉTODOS PÚBLICOS ==================

        // Cantidad de tareas completadas. Al cambiarla, la mascota cambia de emoción.
        public int TareasCompletadas
        {
            get { return _tareasCompletadas; }
            set
            {
                _tareasCompletadas = Math.Max(0, value); // nunca negativo
                ActualizarEmocion();
            }
        }

        // Emoción actual (solo lectura)
        public EmocionMascota Emocion
        {
            get { return _emocion; }
        }

        // Llámalo cada vez que se complete una tarea
        public void CompletarTarea()
        {
            TareasCompletadas = _tareasCompletadas + 1;
        }

        // Vuelve a 0 tareas
        public void Reiniciar()
        {
            TareasCompletadas = 0;
        }

        // ================== LÓGICA ==================

        // Decide la emoción según la cantidad de tareas y manda a redibujar
        private void ActualizarEmocion()
        {
            if (_tareasCompletadas >= TareasParaFeliz)
                _emocion = EmocionMascota.Feliz;
            else if (_tareasCompletadas >= TareasParaNeutral)
                _emocion = EmocionMascota.Neutral;
            else
                _emocion = EmocionMascota.Cansada;

            Invalidate(); // le dice a Windows: "vuelve a llamar a OnPaint"
        }

        // Devuelve la imagen que corresponde a la emoción actual
        private Image ImagenActual()
        {
            switch (_emocion)
            {
                case EmocionMascota.Feliz: return _imgFeliz;
                case EmocionMascota.Neutral: return _imgNeutral;
                default: return _imgCansada;
            }
        }

        // Nombre de la imagen actual (solo se usa para el aviso si no se encuentra)
        private string NombreImagenActual()
        {
            switch (_emocion)
            {
                case EmocionMascota.Feliz: return "mascota_feliz";
                case EmocionMascota.Neutral: return "mascota_neutral";
                default: return "mascota_cansada";
            }
        }

        private Color ColorIndicador()
        {
            switch (_emocion)
            {
                case EmocionMascota.Feliz: return Color.FromArgb(67, 160, 71);      // verde
                case EmocionMascota.Neutral: return Color.FromArgb(30, 136, 229);   // azul
                default: return Color.FromArgb(239, 108, 0);                        // naranja
            }
        }

        private string TextoEmocion()
        {
            switch (_emocion)
            {
                case EmocionMascota.Feliz: return "Feliz";
                case EmocionMascota.Neutral: return "Neutral";
                default: return "Cansada";
            }
        }

        // ================== DIBUJO ==================

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // bordes suaves
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            if (Width < 120 || Height < 160) return; // muy pequeño, no dibujamos

            // 1) Tarjeta de fondo con esquinas redondeadas
            Rectangle tarjeta = new Rectangle(4, 4, Width - 9, Height - 9);
            using (GraphicsPath ruta = RectanguloRedondeado(tarjeta, 20))
            using (SolidBrush fondo = new SolidBrush(Color.FromArgb(250, 250, 250)))
            using (Pen bordeTarjeta = new Pen(Color.FromArgb(210, 210, 210), 2))
            {
                g.FillPath(fondo, ruta);
                g.DrawPath(bordeTarjeta, ruta);
            }

            // 2) Zona donde va la imagen (arriba), dejando espacio abajo para el indicador
            int alturaTextos = 70;
            Rectangle zonaMascota = new Rectangle(
                tarjeta.X + 15,
                tarjeta.Y + 15,
                tarjeta.Width - 30,
                tarjeta.Height - alturaTextos - 30);

            DibujarMascota(g, zonaMascota);
            DibujarIndicador(g, tarjeta);
        }

        // Dibuja la imagen de la emoción actual, centrada y sin deformarla
        private void DibujarMascota(Graphics g, Rectangle zona)
        {
            Image img = ImagenActual();
            if (img == null)
            {
                DibujarAvisoFaltaImagen(g, zona);
                return;
            }

            // Escala para que la imagen quepa en la zona manteniendo su proporción
            float escala = Math.Min((float)zona.Width / img.Width, (float)zona.Height / img.Height);
            int ancho = (int)(img.Width * escala);
            int alto = (int)(img.Height * escala);

            // Centrada dentro de la zona
            int x = zona.X + (zona.Width - ancho) / 2;
            int y = zona.Y + (zona.Height - alto) / 2;

            g.InterpolationMode = InterpolationMode.HighQualityBicubic; // buena calidad al reducir
            g.DrawImage(img, x, y, ancho, alto);
        }

        // Aviso en rojo cuando no se encuentra la imagen en Recursos del proyecto.
        private void DibujarAvisoFaltaImagen(Graphics g, Rectangle zona)
        {
            using (StringFormat centro = new StringFormat())
            using (Font fuente = new Font("Segoe UI", 10f))
            using (SolidBrush rojo = new SolidBrush(Color.Firebrick))
            {
                centro.Alignment = StringAlignment.Center;
                centro.LineAlignment = StringAlignment.Center;
                g.DrawString(
                    "No se encontró la imagen \"" + NombreImagenActual() + "\" en Resources",
                    fuente, rojo, zona, centro);
            }
        }

        // Indicador claro del estado de ánimo actual (pastilla de color + texto)
        private void DibujarIndicador(Graphics g, Rectangle tarjeta)
        {
            Rectangle pastilla = new Rectangle(tarjeta.X + tarjeta.Width / 2 - 70, tarjeta.Bottom - 62, 140, 30);
            Rectangle zonaTareas = new Rectangle(tarjeta.X, pastilla.Bottom + 2, tarjeta.Width, 24);

            using (GraphicsPath ruta = RectanguloRedondeado(pastilla, 15))
            using (SolidBrush colorPastilla = new SolidBrush(ColorIndicador()))
            using (StringFormat centro = new StringFormat())
            using (Font fuenteEstado = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Font fuenteTareas = new Font("Segoe UI", 9.5f))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush gris = new SolidBrush(Color.FromArgb(90, 90, 90)))
            {
                centro.Alignment = StringAlignment.Center;
                centro.LineAlignment = StringAlignment.Center;

                g.FillPath(colorPastilla, ruta);
                g.DrawString("Ánimo: " + TextoEmocion(), fuenteEstado, blanco, pastilla, centro);
                g.DrawString("Tareas completadas: " + _tareasCompletadas, fuenteTareas, gris, zonaTareas, centro);
            }
        }

        // Crea la forma de un rectángulo con esquinas redondeadas
        private GraphicsPath RectanguloRedondeado(Rectangle r, int radio)
        {
            int d = radio * 2;
            GraphicsPath ruta = new GraphicsPath();
            ruta.AddArc(r.X, r.Y, d, d, 180, 90);
            ruta.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            ruta.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            ruta.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            ruta.CloseFigure();
            return ruta;
        }
    }
}