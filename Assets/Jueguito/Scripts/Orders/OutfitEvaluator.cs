using System.Collections.Generic;

public class OrderResult
{
    public float StylePercent;
    public float ColorPercent;
    public float CategoryPercent;
    public float TotalPercent;

    public bool HasStyleRequirement;
    public bool HasColorRequirement;

    public bool IsComplete => CategoryPercent == 100f;
}

public static class OutfitEvaluator
{
    public static OrderResult Evaluate(
        OrderData order,
        DressUpManager wardrobe)
    {
        if (order == null || wardrobe == null ||
            order.RequiredCategories == null ||
            order.RequiredCategories.Length == 0 ||
            (order.RequiresStyle && order.RequiredStyle == null))
        {
            return null;
        }

        OrderResult result = new OrderResult();

        // Categorias solicitadas sin duplicados
        HashSet<ClothingCategory> categories =
            new HashSet<ClothingCategory>(
                order.RequiredCategories
            );

        // Colores solicitados sin duplicados
        HashSet<ColorData> requestedColors =
            new HashSet<ColorData>();

        if (order.RequiredColors != null)
        {
            foreach (ColorData color in order.RequiredColors)
            {
                if (color == null) return null;
                requestedColors.Add(color);
            }
        }

        // Colores encontrados en el conjunto
        HashSet<ColorData> foundColors =
            new HashSet<ColorData>();

        int equippedCount = 0;
        int matchingStyleCount = 0;

        // Revisar todas las categorias del pedido
        foreach (ClothingCategory category in categories)
        {
            ClothingData clothing =
                wardrobe.GetEquippedData(category);

            // Si no hay prenda, pasar a la siguiente
            if (clothing == null)
            {
                continue;
            }

            equippedCount++;

            // Comprobar el estilo general
            if (clothing.Style == order.RequiredStyle)
            {
                matchingStyleCount++;
            }

            // Buscar todos los colores solicitados
            foreach (ColorData color in requestedColors)
            {
                if (clothing.HasColor(color))
                {
                    foundColors.Add(color);
                }
            }
        }

        // Calcular porcentajes individuales
        result.CategoryPercent =
            CalculatePercent(equippedCount, categories.Count);

        result.StylePercent =
            CalculatePercent(matchingStyleCount, equippedCount);

        result.ColorPercent =
            CalculatePercent(
                foundColors.Count,
                requestedColors.Count
            );

        result.HasStyleRequirement = order.RequiresStyle;

        result.HasColorRequirement =
            requestedColors.Count > 0;

        // Calcular satisfaccion general
        float total = 0f;
        int activeRequirements = 0;

        if (result.HasStyleRequirement)
        {
            total += result.StylePercent;
            activeRequirements++;
        }

        if (result.HasColorRequirement)
        {
            total += result.ColorPercent;
            activeRequirements++;
        }

        float average = 100f;

        if (activeRequirements > 0)
        {
            average = total / activeRequirements;
        }

        // Penalizar las categorias que falten
        result.TotalPercent =
            average * (result.CategoryPercent / 100f);

        return result;
    }

    private static float CalculatePercent(int correct, int total)
    {
        if (total == 0)
        {
            return 0f;
        }

        return (float)correct / total * 100f;
    }
}
