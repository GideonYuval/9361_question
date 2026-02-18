using System;
using System.Collections.Generic;

//using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9361_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create the patients 
            Patient p1 = new Patient(13893, 7);
            Patient p2 = new Patient(28834, 7);
            Patient p3 = new Patient(72890, 6);
            Patient p4 = new Patient(12223, 4);
            Patient p5 = new Patient(13335, 4);
            Patient p6 = new Patient(33800, 4);

            // Create a PriorQueue and insert the patients
            PriorQueue pq = new PriorQueue(new Queue<Patient>());
            pq.q.Insert(p1);
            pq.q.Insert(p2);
            pq.q.Insert(p3);
            pq.q.Insert(p4);
            pq.q.Insert(p5);
            pq.q.Insert(p6);

            DisplayQueue(pq);


            Patient p7 = new Patient(0, 8);
            pq.PriorityInsert(p7);
            DisplayQueue(pq);

            Patient p8 = new Patient(1, 7);
            pq.PriorityInsert(p8);
            DisplayQueue(pq);

            pq.Update(33800, 9);
            DisplayQueue(pq);

            pq.Update(72890, 7);
            DisplayQueue(pq);



        }

        static Queue<int> Arr2Q(int[] arr)
        {
            Queue<int> q = new Queue<int>();
            for (int i = 0; i < arr.Length; i++)
                q.Insert(arr[i]);
            return q;
        }

        static void DisplayQueue(PriorQueue pq)
        {
            // Create a temporary queue to print the content of the original queue
            Queue<Patient> tmp = new Queue<Patient>();
            while (!pq.q.IsEmpty())
            {
                Patient p = pq.q.Remove();
                Console.WriteLine($"Patient id = {p.GetId()}, priority = {p.GetPriority()}");
                tmp.Insert(p);
            }
            // Reinsert the patients back into the original queue
            while (!tmp.IsEmpty())
            {
                pq.q.Insert(tmp.Remove());
            }
            Console.WriteLine("====================");
        }
    }

    class PriorQueue
    {
        public Queue<Patient> q;

        public PriorQueue(Queue<Patient> q)
        {
            this.q = new Queue<Patient>();
        }

        //update the patient with id to new priority, and insert correctly to the Q
        public void Update(int id, int pri) //סעיף ב
        {

        }
        public void PriorityInsert(Patient p) //סעיף א
        {

        }

    }

    class Patient
    {
        private int id;
        private int priority;

        public Patient(int id, int priority)
        {
            this.id = id;
            this.priority = priority;
        }

        public int GetPriority()
        {
            return this.priority;
        }

        public void SetPriority(int priority)
        {
            this.priority = priority;
        }

        public int GetId()
        {
            return this.id;
        }


    }
}
