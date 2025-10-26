
using System;
using System.IO;

class Program
{
    static void Main()
    {
        double alpha=1.1, beta=0.4, gamma=0.4, delta=0.1;
        double t0=0.0, t1=30.0; int steps=600;
        double h=(t1-t0)/steps;

        double prey=10.0, pred=5.0;
        Console.WriteLine("# t, prey, predator");

        using var sw = new StreamWriter("lotka_volterra.csv");
        sw.WriteLine("t,prey,predator");

        for (int i=0;i<=steps;i++)
        {
            double t = t0 + i*h;
            Console.WriteLine($"{t:F3}, {prey:F6}, {pred:F6}");
            sw.WriteLine($"{t:F6},{prey:F6},{pred:F6}");
            if (i==steps) break;

            (double f1,double f2) F(double x,double y1,double y2)
            { double dx = alpha*y1 - beta*y1*y2; double dy = delta*y1*y2 - gamma*y2; return (dx,dy); }

            var (k1x,k1y) = F(t, prey, pred);
            var (k2x,k2y) = F(t+h/2, prey+h*k1x/2, pred+h*k1y/2);
            var (k3x,k3y) = F(t+h/2, prey+h*k2x/2, pred+h*k2y/2);
            var (k4x,k4y) = F(t+h, prey+h*k3x, pred+h*k3y);

            prey += h*(k1x + 2*k2x + 2*k3x + k4x)/6.0;
            pred += h*(k1y + 2*k2y + 2*k3y + k4y)/6.0;
        }
    }
}
