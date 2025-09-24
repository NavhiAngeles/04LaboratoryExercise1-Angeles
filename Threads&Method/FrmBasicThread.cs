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
        class MyThreadClass
        {
            public static void Thread1()
            {
                for (int Loopcount = 0; Loopcount < 5; Loopcount++)
                {
                    Thread thread = Thread.CurrentThread;
                    Console.WriteLine("Name of Thread: " + thread.Name + " = " + Loopcount);
                    Thread.Sleep(1500);
                   
                }
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread t = new Thread(new ThreadStart(MyThreadClass.Thread1));
            t.Name = "MyThread";


            Console.WriteLine("-Before starting thread-");

            Thread ThreadA = new Thread(() => MyThreadClass.Thread1());
            ThreadA.Name = "A";
            Thread ThreadB = new Thread(() => MyThreadClass.Thread1());
            ThreadB.Name = "B";

            ThreadA.Start();
            ThreadB.Start();

            ThreadA.Join();
            ThreadB.Join();

            label1.Text = "-End of Thread-";
            Console.WriteLine("-End of Thread-");
        }
    }
}
