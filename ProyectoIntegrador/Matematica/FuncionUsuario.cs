using System.Globalization;
using ProyectoIntegrador.Tools;
using Nodo = System.Func<double, double, double, double>;

namespace ProyectoIntegrador.Matematica
{
    /// <summary>
    /// Función escrita como texto por el usuario. Hay dos usos:
    ///  - Modelo de consumo f(t, o, T):  t = hora (0-24), o = ocupación (0-1), T = temperatura (°C).
    ///      Ej.: 1.5 + 10*o*(0.5 + 0.5*sin(pi*(t-8)/12)) + 0.05*(T-24)^2
    ///  - Componentes del campo de flujo F(x, y) = (Fx, Fy):  x, y = posición en la zona (metros).
    ///      Ej.: 0.8*x   y   -0.3*y
    /// Las variables distinguen mayúsculas (t y T son distintas).
    /// Operadores: + - * / ^ y paréntesis. Funciones: sin cos tan asin acos atan exp ln log sqrt abs min max pow.
    /// Constantes: pi, e. El separador decimal es el punto.
    ///
    /// Se analiza con un analizador descendente recursivo (sin usar eval ni código dinámico) y se compila a
    /// delegados, de modo que evaluarla miles de veces (integrales, gradiente) es barato.
    /// Un error de sintaxis o de dominio lanza <see cref="ReglaNegocioException"/> con un mensaje legible.
    /// </summary>
    public sealed class FuncionUsuario
    {
        public const int LargoMaximo = 300;

        private enum Uso
        {
            Modelo,
            Campo
        }

        // La posición en el arreglo es el argumento del delegado; "" = argumento no usado
        private static readonly string[] VariablesModelo = { "t", "o", "T" };
        private static readonly string[] VariablesCampo = { "x", "y", "" };

        private readonly Nodo _nodo;

        public string Texto { get; }

        private FuncionUsuario(string texto, Nodo nodo)
        {
            Texto = texto;
            _nodo = nodo;
        }

        /// <summary>Evalúa un modelo f(t, o, T).</summary>
        public double Evaluar(double t, double ocupacion, double temperatura)
        {
            return _nodo(t, ocupacion, temperatura);
        }

        /// <summary>Evalúa una componente de campo F(x, y).</summary>
        public double EvaluarXY(double x, double y)
        {
            return _nodo(x, y, 0);
        }

        /// <summary>Convierte el texto en un modelo f(t, o, T). Rechaza sintaxis inválida y funciones no definidas en el rango de uso.</summary>
        public static FuncionUsuario Compilar(string? texto)
        {
            return Crear(texto, Uso.Modelo);
        }

        /// <summary>Convierte el texto en una componente de campo (Fx o Fy) que depende de x e y.</summary>
        public static FuncionUsuario CompilarCampo(string? texto)
        {
            return Crear(texto, Uso.Campo);
        }

        private static FuncionUsuario Crear(string? texto, Uso uso)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new ReglaNegocioException(uso == Uso.Modelo
                    ? "Escriba una función, por ejemplo: 2 + 10*o*sin(pi*t/24)"
                    : "Escriba la componente del campo, por ejemplo: 0.8*x");
            }

            string limpio = Normalizar(texto.Trim());
            if (limpio.Length > LargoMaximo)
            {
                throw new ReglaNegocioException($"La función es demasiado larga (máximo {LargoMaximo} caracteres).");
            }

            string[] variables = uso == Uso.Modelo ? VariablesModelo : VariablesCampo;
            Nodo nodo = new Analizador(limpio, variables).AnalizarTodo();
            FuncionUsuario f = new FuncionUsuario(limpio, nodo);
            f.ValidarDominio(uso);
            return f;
        }

        /// <summary>Acepta los símbolos matemáticos que suele escribir una persona (−, ×, ÷, ·).</summary>
        private static string Normalizar(string texto)
        {
            return texto.Replace('−', '-').Replace('–', '-').Replace('×', '*').Replace('·', '*').Replace('÷', '/');
        }

        /// <summary>
        /// Comprueba que el resultado sea un número finito en una malla del rango de uso para detectar
        /// divisiones por cero, raíces negativas, etc.
        /// Modelo: t en 0..24, o en 0..1, T en 10..45 °C.  Campo: x en 0..60 m, y en 0..40 m (tamaño máximo de una zona).
        /// </summary>
        private void ValidarDominio(Uso uso)
        {
            if (uso == Uso.Campo)
            {
                for (int ix = 0; ix <= 12; ix++)
                {
                    for (int iy = 0; iy <= 8; iy++)
                    {
                        double x = ix * 5.0;
                        double y = iy * 5.0;
                        if (!double.IsFinite(_nodo(x, y, 0)))
                        {
                            throw new ReglaNegocioException(
                                $"La expresión no da un número válido para x={x.ToString(CultureInfo.InvariantCulture)}, y={y.ToString(CultureInfo.InvariantCulture)} " +
                                "(división por cero, raíz o logaritmo de un valor no permitido).");
                        }
                    }
                }
                return;
            }

            double[] ocupaciones = { 0, 0.25, 0.5, 0.75, 1 };
            double[] temperaturas = { 10, 17.5, 24, 32, 45 };

            for (int hora = 0; hora <= 24; hora++)
            {
                foreach (double ocup in ocupaciones)
                {
                    foreach (double temp in temperaturas)
                    {
                        double v = _nodo(hora, ocup, temp);
                        if (!double.IsFinite(v))
                        {
                            throw new ReglaNegocioException(
                                $"La función no da un número válido para t={hora}, o={ocup.ToString(CultureInfo.InvariantCulture)}, T={temp.ToString(CultureInfo.InvariantCulture)} " +
                                "(división por cero, raíz o logaritmo de un valor no permitido).");
                        }
                    }
                }
            }
        }

        // ------------------------------------------------------------------ analizador

        private sealed class Analizador
        {
            private static readonly Dictionary<string, Func<double, double>> Unarias = new()
            {
                ["sin"] = Math.Sin,
                ["cos"] = Math.Cos,
                ["tan"] = Math.Tan,
                ["asin"] = Math.Asin,
                ["acos"] = Math.Acos,
                ["atan"] = Math.Atan,
                ["exp"] = Math.Exp,
                ["ln"] = Math.Log,
                ["log"] = Math.Log10,
                ["sqrt"] = Math.Sqrt,
                ["abs"] = Math.Abs
            };

            private static readonly Dictionary<string, Func<double, double, double>> Binarias = new()
            {
                ["min"] = Math.Min,
                ["max"] = Math.Max,
                ["pow"] = Math.Pow
            };

            private readonly string _s;
            private readonly string[] _variables;
            private int _i;

            public Analizador(string texto, string[] variables)
            {
                _s = texto;
                _variables = variables;
            }

            public Nodo AnalizarTodo()
            {
                Nodo nodo = Expresion();
                SaltarEspacios();
                if (_i < _s.Length)
                {
                    if (_s[_i] == ')')
                    {
                        throw Error("Sobra un paréntesis de cierre");
                    }
                    throw Error($"Falta un operador (+ - * / ^) antes de «{_s[_i]}»");
                }
                return nodo;
            }

            private ReglaNegocioException Error(string mensaje)
            {
                return new ReglaNegocioException($"{mensaje} (posición {_i + 1}).");
            }

            private void SaltarEspacios()
            {
                while (_i < _s.Length && char.IsWhiteSpace(_s[_i]))
                {
                    _i++;
                }
            }

            private bool Coincide(char c)
            {
                if (_i < _s.Length && _s[_i] == c)
                {
                    _i++;
                    return true;
                }
                return false;
            }

            // expresión := término (('+' | '-') término)*
            private Nodo Expresion()
            {
                Nodo izq = Termino();
                while (true)
                {
                    SaltarEspacios();
                    if (Coincide('+'))
                    {
                        Nodo a = izq;
                        Nodo b = Termino();
                        izq = (t, o, tc) => a(t, o, tc) + b(t, o, tc);
                    }
                    else if (Coincide('-'))
                    {
                        Nodo a = izq;
                        Nodo b = Termino();
                        izq = (t, o, tc) => a(t, o, tc) - b(t, o, tc);
                    }
                    else
                    {
                        return izq;
                    }
                }
            }

            // término := unario (('*' | '/') unario)*
            private Nodo Termino()
            {
                Nodo izq = Unario();
                while (true)
                {
                    SaltarEspacios();
                    if (Coincide('*'))
                    {
                        Nodo a = izq;
                        Nodo b = Unario();
                        izq = (t, o, tc) => a(t, o, tc) * b(t, o, tc);
                    }
                    else if (Coincide('/'))
                    {
                        Nodo a = izq;
                        Nodo b = Unario();
                        izq = (t, o, tc) => a(t, o, tc) / b(t, o, tc);
                    }
                    else
                    {
                        return izq;
                    }
                }
            }

            // unario := ('-' | '+') unario | potencia      (así -2^2 = -(2^2) = -4)
            private Nodo Unario()
            {
                SaltarEspacios();
                if (Coincide('-'))
                {
                    Nodo a = Unario();
                    return (t, o, tc) => -a(t, o, tc);
                }
                if (Coincide('+'))
                {
                    return Unario();
                }
                return Potencia();
            }

            // potencia := primario ('^' unario)?           (asociativa a la derecha: 2^3^2 = 2^(3^2))
            private Nodo Potencia()
            {
                Nodo baseNodo = Primario();
                SaltarEspacios();
                if (Coincide('^'))
                {
                    Nodo exponente = Unario();
                    return (t, o, tc) => Math.Pow(baseNodo(t, o, tc), exponente(t, o, tc));
                }
                return baseNodo;
            }

            // primario := número | nombre | nombre '(' argumentos ')' | '(' expresión ')'
            private Nodo Primario()
            {
                SaltarEspacios();
                if (_i >= _s.Length)
                {
                    throw Error("La expresión está incompleta");
                }

                char actual = _s[_i];
                if (char.IsDigit(actual) || actual == '.')
                {
                    return Numero();
                }
                if (char.IsLetter(actual) || actual == '_')
                {
                    return Nombre();
                }
                if (Coincide('('))
                {
                    Nodo interno = Expresion();
                    SaltarEspacios();
                    if (!Coincide(')'))
                    {
                        throw Error("Falta cerrar el paréntesis");
                    }
                    return interno;
                }
                throw Error($"Carácter inesperado «{actual}»");
            }

            private Nodo Numero()
            {
                int inicio = _i;
                while (_i < _s.Length && (char.IsDigit(_s[_i]) || _s[_i] == '.'))
                {
                    _i++;
                }

                // notación científica: 1.5e-3 (solo si después de la e viene un dígito)
                if (_i < _s.Length && (_s[_i] == 'e' || _s[_i] == 'E'))
                {
                    int j = _i + 1;
                    if (j < _s.Length && (_s[j] == '+' || _s[j] == '-'))
                    {
                        j++;
                    }
                    if (j < _s.Length && char.IsDigit(_s[j]))
                    {
                        while (j < _s.Length && char.IsDigit(_s[j]))
                        {
                            j++;
                        }
                        _i = j;
                    }
                }

                string texto = _s.Substring(inicio, _i - inicio);
                if (!double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
                {
                    _i = inicio;
                    throw Error($"Número no válido «{texto}»");
                }
                return (t, o, tc) => valor;
            }

            private Nodo Nombre()
            {
                int inicio = _i;
                while (_i < _s.Length && (char.IsLetterOrDigit(_s[_i]) || _s[_i] == '_'))
                {
                    _i++;
                }
                string nombre = _s.Substring(inicio, _i - inicio);
                SaltarEspacios();

                // llamada a función
                if (_i < _s.Length && _s[_i] == '(')
                {
                    _i++;
                    List<Nodo> argumentos = new();
                    SaltarEspacios();
                    if (!Coincide(')'))
                    {
                        do
                        {
                            argumentos.Add(Expresion());
                            SaltarEspacios();
                        }
                        while (Coincide(','));

                        if (!Coincide(')'))
                        {
                            throw Error("Falta cerrar el paréntesis de la función");
                        }
                    }
                    return Funcion(nombre, argumentos, inicio);
                }

                // variables (distinguen mayúsculas): la posición indica qué argumento del delegado leer
                switch (Array.IndexOf(_variables, nombre))
                {
                    case 0:
                        return (t, o, tc) => t;
                    case 1:
                        return (t, o, tc) => o;
                    case 2:
                        return (t, o, tc) => tc;
                }

                // constantes
                switch (nombre.ToLowerInvariant())
                {
                    case "pi":
                        return (t, o, tc) => Math.PI;
                    case "e":
                        return (t, o, tc) => Math.E;
                }

                _i = inicio;
                string disponibles = string.Join(", ", _variables.Where(v => v.Length > 0));
                throw Error($"«{nombre}» no se reconoce. Use las variables {disponibles} o las constantes pi, e");
            }

            private Nodo Funcion(string nombre, List<Nodo> argumentos, int posicion)
            {
                string clave = nombre.ToLowerInvariant();

                if (Unarias.TryGetValue(clave, out Func<double, double>? unaria))
                {
                    ExigirArgumentos(nombre, argumentos, 1, posicion);
                    Nodo x = argumentos[0];
                    return (t, o, tc) => unaria(x(t, o, tc));
                }

                if (Binarias.TryGetValue(clave, out Func<double, double, double>? binaria))
                {
                    ExigirArgumentos(nombre, argumentos, 2, posicion);
                    Nodo x = argumentos[0];
                    Nodo y = argumentos[1];
                    return (t, o, tc) => binaria(x(t, o, tc), y(t, o, tc));
                }

                _i = posicion;
                throw Error($"La función «{nombre}» no existe. Disponibles: sin cos tan asin acos atan exp ln log sqrt abs min max pow");
            }

            private void ExigirArgumentos(string nombre, List<Nodo> argumentos, int esperado, int posicion)
            {
                if (argumentos.Count != esperado)
                {
                    _i = posicion;
                    throw Error($"«{nombre}» necesita {esperado} argumento{(esperado == 1 ? string.Empty : "s")}");
                }
            }
        }
    }
}
