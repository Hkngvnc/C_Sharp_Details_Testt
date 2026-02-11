using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;//bu önemli
using System.Configuration;//app conffig ile çoğu yerden tek bir sql baglantısına baglanmak için kullanırız

namespace ado.ornek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(ConfigurationManager.AppSettings["Baglanti"]);
            if (baglanti.State==ConnectionState.Closed)
            {
                baglanti.Open();
            }
            if (baglanti.State==ConnectionState.Open)
            {
                baglanti.Close();
            }






            
           
        }
    }
}
