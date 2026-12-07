# Modelo matemático (RAP-01)

## 1. Función de consumo multivariable
Potencia de una zona (kW), con t = hora del día, o = ocupación ∈ [0,1], T = temperatura (°C):

  f(t, o, T) = P₀ + P_max · o · h(t) + β (T − T_conf)²,   h(t) = ½ + ½ sen(π (t − 8) / 12)

- h(t) alcanza su máximo a las 14 h y su mínimo a las 2 h (periodo 24 h).
- P_max = suma de la potencia de los dispositivos encendidos de la zona; P₀ = 0.15·P_max; β = 0.01·P_max; T_conf = 24 °C.

## 2. Gradiente (tasas de cambio)
  ∂f/∂t = P_max · o · h′(t),  h′(t) = (π/24) cos(π (t−8)/12)
  ∂f/∂o = P_max · h(t)
  ∂f/∂T = 2 β (T − T_conf)

Se calcula analíticamente y por diferencias centrales (la pantalla muestra ambos; las pruebas exigen coincidencia 10⁻⁵).
Sirve para decidir qué variable controlar: el reporte indica la de mayor efecto para cambios típicos (+1 h, +10 % de ocupación, +1 °C).

## 3. Optimización con restricciones — Lagrange
Meta de ahorro total A (kWh) repartida entre n zonas con costo de esfuerzo wᵢ (mayor en zonas con más ocupantes):

  minimizar Σ wᵢ rᵢ²  sujeto a  Σ rᵢ = A
  L = Σ wᵢ rᵢ² − λ (Σ rᵢ − A)  ⇒  2 wᵢ rᵢ = λ  ⇒  rᵢ = λ / (2 wᵢ),  λ = 2A / Σ(1/wᵢ)

Con topes rᵢ ≤ capᵢ (40 % del consumo de la zona) se fijan las zonas saturadas y se resuelve de nuevo (Kuhn-Tucker).
Si A supera la suma de topes, la meta se declara no alcanzable.

## 4. Integrales
- **Doble:** ∬ δ(x,y) dA sobre la planta de la zona = potencia total (δ = carga uniforme + foco gaussiano de equipos, normalizada).
- **Triple:** energía diaria E = ∭ P(t)·σ(x,y) dx dy dt, comparada con ∫₀²⁴ f dt.
- **Superficie:** área de z = δ(x,y)/δ̄: ∬ √(1 + z_x² + z_y²) dA; el cociente con el área en planta mide la heterogeneidad espacial.
- Método numérico: regla compuesta de Simpson (exacta para polinomios de grado ≤ 3).

## 5. Campo de flujo (agua)
F(x,y) = (0.8x, −0.3y) L/min, div F = 0.5. Flujo neto por la frontera del rectángulo (integrales de línea) =
∬ div F dA (Teorema de la divergencia); ambas cantidades se calculan y se comparan.
