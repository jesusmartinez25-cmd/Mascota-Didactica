using MaterialSkin;
using MaterialSkin.Controls;
using System;

namespace MascotaVirtual
{
    public partial class frmMascotaVirtual : MaterialForm
    {
        public frmMascotaVirtual()
        {
            InitializeComponent();
            MaterialSkinManager skin = MaterialSkinManager.Instance;
            skin.AddFormToManage(this);
            skin.Theme = MaterialSkinManager.Themes.LIGHT;
        }

        private void frmMascotaVirtual_Load(object sender, EventArgs e)
        {
            AjustarLayout();
        }

        private void AjustarLayout()
        {
            if (ucMascota == null || btnCompletarTarea == null || btnReiniciar == null)
                return;

            int separacion = 20;
            int altoGrupo = ucMascota.Height + separacion + btnCompletarTarea.Height;
            int arriba = Math.Max(12, (ClientSize.Height - altoGrupo) / 2);
            int anchoBotones = btnCompletarTarea.Width + btnReiniciar.Width + separacion;

            ucMascota.Location = new System.Drawing.Point(
                Math.Max(0, (ClientSize.Width - ucMascota.Width) / 2), arriba);

            int izquierdaBotones = Math.Max(0, (ClientSize.Width - anchoBotones) / 2);
            int arribaBotones = arriba + ucMascota.Height + separacion;

            btnCompletarTarea.Location = new System.Drawing.Point(izquierdaBotones, arribaBotones);
            btnReiniciar.Location = new System.Drawing.Point(
                izquierdaBotones + btnCompletarTarea.Width + separacion, arribaBotones);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AjustarLayout();
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {

        }

        private void btnCompletarTarea_Click(object sender, EventArgs e)
        {
            ucMascota.CompletarTarea();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ucMascota.Reiniciar();
        }
    }
}