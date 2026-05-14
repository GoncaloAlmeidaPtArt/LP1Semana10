using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.Win32.SafeHandles;

namespace FilePower1
{
    public class Program
    {
        private static void Main(string[] args)
        {
            string caminho = args[0];
            Console.WriteLine(caminho);

            Queue<string> coisasDoUser = new();

            while(true)
            {
                string user = Console.ReadLine();

                if(user == "")
                {
                    break;
                }
                else
                {
                    coisasDoUser.Enqueue(user);
                }
            }

            using (StreamWriter sw = new StreamWriter(caminho))
            {
                foreach (string user in coisasDoUser)
                {
                    sw.WriteLine(user);
                }
            }
            
            string s;

            using (StreamReader sr = new StreamReader(caminho))
            {
                while ((s = sr.ReadLine()) != null)
                {
                    Console.WriteLine(s);
                }
            }

            

        }
    }
}
