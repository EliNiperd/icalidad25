import { UseFormRegister } from "react-hook-form";
import { TipoDocumentoFormData } from "@/lib/schemas/tipo-documento";
import { Label } from "@/components/ui/label";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";

interface ClasificacionSectionProps {
  register: UseFormRegister<TipoDocumentoFormData>;
}

export function ClasificacionSection({ register }: ClasificacionSectionProps) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>4. Clasificación</CardTitle>
        <CardDescription>
          Atributos especiales para el tratamiento del documento en el sistema de gestión.
        </CardDescription>
      </CardHeader>
      <CardContent className="grid grid-cols-1 gap-4 sm:grid-cols-2 md:grid-cols-4">
        <div className="flex items-center space-x-2">
          <input
            id="Registro"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("Registro")}
          />
          <Label htmlFor="Registro">Es Registro</Label>
        </div>

        <div className="flex items-center space-x-2">
          <input
            id="DocumentoExterno"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("DocumentoExterno")}
          />
          <Label htmlFor="DocumentoExterno">Documento Externo</Label>
        </div>

        <div className="flex items-center space-x-2">
          <input
            id="DocumentoEsp"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("DocumentoEsp")}
          />
          <Label htmlFor="DocumentoEsp">Documento Especial</Label>
        </div>

        <div className="flex items-center space-x-2">
          <input
            id="Proceso"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("Proceso")}
          />
          <Label htmlFor="Proceso">Aplica a Proceso</Label>
        </div>
      </CardContent>
    </Card>
  );
}
