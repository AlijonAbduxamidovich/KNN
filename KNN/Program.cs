using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace KNN
{
    internal class Program
    {
        //ikki nuqta orasidagi masofa
        public static double Evklid(List<double>A, List<double> B)
        {
            double result = 0;
            for (int i = 0; i < A.Count; i++)
            {
                result += (A[i] - B[i]) * (A[i] - B[i]);
            }

            result = Math.Sqrt(result); 
            return result;
        }

        //kiruvchi datasetni double tipiga o'girib beradi
        public static List<List<double>> ConvertToDouble(List<List<string>> StrMatrix)
        {
            List<List<double>> Result = new List<List<double>>();

            foreach (var i in StrMatrix)
            {
                List<double> DoubleMatrix = new List<double>();
                foreach (var j in i)
                {
                    DoubleMatrix.Add(Convert.ToDouble(j));
                }
                Result.Add(DoubleMatrix);
            }
           
            return Result;
        }

        // fayldan o'qib olish
        public static List<List<string>> ReadFile(string path) 
        {
            using (StreamReader sr = new StreamReader(path))
            {
                List <List<string>> Result = new List<List<string>>();
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    Result.Add(line.Trim().Split(',').Select(x=>x.Trim()).ToList());
                }

                return Result;
            }
        }
        
        public static List<double> dictanse(List<double> A ,List<List<double>> Matrix)
        {
            
            var values = new List<double>();
            foreach (var i in Matrix)
            {
                values.Add(Evklid(A,i));
            }

            values.Sort();
            return values;

        }

        public static List<double> GetTargets(List<List<double>> Dataset)
        {
            List<double> targets = new List<double>();
            foreach(var i in Dataset)
            {
                targets.Add(i[0]);
            }
            return targets;
        }

        public static List<List<double>> RemoveTargets(List<List<double>> dataset)
        {
            foreach(var i in dataset)
            {
                i.RemoveAt(0);
            }

            return dataset;
        }
       
        public static int MinCountClass(List<double> targets)
        {
            List<(int, double)> values = new List<(int, double)>();
            foreach (var target in targets)
            {
                int index = values.FindIndex(x => x.Item2 == target);
                if (index != -1)
                {
                    var item = values[index];
                    values[index] = (item.Item1 + 1, item.Item2);
                }
                else values.Add((1, target));
            }


            return values.Select(x=>x.Item1).Min();
        }
        static void Main(string[] args)
        {
            List<List<double>> DataSet = ConvertToDouble(ReadFile("C:\\Users\\user\\Desktop\\Values.txt"));
            int k = MinCountClass(GetTargets(DataSet));
            DataSet  = RemoveTargets(DataSet);

            foreach (var i in DataSet)
            {
                foreach (var j in i)
                {
                    Console.Write(j+",  ");
                }
                Console.WriteLine();
            }


            for (int i = 2; i <= k; i++)
            {
                Console.WriteLine($"----------------------k = {i}----------------------");

                for (int j = 0; j < DataSet.Count; j++)
                {
                    var Data = dictanse(DataSet[j], DataSet);
                    double Zichlik = 1 / Data.Take(i+1).Max();

                    Console.WriteLine($"Ro[{j}] = {Zichlik}");
                }
            }



        }
    }
}
