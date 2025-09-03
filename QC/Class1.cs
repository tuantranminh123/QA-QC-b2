using System;

namespace QC
{
    public class Class1
    {
        public string Solve(double a, double b, double c)
        {
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0) return "Phương trình có vô số nghiệm";
                    else return "Phương trình vô nghiệm";
                }
                else
                {
                    double x = -c / b;
                    return $"Phương trình bậc nhất có nghiệm: x = {x}";
                }
            }

            double delta = b * b - 4 * a * c;
            if (delta < 0) return "Phương trình vô nghiệm thực";
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                return $"Phương trình có nghiệm kép: x = {x}";
            }
            else
            {
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b + sqrtDelta) / (2 * a);
                double x2 = (-b - sqrtDelta) / (2 * a);
                return $"Phương trình có hai nghiệm phân biệt: x₁ = {x1}, x₂ = {x2}";
            }
        }
    }
}
