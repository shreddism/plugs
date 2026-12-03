using System;
using System.IO;
using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace P2 {
    public class P2C {
        public P2C() {
            loop();   
        }

        public void loop() {

            using (StreamWriter writer = new StreamWriter("output.txt", append: true))
            {
                writer.WriteLine("static readonly double[][][] PPFWeights = {");
                for (int i = 1; i < 65; i++) {
                    writer.Write("new double[][]{");
                    for (int j = 1; j < Math.Min(i, 10); j++) {
                        writer.Write("new double[]{");
                        double[] curr = InterceptWeights(i, j);                
                        for (int k = 0; k < i; k++) {
                            writer.Write(curr[k]);
                            if (k != i - 1)
                                writer.Write(",");
                        }
                        if (j != Math.Min(i, 10) - 1)
                            writer.Write("},");
                        else
                            writer.Write("}");
                    }
                    if (i != 64)
                        writer.WriteLine("},");
                    else
                        writer.WriteLine("}");
                }
                writer.WriteLine("};");
            }   
        }

        static double[] InterceptWeights(int n, int degree)
        {
            var V = Matrix<double>.Build.Dense(n, degree + 1,
                (i, j) => Math.Pow(i / (double)(n - 1), j));

            return V.PseudoInverse().Row(0).ToArray();
        }
    }   
}