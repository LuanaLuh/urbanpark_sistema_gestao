using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark
{
    public partial class frmRegistrarSaida : Form
    {
        private string _numVaga;
        private int _idVaga;



        public frmRegistrarSaida()
        {
            InitializeComponent();
        }

        public frmRegistrarSaida(string numVaga, int idVaga): this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;
        }
        
         
        private void lblValorAPagar_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpBuscarVeiculo_Enter(object sender, EventArgs e)
        {

        }

        private void picBuscarPlaca_Click(object sender, EventArgs e)
        {

        }

        private void frmRegistrarSaida_Load(object sender, EventArgs e)
        {

        }
    }
}
