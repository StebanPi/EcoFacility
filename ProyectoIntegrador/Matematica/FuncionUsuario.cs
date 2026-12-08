
namespace ProyectoIntegrador.Matematica
{
    public sealed class FuncionUsuario
    {
        public const int LargoMaximo = 300;

        private static readonly string[] VariablesModelo = { "t", "o", "T" };
        private static readonly string[] VariablesCampo = { "x", "y", "" };

        private readonly Func<double, double, double, double> _nodo;

        public string Texto { get; }

        private FuncionUsuario(string texto, Func<double, double, double, double> nodo)
        {
            Texto = texto;
            _nodo = nodo;
        }

        public double Evaluar(double t, double o, double T) => _nodo(t, o, T);

        public double EvaluarXY(double x, double y) => _nodo(x, y, 0);

        public static FuncionUsuario Compilar(string? texto) => Crear(texto, esCampo: false);

        public static FuncionUsuario CompilarCampo(string? texto) => Crear(texto, esCampo: true);

        private static FuncionUsuario Crear(string? texto, bool esCampo)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new InvalidOperationException(esCampo
                    ? "Escriba la componente del campo, por ejemplo: 0.8*x"
                    : "Escriba una función, por ejemplo: 2 + 10*o*sin(pi*t/24)");
            }

            string limpio = texto.Trim()
                .Replace('−', '-').Replace('–', '-')
                .Replace('×', '*').Replace('·', '*').Replace('÷', '/');

            if (limpio.Length > LargoMaximo)
            {
                throw new InvalidOperationException($"La función es demasiado larga (máximo {LargoMaximo} caracteres).");
            }

            string[] variables = esCampo ? VariablesCampo : VariablesModelo;
            var nodo = new Analizador(limpio, variables).AnalizarTodo();
            FuncionUsuario f = new FuncionUsuario(limpio, nodo);
            f.ValidarDominio(esCampo);
            return f;
        }

        private void ValidarDominio(bool esCampo)
        {
            if (esCampo)
            {
                for (int ix = 0; ix <= 12; ix++)
                {
                    for (int iy = 0; iy <= 8; iy++)
                    {
                        double x = ix * 5.0, y = iy * 5.0;
                        if (!double.IsFinite(_nodo(x, y, 0)))
                        {
                            throw new InvalidOperationException(
                                $"La expresión no da un número válido para x={x.ToString()}, y={y.ToString()} " +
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
                        if (!double.IsFinite(_nodo(hora, ocup, temp)))
                        {
                            throw new InvalidOperationException(
                                $"La función no da un número válido para t={hora}, o={ocup.ToString()}, T={temp.ToString()} " +
                                "(división por cero, raíz o logaritmo de un valor no permitido).");
                        }
                    }
                }
            }
        }

        private sealed class Analizador
        {
            private readonly string _s;
            private readonly string[] _variables;
            private int _i;

            public Analizador(string texto, string[] variables)
            {
                _s = texto;
                _variables = variables;
            }

            public Func<double, double, double, double> AnalizarTodo()
            {
                var nodo = Expresion();
                SaltarEspacios();
                if (_i < _s.Length)
                {
                    throw Error(_s[_i] == ')'
                        ? "Sobra un paréntesis de cierre"
                        : $"Falta un operador (+ - * / ^) antes de «{_s[_i]}»");
                }
                return nodo;
            }

            private InvalidOperationException Error(string mensaje) => new($"{mensaje} (posición {_i + 1}).");

            private void SaltarEspacios()
            {
                while (_i < _s.Length && char.IsWhiteSpace(_s[_i])) _i++;
            }

            private bool Coincide(char c)
            {
                SaltarEspacios();
                if (_i < _s.Length && _s[_i] == c)
                {
                    _i++;
                    return true;
                }
                return false;
            }

            private Func<double, double, double, double> Expresion()
            {
                var izq = Termino();
                while (Coincide('+') || Coincide('-'))
                {
                    bool suma = _s[_i - 1] == '+';
                    var a = izq;
                    var b = Termino();
                    izq = suma ? (t, o, tc) => a(t, o, tc) + b(t, o, tc) : (t, o, tc) => a(t, o, tc) - b(t, o, tc);
                }
                return izq;
            }

            private Func<double, double, double, double> Termino()
            {
                var izq = Unario();
                while (Coincide('*') || Coincide('/'))
                {
                    bool mult = _s[_i - 1] == '*';
                    var a = izq;
                    var b = Unario();
                    izq = mult ? (t, o, tc) => a(t, o, tc) * b(t, o, tc) : (t, o, tc) => a(t, o, tc) / b(t, o, tc);
                }
                return izq;
            }

            private Func<double, double, double, double> Unario()
            {
                if (Coincide('-'))
                {
                    var a = Unario();
                    return (t, o, tc) => -a(t, o, tc);
                }
                return Coincide('+') ? Unario() : Potencia();
            }

            private Func<double, double, double, double> Potencia()
            {
                var baseNodo = Primario();
                if (Coincide('^'))
                {
                    var exponente = Unario();
                    return (t, o, tc) => Math.Pow(baseNodo(t, o, tc), exponente(t, o, tc));
                }
                return baseNodo;
            }

            private Func<double, double, double, double> Primario()
            {
                SaltarEspacios();
                if (_i >= _s.Length) throw Error("La expresión está incompleta");

                char actual = _s[_i];
                if (char.IsDigit(actual) || actual == '.') return Numero();
                if (char.IsLetter(actual) || actual == '_') return Nombre();
                if (Coincide('('))
                {
                    var interno = Expresion();
                    if (!Coincide(')')) throw Error("Falta cerrar el paréntesis");
                    return interno;
                }
                throw Error($"Carácter inesperado «{actual}»");
            }

            private Func<double, double, double, double> Numero()
            {
                int inicio = _i;
                while (_i < _s.Length && (char.IsDigit(_s[_i]) || _s[_i] == '.')) _i++;

                if (_i < _s.Length && (_s[_i] == 'e' || _s[_i] == 'E'))
                {
                    int j = _i + 1;
                    if (j < _s.Length && (_s[j] == '+' || _s[j] == '-')) j++;
                    if (j < _s.Length && char.IsDigit(_s[j]))
                    {
                        while (j < _s.Length && char.IsDigit(_s[j])) j++;
                        _i = j;
                    }
                }

                string texto = _s.Substring(inicio, _i - inicio);
                if (!double.TryParse(texto, out double valor))
                {
                    _i = inicio;
                    throw Error($"Número no válido «{texto}»");
                }
                return (t, o, tc) => valor;
            }

            private Func<double, double, double, double> Nombre()
            {
                int inicio = _i;
                while (_i < _s.Length && (char.IsLetterOrDigit(_s[_i]) || _s[_i] == '_')) _i++;
                string nombre = _s.Substring(inicio, _i - inicio);

                if (Coincide('('))
                {
                    List<Func<double, double, double, double>> args = new();
                    if (!Coincide(')'))
                    {
                        do { args.Add(Expresion()); } while (Coincide(','));
                        if (!Coincide(')')) throw Error("Falta cerrar el paréntesis de la función");
                    }
                    return Funcion(nombre, args, inicio);
                }

                int varIdx = Array.IndexOf(_variables, nombre);
                if (varIdx == 0) return (t, o, tc) => t;
                if (varIdx == 1) return (t, o, tc) => o;
                if (varIdx == 2) return (t, o, tc) => tc;

                string lower = nombre.ToLowerInvariant();
                if (lower == "pi") return (t, o, tc) => Math.PI;
                if (lower == "e") return (t, o, tc) => Math.E;

                _i = inicio;
                string disponibles = string.Join(", ", _variables.Where(v => v.Length > 0));
                throw Error($"«{nombre}» no se reconoce. Use las variables {disponibles} o las constantes pi, e");
            }

            private Func<double, double, double, double> Funcion(string nombre, List<Func<double, double, double, double>> args, int posicion)
            {
                string clave = nombre.ToLowerInvariant();
                Func<double, double>? unaria = clave switch
                {
                    "sin" => Math.Sin, "cos" => Math.Cos, "tan" => Math.Tan,
                    "asin" => Math.Asin, "acos" => Math.Acos, "atan" => Math.Atan,
                    "exp" => Math.Exp, "ln" => Math.Log, "log" => Math.Log10,
                    "sqrt" => Math.Sqrt, "abs" => Math.Abs,
                    _ => null
                };
                if (unaria != null)
                {
                    ExigirArgumentos(nombre, args.Count, 1, posicion);
                    var x = args[0];
                    return (t, o, tc) => unaria(x(t, o, tc));
                }

                Func<double, double, double>? binaria = clave switch
                {
                    "min" => Math.Min, "max" => Math.Max, "pow" => Math.Pow,
                    _ => null
                };
                if (binaria != null)
                {
                    ExigirArgumentos(nombre, args.Count, 2, posicion);
                    var x = args[0];
                    var y = args[1];
                    return (t, o, tc) => binaria(x(t, o, tc), y(t, o, tc));
                }

                _i = posicion;
                throw Error($"La función «{nombre}» no existe. Disponibles: sin cos tan asin acos atan exp ln log sqrt abs min max pow");
            }

            private void ExigirArgumentos(string nombre, int actual, int esperado, int posicion)
            {
                if (actual != esperado)
                {
                    _i = posicion;
                    throw Error($"«{nombre}» necesita {esperado} argumento{(esperado == 1 ? string.Empty : "s")}");
                }
            }
        }
    }
}
