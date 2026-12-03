using System.Globalization;
using System.Linq;
using System.Text;

namespace TrabajoSocial.Editor.Art
{
    public static class ArtInventoryReport
    {
        public static string Markdown(ArtInventoryData inventory)
        {
            var text = new StringBuilder("# Inventario de assets\n\n");
            text.Append("Lectura de Assets/_Art/Imported; unidades Unity interpretadas como metros. " +
                "Totales por archivos: ModelImporter, .prefab, .mat y TextureImporter; " +
                "materiales embebidos figuran en cada modelo.\n\n");
            text.Append("| Paquete | Modelos | Prefabs | Materiales | Texturas | Licencia (archivo) |\n");
            text.Append("|---|---:|---:|---:|---:|---|\n");
            foreach (var package in inventory.packages)
            {
                text.AppendLine($"| {Cell(package.name)} | {package.models} | {package.prefabs} | " +
                    $"{package.materials} | {package.textures} | " +
                    $"{Cell(package.licenses.Count == 0 ? "no encontrada" : string.Join(", ", package.licenses))} |");
            }

            text.AppendLine($"\nTotales: {inventory.packages.Sum(p => p.models)} modelos, " +
                $"{inventory.packages.Sum(p => p.prefabs)} prefabs, " +
                $"{inventory.packages.Sum(p => p.materials)} materiales, " +
                $"{inventory.packages.Sum(p => p.textures)} texturas.\n");
            text.Append("## Modelos con banderas o errores\n\n");
            var flagged = inventory.packages.SelectMany(p => p.entries)
                .Where(e => e.flags.Count > 0 || !string.IsNullOrEmpty(e.error)).ToArray();
            if (flagged.Length == 0) text.Append("Ninguno.\n");
            foreach (var model in flagged)
                text.AppendLine("- " + Cell(model.path) + ": " + Cell(string.Join(", ", model.flags)) +
                    (string.IsNullOrEmpty(model.error) ? "" : " ERROR: " + Cell(model.error)));
            text.Append("\nBounds en los ejes de la raíz, con su escala; pivote Y respecto a la base. " +
                "Tolerancia de base/centro: máximo de 5 mm y 2% de altura. " +
                "Mallas compartidas se cuentan por instancia; no se suman dependencias de otros paquetes. " +
                "Shaders desconocidos: revisar.\n");
            foreach (var package in inventory.packages)
            {
                text.AppendLine("\n## " + Cell(package.name) + "\n");
                text.Append("| Ruta | Tris | Vértices | Bounds X×Y×Z (m) | Pivote; base Y (m) | " +
                    "Submallas | Materiales | Shaders | URP | Categoría | Banderas | Error |\n");
                text.Append("|---|---:|---:|---|---|---:|---|---|---|---|---|---|\n");
                foreach (var model in package.entries)
                {
                    text.AppendLine($"| {Cell(model.path)} | {model.triangles} | {model.vertices} | " +
                        $"{Number(model.sizeX)}×{Number(model.sizeY)}×{Number(model.sizeZ)} | " +
                        $"{model.pivot}; {Number(model.baseY)} | {model.submeshes} | " +
                        $"{Cell(string.Join(", ", model.materials))} | {Cell(string.Join(", ", model.shaders))} | " +
                        $"{Cell(model.compatibility)} | {Cell(model.category)} | " +
                        $"{Cell(string.Join(", ", model.flags))} | {Cell(model.error)} |");
                }
            }

            return text.ToString().Replace("\r\n", "\n");
        }

        private static string Number(float value) => value.ToString("0.####", CultureInfo.InvariantCulture);

        private static string Cell(string value) =>
            (value ?? string.Empty).Replace("|", "\\|").Replace("\r", " ").Replace("\n", " ");
    }
}
