using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PC_GearD_PulseC
{
    public partial class Form3 : Form
    {
        //一つのフォームのインスタンスを保持するフィールド
        private static Form3 _instance;
        //int stepping_motor_position;

        public Form3()
        {
           InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            _instance = this;
            //stepping_motor_position = get_stepping_motor_position();
        }
        public static Form3 Instance
        {
            get
            {
                //_instanceがnullまたは破棄されているときは、
                //新しくインスタンスを作成する
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new Form3();
                }
                return _instance;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }
  

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public string Form3_Text1
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
        public string Form3_Label3
        {
            get { return label3.Text; }
            set { label3.Text = value; }
        }
    }
}
