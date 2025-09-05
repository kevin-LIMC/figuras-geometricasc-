using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _04c_
{
	// Clase abstracta base
	abstract class FiguraGeometrica
	{
		public abstract string Descripcion();
		public abstract double Area();
	}

	// Clase Cuadrilátero
	class Cuadrilatero : FiguraGeometrica
	{
		private double baseCuadrilatero;
		private double altura;

		public Cuadrilatero(double baseCuadrilatero, double altura)
		{
			this.baseCuadrilatero = baseCuadrilatero;
			this.altura = altura;
		}

		public override string Descripcion()
		{
			return "Figura geométrica: Cuadrilátero";
		}

		public override double Area()
		{
			return baseCuadrilatero * altura;
		}
	}

	// Clase Triángulo
	class Triangulo : FiguraGeometrica
	{
		private double baseTriangulo;
		private double altura;
			public Triangulo(double baseTriangulo, double altura)
		{
			this.baseTriangulo = baseTriangulo;
			this.altura = altura;
		}
			public override string Descripcion()
		{
			return "Figura geométrica: Triángulo";
		}

		public override double Area()
		{
			return (baseTriangulo * altura) / 2;
		}
	}

	// Clase Círculo
	class Circulo : FiguraGeometrica
	{
		private double radio;

		public Circulo(double radio)
		{
			this.radio = radio;
		}

		public override string Descripcion()
		{
			return "Figura geométrica: Círculo";
		}

		public override double Area()
		{
			return (radio * radio) * Math.PI;
		}
	}

	// Clase principal
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Seleccione una Figura Geométrica:");
			Console.WriteLine("1. Cuadrilátero");
			Console.WriteLine("2. Triángulo");
			Console.WriteLine("3. Círculo");
			Console.WriteLine("Ingrese un número entero del 1 al 3:");

			string input = Console.ReadLine();
			if (!int.TryParse(input, out int opcion))
			{
				Console.WriteLine("Error: Debes ingresar un número entero.");
				return;
			}

			FiguraGeometrica figura = null;

			switch (opcion)
			{
				case 1:
					Console.Write("Ingrese la base del Cuadrilátero: ");
					if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
					{
						Console.WriteLine("Error: Entrada inválida para la base.");
						return;
					}

					Console.Write("Ingrese la altura del Cuadrilátero: ");
					if (!double.TryParse(Console.ReadLine(), out double altura))
					{
						Console.WriteLine("Error: Entrada inválida para la altura.");
						return;
					}

					figura = new Cuadrilatero(baseCuadrilatero, altura);
					break;

				case 2:
					Console.Write("Ingrese la base del Triángulo: ");
					if (!double.TryParse(Console.ReadLine(), out double baseTri))
					{
						Console.WriteLine("Error: Entrada inválida para la base.");
						return;
					}

					Console.Write("Ingrese la altura del Triángulo: ");
					if (!double.TryParse(Console.ReadLine(), out double alturaTri))
					{
						Console.WriteLine("Error: Entrada inválida para la altura.");
						return;
					}

					figura = new Triangulo(baseTri, alturaTri);
					break;

				case 3:
					Console.Write("Ingrese el radio del Círculo: ");
					if (!double.TryParse(Console.ReadLine(), out double radio))
					{
						Console.WriteLine("Error: Entrada inválida para el radio.");
						return;
					}

					figura = new Circulo(radio);
					break;

				default:
					Console.WriteLine("Opción no válida.");
					return;
			}

			// Mostrar descripción y área
			Console.WriteLine(figura.Descripcion());
			Console.WriteLine($"El área es: {figura.Area():F2}");
			Console.ReadKey();
		}
	}
}
