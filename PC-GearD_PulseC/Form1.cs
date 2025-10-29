//using Arduino_PID_Thermal_Control;
using PC_GearD_PulseC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Application = System.Windows.Forms.Application;


namespace PC_GearD_PulseC
{
    public partial class Form1 : Form
    {
        string default_portname = "COM7"; // デフォルトCOMポート
        string[] ports;
        bool monitor_enable = false;
        bool verbose = false;// 詳細表示フラグ
        string[] current_parameters;
        string temp_file_name;
        StreamWriter temp_file;
        int job = 0;
        int iteration_number = 0;
      

        public Form1()
        {
            InitializeComponent();
            FormClosing += Form1_FormClosing;
            add_serial_portname();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen == true)
            {
                comclose();
            }
            else
            {
                button1.Enabled = true;
                button4.Enabled = false;
            }
            button2.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;
        }

        private void add_serial_portname()
        {
            ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                comboBox1.Items.Add(port);
            }
            comboBox1.SelectedIndex = comboBox1.Items.Count - 1;

            if (comboBox1.FindString(default_portname) > 0)
            {
                comboBox1.SelectedIndex = comboBox1.FindString(default_portname);
            }
            serialPort1.PortName = comboBox1.SelectedItem.ToString();
        }
       
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private bool comopen()
        {
            if (serialPort1.IsOpen == false)
            {
                try
                {
                    serialPort1.BaudRate = 115200; // ArduinoソースのSerial　ボーレートと合わせる
                    serialPort1.Open();
                    while (serialPort1.IsOpen == false)
                    {
                        // ポートがオープンするまで待つ
                    }
                    textBox1.AppendText("Gear Driver & Pulse Counterをオープンしています\r\n\r\n");
                                       
                    serialPort1.ReadExisting(); //バッファを空に（"Reset"を読み飛ばす）

                    if (devicecheck() == 0) //接続チェック
                    {
                        textBox1.AppendText("Gear Driver & Pulse Counterを接続しました (" + serialPort1.PortName + ")\r\n\r\n");
                        
                        current_parameters = get_current_parameters();
                        verbose = false; // デフォルトでは詳細表示をオフにする
                        if (!verbose)
                        {
                            string responce = arduino_send_recv("b");
                        }
                        label9.Text = current_parameters[0];
                        label10.Text = current_parameters[1];
                        label11.Text = current_parameters[2];
                        return true;
                    }
                    else {
                        textBox1.AppendText("誤ったCOMポートを選択しています。他のCOMポートを試してください。\r\n\r\n");
                        comclose();
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    textBox1.AppendText(ex.Message);
                    textBox1.AppendText("COMポートオープンに失敗しました。別のCOMポートを試してください。\r\n\r\n");
                    comclose();
                    return false;
                }
            }
            return true;
        }


        private int devicecheck()
        {
            try
            {
                textBox1.AppendText("device チェック開始\n\r\n\r");
                string a = "GDPC";
                string r = arduino_send_recv("R"); //Arduinoをリセット
                string c = arduino_send_recv("c");
                c = c.TrimEnd('\r', '\n'); //改行コード削除
                textBox1.AppendText("device チェック終了\r\n\r\n");
                if (a == c) //接続成功すれば "GDPC" がArduinoから返ってくる
                {
                    r = arduino_send_recv("b"); //簡潔モード（PC用）に設定
                    Thread.Sleep(1000); //Serial port のタイムアウト例外対策 900 msでは不足
                    return 0; //正しければ0を返す
                }
                else
                {
                    return 1; //間違っていれば1を返す
                }
            }
            catch (Exception ex)
            {
                textBox1.AppendText(ex.Message);
                textBox1.AppendText("COMポートからが反応がありません\r\n\r\n");
                comclose();
                return -1;
            }
        }



        private void comclose()
        {

            if (serialPort1.IsOpen == true)
            {
                arduino_send("r");
                serialPort1.Close();
                textBox1.AppendText("Gear Driver & Pulse Counterを切断しました (" + serialPort1.PortName + ")\r\n\r\n");
                button2.BackColor = SystemColors.Control;
                button1.Enabled = true;
                button4.Enabled = false;
            }
        }

        private string[] get_current_parameters() //現在のパラメーター収得
        {
            string[] current_parameters;
            string parameters;
            parameters = arduino_send_recv("l");
            current_parameters = parameters.Split(','); //カンマ区切りで分割
            return current_parameters;
        }

        private int get_stepping_motor_position()
        {
            string position;
            position = arduino_send_recv("p");
            return int.Parse(position);
        }

        private string arduino_send_recv(string send_message)//Arduinoにメッセージ送信、コールバックあり
        {
            string recv_message;
            serialPort1.ReadExisting(); //バッファを空に
            serialPort1.Write(send_message); //メッセージ送信
            serialPort1.ReadTimeout = 10000; //タイムアウトを5秒に設定
            recv_message = serialPort1.ReadLine();//メッセージ受信
            return recv_message;
        }

        private void arduino_send(string send_message)//Arduinoにメッセージ送信、コールバックなし
        {
            serialPort1.Write(send_message);
        }

 
        private void button1_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {
                serialPort1.PortName = comboBox1.SelectedItem.ToString();
                if (comopen() == true)
                {
                    button1.Enabled = false;
                    button4.Enabled = true;
                    button2.Enabled = true;
                    button6.Enabled = true;
                    button7.Enabled = true;
                    button8.Enabled = false;
                    button9.Enabled = true;
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
             if (monitor_enable == false)
            {
                monitor_enable = true;
                if (serialPort1.IsOpen)
                {
                    job++;
                    arduino_send("m");
                    textBox1.AppendText("Multimode start  Job. " + job + "\r\n");

                    button2.Enabled = false;
                    button4.Enabled = false;
                    button5.Enabled = false;
                    button6.Enabled = false;
                    button7.Enabled = false;
                    button8.Enabled = false;
                    button9.Enabled = false;

                    iteration_number = 0;
                   
                    if(File.Exists(temp_file_name))
                    {
                        temp_file.Close();
                        File.Delete(temp_file_name);
                    }
                    temp_file_name = Path.GetTempFileName();
                    Encoding enc = Encoding.GetEncoding("Shift_JIS");
                    temp_file = new StreamWriter(temp_file_name);
                    DateTime dateTime = DateTime.Now;
                    temp_file.WriteLine("#" + dateTime.ToString("yyyy/MM/dd  HH:mm:ss") + "  Job. " + job.ToString());
                }
                else
                {
                    textBox1.AppendText("COMポ－トが開かれていません\r\n\r\n");
                }

                report_run();
                button2.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;
                button6.Enabled = true;
                button7.Enabled = true;
                button8.Enabled = true;
                button9.Enabled = true;
            }
        }

        private int report_run()
        {
            int j = 0;
            int i_max = int.Parse(label10.Text);
            for (j = 0;  j < i_max; j++ )
            {
                iteration_number++;
                string report = serialPort1.ReadLine(); //Arduinoからのデータを読み込む
                report = report.Replace("\r",""); // 改行コード\rを削除

                    textBox1.AppendText(report + "\r\n");
                    temp_file.WriteLine(report.Replace("\t", ","));
                //}
            }
            monitor_enable = false;
            textBox1.AppendText("Multimode done\r\n\r\n");
            return 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (monitor_enable == true)
            {
                monitor_enable = false;
                button6.Enabled = true;
                button7.Enabled = true;
                button8.Enabled = true;
                button9.Enabled = true;
                if (serialPort1.IsOpen)
                {
                    button2.BackColor = SystemColors.Control;
                }
                else
                {
                    textBox1.AppendText("COMポートが開かれていません\r\n\r\n");
                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                if (monitor_enable == false)
                {
                    comclose();
                    button2.Enabled = false;
                    button6.Enabled = false;
                    button7.Enabled = false;
                    button9.Enabled = false;
                    verbose = false; // 詳細表示をオフにする
                }
                else
                {
                    MessageBox.Show("Controller is now running");
                }
            }
        }



        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 質問ダイアログを表示する
            DialogResult result = MessageBox.Show("終了しますか？", "質問", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                // はいボタンをクリックしたときはウィンドウを閉じる
                e.Cancel = true;
            }
            else
            {
                //COMポートを閉じて終了
                
                if (serialPort1.IsOpen)
                {
                    arduino_send("r");
                    serialPort1.Close();
                }

                if (temp_file != null)
                {
                    temp_file.Close();
                    File.Delete(temp_file_name);
                }
                
                
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                string single_mode_response; 
                textBox1.AppendText("Singlemode start\r\n");
                monitor_enable = true;
                button2.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
                button7.Enabled = false;
                button8.Enabled = false;
                button9.Enabled = false;
                single_mode_response = arduino_send_recv("s");
                textBox1.AppendText(single_mode_response + "\r\n");
                single_mode_response = serialPort1.ReadLine();
                textBox1.AppendText("Single mode done\r\n\r\n");
                monitor_enable = false;
                button2.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;
                button6.Enabled = true;
                button7.Enabled = true;
                button8.Enabled = false;
                button9.Enabled = true;
            }
            else
            {
                textBox1.AppendText("ポートは開かれていません\r\n\r\n");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen == false)
            {
                textBox1.AppendText("COMポートが開かれていません\r\n\r\n");
                return;
            }
            Form2.Instance.Form2_Text1 = label9.Text;
            Form2.Instance.Form2_Text2 = label10.Text;
            Form2.Instance.Form2_Text3 = label11.Text;
            Form2.Instance.Form2_Label19 = label9.Text;
            Form2.Instance.Form2_Label20 = label10.Text;
            Form2.Instance.Form2_Label21 = label11.Text;
            button2.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button9.Enabled = false;
            Form2.Instance.ShowDialog();
            if (Form2.Instance.DialogResult == DialogResult.OK)
            {
                // OKボタンがクリックされた場合、パラメータを更新
                label9.Text = Form2.Instance.Form2_Text1;
                label10.Text = Form2.Instance.Form2_Text2;
                label11.Text = Form2.Instance.Form2_Text3;

                
                arduino_send("t" + label9.Text);
                Thread.Sleep(1000);
                arduino_send("n" + label10.Text);
                Thread.Sleep(1000);
                arduino_send("g" + label11.Text);
                Thread.Sleep(1000);
                
                current_parameters = get_current_parameters();
                textBox1.AppendText("New parameters are\n\r\n\r");
                textBox1.AppendText(current_parameters[0] + "\t" + current_parameters[1] + "\t"
                    + current_parameters[2] + "\n\r\n\r");
            }
            else if (Form2.Instance.DialogResult == DialogResult.Cancel)
            {
                // Cancelボタンがクリックされた場合パラメータ変更をしない
            }
            else
            {
                MessageBox.Show("パラメータの更新に失敗しました。");

            }
            button2.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button9.Enabled = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "data" + job.ToString() + ".csv";
            saveFileDialog1.Filter = "csv型式ファイル(*.csv)|*.csv";
            saveFileDialog1.Title = "Save an DATA File";
            DialogResult result = saveFileDialog1.ShowDialog();

            if (result == DialogResult.OK) {
                // OKボタンがクリックされたときの処理
                if (saveFileDialog1.FileName != "")
                {
                    try
                    {
                        // 一次ファイルをsaveFileDialog1.FileNameにコピー

                        if (temp_file != null)
                        {
                            temp_file.Close();
                            File.Copy(@temp_file_name, @saveFileDialog1.FileName, true);
                            MessageBox.Show("データを保存しました: " + saveFileDialog1.FileName);
                            // 一時ファイルを削除
                            File.Delete(temp_file_name);
                            button8.Enabled = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("データの保存に失敗しました: " + ex.Message);
                    }
                }

            }
            else
            {
                // キャンセルボタンがクリックされたときの処理
                MessageBox.Show("保存がキャンセルされました。");
                return;
            }
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button9.Enabled = false;
            
            Form3.Instance.Form3_Label3 = get_stepping_motor_position().ToString();
            Form3.Instance.Form3_Text1 = "0";

            Form3.Instance.ShowDialog();
            int number_of_rewind;

            if (Form3.Instance.DialogResult == DialogResult.OK)
            {
                number_of_rewind = int.Parse(Form3.Instance.Form3_Text1);
                string response = arduino_send_recv("r" + number_of_rewind);
                textBox1.AppendText("\r\nリワインドを実行しました。\r\n");
            }
            else if (Form3.Instance.DialogResult == DialogResult.Cancel)
            {
                textBox1.AppendText("\r\nリワインドを中止しました。\r\n");
            }
            button2.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button9.Enabled = true;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }
    }
}
