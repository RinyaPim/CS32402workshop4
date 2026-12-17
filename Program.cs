using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Student Score Processing");

            
             // int[] scores = { 75 , 82, 68 , 90 , 79 };
             // Console.WriteLine("Student Scores");

             // Console.WriteLine($"Count: {scores.Length}");
             // for (int i = 0 ; i <scores.Length ; i++)
             // {
               //  Console.WriteLine($"Index {i}: {scores[i]}");
             // }

             //int[] scores = { 75, 82, 68, 90, 79 };

             //Console.WriteLine($"Before: {scores[2]}");
             //scores[2] = 85;
              //Console.WriteLine($"After: {scores[2]}");
              //Console.WriteLine("Updated Scores:");

             //foreach (int score in scores)
             //{
              //   Console.WriteLine(score);
          //}

           //  Console.WriteLine($"Count: {scores.Length}");

           //int[] scores = { 75, 82, 68, 90, 79 };

            // if (scores.Length == 0)
            // {
             //    Console.WriteLine("No scores.");
             //    return;
            // }
           // int sum = 0;
            // foreach (int score in scores)
            // {
             //   sum += score;
            // }

            // double average = (double)sum / scores.Length;
            // Console.WriteLine($"Count: {scores.Length}");
            // Console.WriteLine($"Sum: {sum}");
            // Console.WriteLine($"Average: {average:F2}");

            //int[] scores = { 75, 82, 68, 90, 79 };

            // if (scores.Length == 0)
            // {
              //   Console.WriteLine("No scores.");
              //   return;
            // }

            // int maxScore = scores[0];
            // int minScore = scores[0];
             
            //foreach (int score in scores)
            // {
               //  if (score > maxScore)
              //   {
                //     maxScore = score;
               //  }

              //   if (score < minScore)
              //   {
                  //   minScore = score;
              //   }
            // }

             //Console.WriteLine($"Max: {maxScore}");
             //Console.WriteLine($"Min: {minScore}");

            //int[] scores = { 75, 82, 68, 90, 79 };
            // int target = 90;
            /// int foundIndex = -1;

            // for (int i = 0; i < scores.Length; i++)
            // {
             //    if (scores[i] == target)
             //    {
              //       foundIndex = i;
              //       break;
             //    }
            // }//
           //  if (foundIndex != -1)
           //  {
            //     Console.WriteLine($"Found at index {foundIndex}");
           //  }
           //  else
           ///  {
            //    Console.WriteLine("Not found");
           //  }

            // int[] sortedScores = (int[])scores.Clone();
          //   Array.Sort(sortedScores);

           //  Console.WriteLine("Original:");
           //  foreach (int score in scores)
           //  {
            ///     Console.Write($"{score} ");
           ///  }

            // Console.WriteLine();
            // Console.WriteLine("Sorted:");
            // foreach (int score in sortedScores)
            // {
          //      Console.Write($"{score} ");
          ///   }
           //  Console.WriteLine();

           //int[,] scores =
            // {
              //  { 80, 75, 90 },
            //    { 70, 85, 88 }
           // };

            // int rows = scores.GetLength(0);
            // int cols = scores.GetLength(1);

            //Console.WriteLine($"Rows: {rows}");
             //Console.WriteLine($"Columns: {cols}");

             //for (int row = 0; row < rows; row++)
             //{
               //  int sum = 0;
                // Console.Write($"Student {row + 1}: ");

               //  for (int col = 0; col < cols; col++)
               //  {
                //     int score = scores[row, col];
                 //    Console.Write($"{score} ");
                 ///   sum += score;
               // }
               // double average = (double)sum / cols;
               //  Console.WriteLine($"| Average: {average:F2}");
             //}


              //  int[][] scores =
             //{
              //   new int[] { 80, 75, 90 },
              //   new int[] { 70, 85 },
               //  new int[] { 88, 92, 78, 84 }
            // };

           // for (int row = 0; row < scores.Length; row++)
            // {
              //   int sum = 0;
              //   int count = scores[row].Length;
               //  Console.Write($"Student {row + 1}: ");

                // for (int col = 0; col < count; col++)
                 //{
                //     int score = scores[row][col];
                //     Console.Write($"{score} ");
                //     sum += score;
              //   }

              //   if (count == 0)
               //  {
                 //    Console.WriteLine("| No scores");
           //}
                // else
               //  {
               //      double average = (double)sum / count;
                //     Console.WriteLine($"| Average: {average:F2}");
               //  }
           // }

             
            // List<int> scores = new List<int>();
            // Console.WriteLine($"Initial Count: {scores.Count}");

            // scores.Add(75);
             //scores.Add(82);
            // scores.Add(68);
            // scores.AddRange(new int[] { 90, 79 });
            // scores.Insert(1, 85);

        //Console.WriteLine("Scores:");
             //for (int i = 0; i < scores.Count; i++)
            // {
           //      Console.WriteLine($"Index {i}: {scores[i]}");
         //}
            // Console.WriteLine($"Current Count: {scores.Count}");
        
        // List<int> scores = new List<int>()
        //      {
        //          75, 82, 68, 90, 79
        //      };

        //      bool removed = scores.Remove(68);
        //      Console.WriteLine($"Remove 68: {removed}");

        //      if (scores.Count > 0)
        //      {
        //         scores.RemoveAt(0);
        //      }

        //      Console.WriteLine($"Contains 90: {scores.Contains(90)}");
        //      Console.WriteLine($"Index of 90: {scores.IndexOf(90)}");
        //      Console.WriteLine($"Count: {scores.Count}");

        //      scores.Sort();
        //      Console.WriteLine("Sorted Scores:");
        //      foreach (int score in scores)
        //      {
        //          Console.Write($"{score} ");
        //      }
        //      Console.WriteLine();
        
            //     int[] scores = { 75, 82, 68 };
            // List<int> scoreList = new List<int>(scores);
            // scoreList.Add(90);
            // int[] result = scoreList.ToArray();

            // Console.WriteLine("Original Array:");
            // foreach (int score in scores)
            // {
            //     Console.Write($"{score} ");
            // }
            // Console.WriteLine();
            // Console.WriteLine("Converted Array:");
            // foreach (int score in result)
            // {
            //     Console.Write($"{score} ");
            // }
            // Console.WriteLine();

            // Console.WriteLine($"Original Length: {scores.Length}");
            // Console.WriteLine($"List Count: {scoreList.Count}");
            // Console.WriteLine($"Result Length: {result.Length}");

            // string input = "  cs-34204  ";
            // string courseCode = input.Trim();
            // courseCode = courseCode.Replace("-", "");
            // courseCode = courseCode.ToUpper();

            // Console.WriteLine($"Original: [{input}]");
            // Console.WriteLine($"Normalized: {courseCode}");
            // Console.WriteLine($"Length: {courseCode.Length}");
            // Console.WriteLine($"Contains 342: {courseCode.Contains("342")}");
            // Console.WriteLine($"Starts with CS: {courseCode.StartsWith("CS")}");
            // Console.WriteLine($"Index of 342: {courseCode.IndexOf("342")}");

            // if (courseCode.Length >= 2)
            // {
            //     string prefix = courseCode.Substring(0, 2);
            //     string number = courseCode.Substring(2);
            //     Console.WriteLine($"Prefix: {prefix}");
            //     Console.WriteLine($"Number: {number}");
            // }

            // bool isMatch = courseCode.Equals(
            //     "cs34204",
            //     StringComparison.OrdinalIgnoreCase);
            // Console.WriteLine($"Match: {isMatch}");
        
            // string input = "75,82,68,90,79";
            // string[] parts = input.Split(',');
            // List<int> scores = new List<int>();

            // Console.WriteLine("Separated Data:");
            // foreach (string part in parts)
            // {
            //     string item = part.Trim();
            //     Console.WriteLine(item);
            //     int score;

            //     if (int.TryParse(item, out score))
            //     {
            //         scores.Add(score);
            //     }
            //     else
            //     {
            //         Console.WriteLine($"Invalid data: {item}");
            //     }
            // }

            // Console.WriteLine("Converted Scores:");
            // foreach (int score in scores)
            // {
            //     Console.Write($"{score} ");
            // }
            // Console.WriteLine();
            // string result = string.Join(" | ", scores);
            // Console.WriteLine($"Joined: {result}");

            Console.WriteLine("STUDENT SCORE PROCESSING");
            Console.WriteLine("Enter scores separated by commas.");
            Console.Write("Scores: ");

            string input = Console.ReadLine() ?? string.Empty;
            string[] parts = input.Split(',');
            List<int> scores = new List<int>();
            int invalidCount = 0;

            foreach (string part in parts)
            {
                string item = part.Trim();
                int score;

                if (int.TryParse(item, out score)
                    && score >= 0 && score <= 100)
                {
                    scores.Add(score);
                }
                else
                {
                    invalidCount++;
                    Console.WriteLine($"Invalid score: [{item}]");
                }
            }

            if (scores.Count == 0)
            {
                Console.WriteLine("No valid scores.");
                return;
            }

            int sum = 0;
            int maxScore = scores[0];
            int minScore = scores[0];

            foreach (int score in scores)
            {
                sum += score;
                if (score > maxScore)
                {
                    maxScore = score;
                }
                if (score < minScore)
                {
                    minScore = score;
                }
            }

            double average = (double)sum / scores.Count;
            int[] sortedScores = scores.ToArray();
            Array.Sort(sortedScores);

            Console.WriteLine();
            Console.WriteLine("SCORE SUMMARY");
            Console.WriteLine($"Valid Count: {scores.Count}");
            Console.WriteLine($"Invalid Count: {invalidCount}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average:F2}");
            Console.WriteLine($"Max: {maxScore}");
            Console.WriteLine($"Min: {minScore}");
            Console.WriteLine($"Original: {string.Join(", ", scores)}");
            Console.WriteLine($"Sorted: {string.Join(", ", sortedScores)}");
        

        }
    }
}
