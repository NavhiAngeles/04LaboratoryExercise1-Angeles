using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Threads_Method
{
    public partial class FrmBasicThread : Form
    {
            public FrmBasicThread()
        {
            InitializeComponent();
        }
        class MyThreadClass { 
            public static void Thread1()
            {
             for (int Loopcount = 1; Loopcount <= 5; Loopcount++)
                {
                    Thread thread = Thread.CurrentThread;
                    Console.WriteLine("Name of Thread: " + thread.Name + " = " + Loopcount);
                    Thread.Sleep(1500);
                    if (Loopcount == 5)
                    {
                        MessageBox.Show("Thread terminated after 5 attempts.");
                        break;
                    }
                }
            }
}
        private void label1_Click(object sender, EventArgs e)
        {
            Thread t  = new Thread(new ThreadStart(MyThreadClass.Thread1));
            t.Name = "MyThread";
            t.Start();
        }
    }
}
