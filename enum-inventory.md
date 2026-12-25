# Inventario de enums

Una fila por cada `public enum` de este repositorio. El CI falla si un enum del código no tiene fila, o si una fila ya no
corresponde a ningún enum (`enum-inventory-guardrails.py`, en `codedesignplus/workflows`).

Antes de añadir una fila, el enum pasa tres pruebas. Si cumple una sola, no es un enum: es un catálogo, y se siembra.

1. Nada se bifurca sobre él.
2. La lista no es nuestra: la decide la ley, un país o un estándar.
3. Alguien de fuera del equipo podría necesitar añadir un valor.

Si sobrevive a las tres, la justificación nombra **la bifurcación concreta** que habría que escribir para añadir un valor.
Las filas `sin clasificar` son anteriores a esta regla y se revisan al trabajar en su módulo; una fila nueva no nace así.

| Enum | Solución | Clasificación | Justificación |
|---|---|---|---|
| HttpMethodEnum | CodeDesignPlus.Net.Microservice.Rbac | sin clasificar | — |
